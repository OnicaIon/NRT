Imports DevExpress.Xpo
Imports NRT.Core.Enums

Namespace Models.Metadata

    ''' <summary>
    ''' Колонка справочника
    ''' Таблица SPK
    ''' </summary>
    <Persistent("SPK")>
    Public Class SpravColumn
        Inherits XPObject

        Public Sub New()
        End Sub

        Public Sub New(session As Session)
            MyBase.New(session)
        End Sub

        ''' <summary>ID колонки</summary>
        <Persistent("SPK001")>
        Public Property Id As Integer

        ''' <summary>Справочник-владелец</summary>
        <Persistent("SPK002"), Association("Spravochnik-Columns")>
        Public Property Spravochnik As Spravochnik

        ''' <summary>ID текста названия колонки</summary>
        <Persistent("SPK003")>
        Public Property NameTextId As Integer

        ''' <summary>Тип данных</summary>
        <Persistent("SPK004")>
        Public Property DataType As EDataTypes

        ''' <summary>Имя колонки в БД</summary>
        <Persistent("SPK005"), Size(50)>
        Public Property ColumnName As String

        ''' <summary>Ссылка на справочник (если тип > 0)</summary>
        <Persistent("SPK006")>
        Public Property RelatedSpravochnikId As Integer

        ''' <summary>Максимальная длина</summary>
        <Persistent("SPK007")>
        Public Property MaxLength As Integer

        ''' <summary>Точность (для numeric)</summary>
        <Persistent("SPK008")>
        Public Property Precision As Integer

        ''' <summary>Обязательное поле</summary>
        <Persistent("SPK009")>
        Public Property IsRequired As Boolean

        ''' <summary>Видимость в UI</summary>
        <Persistent("SPK010")>
        Public Property IsVisible As Boolean

        ''' <summary>Порядок отображения</summary>
        <Persistent("SPK011")>
        Public Property DisplayOrder As Integer

        ''' <summary>Значение по умолчанию</summary>
        <Persistent("SPK012"), Size(255)>
        Public Property DefaultValue As String

        ''' <summary>Автозаполнение (IDENTITY)</summary>
        <Persistent("SPK013")>
        Public Property AutoFill As EYesNo

        ''' <summary>Только для чтения</summary>
        <Persistent("SPK014")>
        Public Property IsReadOnly As Boolean

        ''' <summary>Специальный флаг (99999 = не генерировать имя)</summary>
        <Persistent("SPK015")>
        Public Property SpecialFlag As Integer

        ''' <summary>Ширина колонки в UI</summary>
        <Persistent("SPK016")>
        Public Property Width As Integer

        ''' <summary>Группировка</summary>
        <Persistent("SPK017")>
        Public Property GroupId As Integer

        ''' <summary>Индекс внутренний</summary>
        <Persistent("SPK019")>
        Public Property InternalIndex As Integer

    End Class

End Namespace
