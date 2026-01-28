Imports DevExpress.Xpo
Imports DevExpress.Xpo.DB
Imports NRT.Core.Dynamic
Imports NRT.Core.Models.Metadata
Imports NRT.Core.Seeding

Namespace Core

    ''' <summary>
    ''' Главный класс приложения NRT
    ''' </summary>
    Public Class NrtApplication

        Private ReadOnly _connectionString As String
        Private _dataLayer As IDataLayer
        Private _session As Session

        ''' <summary>
        ''' Текущая сессия XPO
        ''' </summary>
        Public ReadOnly Property CurrentSession As Session
            Get
                Return _session
            End Get
        End Property

        ''' <summary>
        ''' Создать экземпляр приложения
        ''' </summary>
        ''' <param name="connectionString">Строка подключения к SQL Server</param>
        Public Sub New(connectionString As String)
            _connectionString = connectionString
        End Sub

        ''' <summary>
        ''' Инициализировать приложение
        ''' </summary>
        Public Sub Initialize()
            Console.WriteLine("Подключение к базе данных...")

            ' Создаём подключение XPO
            Dim dataStore = XpoDefault.GetConnectionProvider(
                _connectionString,
                AutoCreateOption.DatabaseAndSchema
            )

            _dataLayer = New SimpleDataLayer(dataStore)
            _session = New Session(_dataLayer)

            Console.WriteLine("Подключение установлено.")
            Console.WriteLine()

            ' Проверяем, нужна ли инициализация
            If IsFirstRun() Then
                Console.WriteLine("Обнаружен первый запуск.")
                RunSeeding()
            Else
                Console.WriteLine("База данных уже инициализирована.")
                UpdateSchemaIfNeeded()
                LoadDynamicTypes()
            End If
        End Sub

        ''' <summary>
        ''' Проверка первого запуска
        ''' </summary>
        Private Function IsFirstRun() As Boolean
            Try
                ' Пытаемся обновить схему метаданных
                _session.UpdateSchema(GetType(Spravochnik))
                ' UpdateSchema - DDL операция, не требует FlushChanges

                ' Проверяем есть ли справочники
                Dim count = _session.Query(Of Spravochnik)().Count()
                Return count = 0
            Catch
                Return True
            End Try
        End Function

        ''' <summary>
        ''' Запустить начальное заполнение
        ''' </summary>
        Private Sub RunSeeding()
            Dim seeder As New DatabaseSeeder(_session)
            seeder.SeedAll()
        End Sub

        ''' <summary>
        ''' Обновить схему если нужно
        ''' </summary>
        Private Sub UpdateSchemaIfNeeded()
            Console.WriteLine("Проверка схемы базы данных...")

            ' Обновляем статические XPO классы
            _session.UpdateSchema(
                GetType(Spravochnik),
                GetType(SpravColumn),
                GetType(SpravDefault),
                GetType(TextResource),
                GetType(TablePart)
            )
            ' UpdateSchema - DDL операция, не требует FlushChanges

            Console.WriteLine("Схема актуальна.")
        End Sub

        ''' <summary>
        ''' Загрузить динамические типы
        ''' </summary>
        Private Sub LoadDynamicTypes()
            Console.WriteLine("Загрузка динамических типов...")

            DynamicTypeRegistry.Instance.Reset()
            DynamicTypeRegistry.Instance.Initialize(_session)

            ' Обновляем схемы динамических таблиц
            Dim builder As New DynamicTypeBuilder(_session)
            builder.UpdateAllSchemas()
            ' UpdateAllSchemas - DDL операция, не требует FlushChanges

            Dim count = New XPQuery(Of Spravochnik)(_session).Count()
            Console.WriteLine($"Загружено справочников: {count}")
        End Sub

        ''' <summary>
        ''' Показать статистику базы данных
        ''' </summary>
        Public Sub ShowStatistics()
            Console.WriteLine()
            Console.WriteLine("=== Статистика базы данных ===")
            Console.WriteLine()

            Dim spravCount = _session.Query(Of Spravochnik)().Count()
            Dim columnCount = _session.Query(Of SpravColumn)().Count()
            Dim textCount = _session.Query(Of TextResource)().Count()
            Dim defaultCount = _session.Query(Of SpravDefault)().Count()

            Console.WriteLine($"  Справочников (SPV):     {spravCount}")
            Console.WriteLine($"  Колонок (SPK):          {columnCount}")
            Console.WriteLine($"  Текстов (TXT):          {textCount}")
            Console.WriteLine($"  Значений по умолч:      {defaultCount}")
            Console.WriteLine()

            ' Список справочников
            Console.WriteLine("  Справочники:")
            Dim spravochniks = _session.Query(Of Spravochnik)().OrderBy(Function(s) s.InternalId).ToList()
            For Each sprav In spravochniks
                Console.WriteLine($"    [{sprav.InternalId,2}] {sprav.TableName,-10} - колонок: {sprav.Columns.Count}")
            Next
            Console.WriteLine()
        End Sub

        ''' <summary>
        ''' Закрыть приложение
        ''' </summary>
        Public Sub Shutdown()
            If _session IsNot Nothing Then
                _session.Dispose()
            End If
            If _dataLayer IsNot Nothing Then
                _dataLayer.Dispose()
            End If
        End Sub

    End Class

End Namespace
