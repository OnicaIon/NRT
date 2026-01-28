Imports DevExpress.Xpo

Namespace Models.Metadata

    ''' <summary>
    ''' Значения по умолчанию для справочника
    ''' Таблица SPP
    ''' </summary>
    <Persistent("SPP")>
    Public Class SpravDefault
        Inherits XPObject

        Public Sub New()
        End Sub

        Public Sub New(session As Session)
            MyBase.New(session)
        End Sub

        ''' <summary>ID записи</summary>
        <Persistent("SPP001")>
        Public Property Id As Integer

        ''' <summary>Справочник-владелец</summary>
        <Persistent("SPP002"), Association("Spravochnik-Defaults")>
        Public Property Spravochnik As Spravochnik

        ''' <summary>Код значения</summary>
        <Persistent("SPP003")>
        Public Property Code As Integer

        ''' <summary>Текст значения</summary>
        <Persistent("SPP004"), Size(255)>
        Public Property Value As String

    End Class

End Namespace
