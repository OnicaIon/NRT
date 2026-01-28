Imports System.Linq
Imports DevExpress.Xpo
Imports DevExpress.Xpo.Metadata
Imports NRT.Core.Dynamic
Imports NRT.Core.Models.Metadata
Imports NRT.Core.Seeding.DefaultData
Imports NRT.Core.Seeding.SystemSpravochniks
Imports NRT.Core.Services

Namespace Seeding

    ''' <summary>
    ''' Главный класс инициализации базы данных
    ''' Аналог BaseGenerate() из MainLib
    ''' </summary>
    Public Class DatabaseSeeder

        Private ReadOnly _session As Session
        Private ReadOnly _localization As LocalizationService

        Public Sub New(session As Session)
            _session = session
            _localization = New LocalizationService(session)
        End Sub

        ''' <summary>
        ''' Полная инициализация базы данных
        ''' </summary>
        Public Sub SeedAll()
            Console.WriteLine()
            Console.WriteLine("=== Инициализация базы данных NRT ===")
            Console.WriteLine()

            ' 1. Создаём схему метаданных (статические XPO классы)
            Console.WriteLine("[1/7] Создание схемы метаданных...")
            UpdateMetadataSchema()
            Console.WriteLine("      OK")

            ' 2. Заполняем системные справочники
            Console.WriteLine("[2/7] Создание системных справочников...")
            SeedSystemSpravochniks()
            Console.WriteLine("      OK")

            ' 3. Создаём связи между справочниками
            Console.WriteLine("[3/7] Создание связей между справочниками...")
            SeedRelations()
            Console.WriteLine("      OK")

            ' 4. Создаём динамические типы и их схемы
            Console.WriteLine("[4/7] Создание динамических таблиц...")
            BuildDynamicTypes()
            Console.WriteLine("      OK")

            ' 5. Заполняем значения по умолчанию
            Console.WriteLine("[5/7] Заполнение значений по умолчанию...")
            SeedDefaultValues()
            Console.WriteLine("      OK")

            ' 6. Создаём администратора
            Console.WriteLine("[6/7] Создание администратора...")
            SeedAdmin()
            Console.WriteLine("      OK")

            ' 7. Финализация
            Console.WriteLine("[7/7] Финализация...")
            Console.WriteLine("      OK")

            Console.WriteLine()
            Console.WriteLine("=== База данных успешно инициализирована! ===")
            Console.WriteLine()
        End Sub

        Private Sub UpdateMetadataSchema()
            _session.UpdateSchema(
                GetType(Spravochnik),
                GetType(SpravColumn),
                GetType(SpravDefault),
                GetType(TextResource),
                GetType(TablePart),
                GetType(SpravRelation)
            )
            ' UpdateSchema - DDL операция, не требует FlushChanges
        End Sub

        Private Sub SeedSystemSpravochniks()
            ' Порядок соответствует MainLib.BaseGenerate()

            ' 1. Протокол
            Console.WriteLine("  - Протокол...")
            Call New ProtocolSeeder(_session, _localization).Seed()

            ' 2. Пользователи
            Console.WriteLine("  - Пользователи...")
            Call New UsersSeeder(_session, _localization).Seed()

            ' 3. Группы пользователей
            Console.WriteLine("  - Группы пользователей...")
            Call New UserGroupsSeeder(_session, _localization).Seed()

            ' 4. Рабочие места
            Console.WriteLine("  - Рабочие места...")
            Call New WorkplacesSeeder(_session, _localization).Seed()

            ' 5. Меню
            Console.WriteLine("  - Меню...")
            Call New MenuSeeder(_session, _localization).Seed()

            ' 6. Да/Нет (используется другими)
            Console.WriteLine("  - Да/Нет...")
            Call New YesNoSeeder(_session, _localization).Seed()

            ' 7. Дни недели
            Console.WriteLine("  - Дни недели...")
            Call New DaysOfWeekSeeder(_session, _localization).Seed()

            ' 8. Месяцы
            Console.WriteLine("  - Месяцы...")
            Call New MonthsSeeder(_session, _localization).Seed()

            ' 9. Элементы клавиатуры
            Console.WriteLine("  - Элементы клавиатуры...")
            Call New KeyboardKeysSeeder(_session, _localization).Seed()

            ' 10. Отображения
            Console.WriteLine("  - Отображения...")
            Call New DisplaysSeeder(_session, _localization).Seed()

            ' 11. Представления
            Console.WriteLine("  - Представления...")
            Call New ViewsSeeder(_session, _localization).Seed()

            ' 12. Разбивки
            Console.WriteLine("  - Разбивки...")
            Call New BreakdownsSeeder(_session, _localization).Seed()

            ' 13. Группы
            Console.WriteLine("  - Группы...")
            Call New GroupsSeeder(_session, _localization).Seed()

            ' 14. Типы аутентификации
            Console.WriteLine("  - Типы аутентификации...")
            Call New AuthTypeSeeder(_session, _localization).Seed()

            ' 15. Настройки резервного копирования
            Console.WriteLine("  - Настройки резервного копирования...")
            Call New BackupSeeder(_session, _localization).Seed()

            ' 16. Периодичность
            Console.WriteLine("  - Периодичность...")
            Call New PeriodicitySeeder(_session, _localization).Seed()

            ' 17. Изображения
            Console.WriteLine("  - Изображения...")
            Call New ImagesSeeder(_session, _localization).Seed()
        End Sub

        Private Sub SeedRelations()
            ' Создаём связи между справочниками (табличные части)
            Call New RelationsSeeder(_session, _localization).Seed()
        End Sub

        Private Sub BuildDynamicTypes()
            ' Инициализируем реестр динамических типов
            DynamicTypeRegistry.Instance.Reset()
            DynamicTypeRegistry.Instance.Initialize(_session)

            ' Обновляем схему БД для всех динамических типов
            ' Типы уже созданы в Initialize(), теперь только UpdateSchema
            Dim allClasses = _session.Dictionary.Classes _
                .Cast(Of XPClassInfo)() _
                .Where(Function(c) c.IsPersistent AndAlso c.TableName IsNot Nothing) _
                .ToArray()

            _session.UpdateSchema(allClasses)
        End Sub

        Private Sub SeedDefaultValues()
            Call New DefaultValuesSeeder(_session, _localization).Seed()
        End Sub

        Private Sub SeedAdmin()
            Call New AdminSeeder(_session, _localization).Seed()
        End Sub

    End Class

End Namespace
