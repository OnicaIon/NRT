Imports DevExpress.Xpo

Namespace Models.Metadata

    ''' <summary>
    ''' Данные табличных частей (Many-to-Many связи между записями)
    ''' Таблица SVY - хранит связи между записями разных справочников
    ''' Аналог Tab_Add/Tab_Delete/Tab_Update из MainLib
    ''' </summary>
    <Persistent("SVY")>
    Public Class TablePart
        Inherits XPObject

        Public Sub New()
        End Sub

        Public Sub New(session As Session)
            MyBase.New(session)
        End Sub

        ''' <summary>ID записи (legacy, ключ - Oid)</summary>
        <Persistent("SVY001")>
        Public Property LegacyId As Integer

        ''' <summary>ID связи из SPS (определяет тип связи)</summary>
        <Persistent("SVY002")>
        Public Property RelationId As Integer

        ''' <summary>ID записи из подчинённого справочника</summary>
        <Persistent("SVY003")>
        Public Property SecondaryRecordId As Integer

        ''' <summary>ID записи из главного справочника</summary>
        <Persistent("SVY004")>
        Public Property MasterRecordId As Integer

        ''' <summary>Порядок сортировки</summary>
        <Persistent("SVY005")>
        Public Property SortOrder As Integer

        ''' <summary>Флаг по умолчанию</summary>
        <Persistent("SVY006")>
        Public Property IsDefault As Integer

    End Class

End Namespace
