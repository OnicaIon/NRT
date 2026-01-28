Imports DevExpress.Xpo
Imports NRT.Core.Enums

Namespace Models.Metadata

    ''' <summary>
    ''' Связи между справочниками (метаданные)
    ''' Таблица SPS - определяет какие справочники связаны
    ''' Аналог E_PodcTab / Podcinen из MainLib
    ''' </summary>
    <Persistent("SPS")>
    Public Class SpravRelation
        Inherits XPObject

        Public Sub New()
        End Sub

        Public Sub New(session As Session)
            MyBase.New(session)
        End Sub

        ''' <summary>ID записи (legacy, ключ - Oid)</summary>
        <Persistent("SPS001")>
        Public Property LegacyId As Integer

        ''' <summary>ID главного справочника</summary>
        <Persistent("SPS002"), Association("MainSprav-Relations")>
        Public Property MainSpravochnik As Spravochnik

        ''' <summary>ID подчинённого справочника</summary>
        <Persistent("SPS003")>
        Public Property SecondarySpravochnikId As Integer

        ''' <summary>Внутренний ID связи (для enum)</summary>
        <Persistent("SPS004")>
        Public Property InternalId As Integer

        ''' <summary>Тип связи</summary>
        <Persistent("SPS005")>
        Public Property RelationType As ERelationType

        ''' <summary>Имя таблицы связей (для Many-to-Many)</summary>
        <Persistent("SPS006"), Size(50)>
        Public Property RelationTableName As String

    End Class

    ''' <summary>
    ''' Типы связей между справочниками
    ''' </summary>
    Public Enum ERelationType
        ''' <summary>Многие-ко-многим (через промежуточную таблицу)</summary>
        ManyToMany = 0

        ''' <summary>Один-ко-многим</summary>
        OneToMany = 1

        ''' <summary>Один-к-одному</summary>
        OneToOne = 2
    End Enum

End Namespace
