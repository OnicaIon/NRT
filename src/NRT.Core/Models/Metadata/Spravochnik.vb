Imports DevExpress.Xpo
Imports NRT.Core.Enums

Namespace Models.Metadata

    ''' <summary>
    ''' Справочник (метаданные)
    ''' Таблица SPV
    ''' </summary>
    <Persistent("SPV")>
    Public Class Spravochnik
        Inherits XPObject

        Public Sub New()
        End Sub

        Public Sub New(session As Session)
            MyBase.New(session)
        End Sub

        ''' <summary>ID справочника</summary>
        <Persistent("SPV001")>
        Public Property Id As Integer

        ''' <summary>ID текстового ресурса с названием</summary>
        <Persistent("SPV002")>
        Public Property NameTextId As Integer

        ''' <summary>Имя таблицы в БД (например "USR", "YEN")</summary>
        <Persistent("SPV003"), Size(50)>
        Public Property TableName As String

        ''' <summary>Иерархический справочник</summary>
        <Persistent("SPV004")>
        Public Property IsHierarchical As Boolean

        ''' <summary>Максимальная глубина иерархии</summary>
        <Persistent("SPV005")>
        Public Property MaxHierarchyDepth As Integer

        ''' <summary>Автоинкремент ID</summary>
        <Persistent("SPV006")>
        Public Property AutoIncrement As Boolean

        ''' <summary>Уникальность значений</summary>
        <Persistent("SPV007")>
        Public Property IsUnique As Boolean

        ''' <summary>Версия справочника</summary>
        <Persistent("SPV008")>
        Public Property Version As Integer

        ''' <summary>Тип справочника</summary>
        <Persistent("SPV009")>
        Public Property SpvType As ESpvType

        ''' <summary>Тип GUI отображения</summary>
        <Persistent("SPV010")>
        Public Property GuiType As EGuiType

        ''' <summary>Кэшировать (создавать триггеры)</summary>
        <Persistent("SPV011")>
        Public Property IsCached As Boolean

        ''' <summary>Внутренний ID (E_SPV enum)</summary>
        <Persistent("SPV012")>
        Public Property InternalId As Integer

        ''' <summary>Только для чтения</summary>
        <Persistent("SPV013")>
        Public Property IsReadOnly As Boolean

        ' === Связи ===

        <Association("Spravochnik-Columns")>
        Public ReadOnly Property Columns As XPCollection(Of SpravColumn)
            Get
                Return GetCollection(Of SpravColumn)(NameOf(Columns))
            End Get
        End Property

        <Association("Spravochnik-Defaults")>
        Public ReadOnly Property DefaultValues As XPCollection(Of SpravDefault)
            Get
                Return GetCollection(Of SpravDefault)(NameOf(DefaultValues))
            End Get
        End Property

        <Association("MainSprav-Relations")>
        Public ReadOnly Property Relations As XPCollection(Of SpravRelation)
            Get
                Return GetCollection(Of SpravRelation)(NameOf(Relations))
            End Get
        End Property

    End Class

End Namespace
