Imports DevExpress.Xpo
Imports DevExpress.Xpo.Metadata
Imports NRT.Core.Enums
Imports NRT.Core.Models.Metadata

Namespace Dynamic

    ''' <summary>
    ''' Реестр динамических типов - кэширует созданные классы
    ''' </summary>
    Public Class DynamicTypeRegistry

        Private Shared _instance As DynamicTypeRegistry
        Private ReadOnly _types As New Dictionary(Of Integer, XPClassInfo)
        Private ReadOnly _typesByName As New Dictionary(Of String, XPClassInfo)
        Private _builder As DynamicTypeBuilder
        Private _isInitialized As Boolean = False

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Singleton экземпляр
        ''' </summary>
        Public Shared ReadOnly Property Instance As DynamicTypeRegistry
            Get
                If _instance Is Nothing Then
                    _instance = New DynamicTypeRegistry()
                End If
                Return _instance
            End Get
        End Property

        ''' <summary>
        ''' Проверка инициализации
        ''' </summary>
        Public ReadOnly Property IsInitialized As Boolean
            Get
                Return _isInitialized
            End Get
        End Property

        ''' <summary>
        ''' Инициализировать реестр
        ''' </summary>
        Public Sub Initialize(session As Session)
            If _isInitialized Then Return

            _builder = New DynamicTypeBuilder(session)
            _types.Clear()
            _typesByName.Clear()

            ' Загружаем все справочники и создаём типы
            Dim spravochniks = New XPQuery(Of Spravochnik)(session).ToList()

            For Each sprav In spravochniks
                Dim classInfo = _builder.BuildType(sprav)
                _types(sprav.InternalId) = classInfo
                _typesByName(sprav.TableName) = classInfo
            Next

            _isInitialized = True
        End Sub

        ''' <summary>
        ''' Сбросить состояние (для повторной инициализации)
        ''' </summary>
        Public Sub Reset()
            _types.Clear()
            _typesByName.Clear()
            _isInitialized = False
        End Sub

        ''' <summary>
        ''' Получить тип по InternalId справочника
        ''' </summary>
        Public Function GetTypeByInternalId(internalId As ESystemSpravochnik) As XPClassInfo
            Return GetTypeByInternalId(CInt(internalId))
        End Function

        ''' <summary>
        ''' Получить тип по InternalId
        ''' </summary>
        Public Function GetTypeByInternalId(internalId As Integer) As XPClassInfo
            If _types.ContainsKey(internalId) Then
                Return _types(internalId)
            End If
            Return Nothing
        End Function

        ''' <summary>
        ''' Получить тип по имени таблицы
        ''' </summary>
        Public Function GetTypeByName(tableName As String) As XPClassInfo
            If _typesByName.ContainsKey(tableName) Then
                Return _typesByName(tableName)
            End If
            Return Nothing
        End Function

        ''' <summary>
        ''' Создать коллекцию для динамического типа
        ''' </summary>
        Public Function CreateCollection(session As Session, internalId As Integer) As XPCollection
            Dim classInfo = GetTypeByInternalId(internalId)
            If classInfo Is Nothing Then Return Nothing
            Return New XPCollection(session, classInfo)
        End Function

        ''' <summary>
        ''' Создать новый объект динамического типа
        ''' </summary>
        Public Function CreateObject(session As Session, internalId As Integer) As XPDataObject
            Dim classInfo = GetTypeByInternalId(internalId)
            If classInfo Is Nothing Then Return Nothing
            Return New XPDataObject(session, classInfo)
        End Function

        ''' <summary>
        ''' Создать новый объект динамического типа по имени таблицы
        ''' </summary>
        Public Function CreateObjectByName(session As Session, tableName As String) As XPDataObject
            Dim classInfo = GetTypeByName(tableName)
            If classInfo Is Nothing Then Return Nothing
            Return New XPDataObject(session, classInfo)
        End Function

        ''' <summary>
        ''' Добавить новый тип в реестр
        ''' </summary>
        Public Sub RegisterType(spravochnik As Spravochnik, classInfo As XPClassInfo)
            _types(spravochnik.InternalId) = classInfo
            _typesByName(spravochnik.TableName) = classInfo
        End Sub

    End Class

End Namespace
