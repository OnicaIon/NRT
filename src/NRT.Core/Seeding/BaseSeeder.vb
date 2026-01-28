Imports DevExpress.Xpo
Imports NRT.Core.Enums
Imports NRT.Core.Models.Metadata
Imports NRT.Core.Services

Namespace Seeding

    ''' <summary>
    ''' Базовый класс для сидеров
    ''' </summary>
    Public MustInherit Class BaseSeeder

        Protected ReadOnly Session As Session
        Protected ReadOnly Localization As LocalizationService

        Public Sub New(session As Session, localization As LocalizationService)
            Me.Session = session
            Me.Localization = localization
        End Sub

        ''' <summary>
        ''' Выполнить заполнение
        ''' </summary>
        Public MustOverride Sub Seed()

        ''' <summary>
        ''' Добавить текст на всех языках
        ''' </summary>
        Protected Function AddText(russian As String,
                                    Optional romanian As String = Nothing,
                                    Optional english As String = Nothing) As Integer
            Return Localization.AddText(russian, romanian, english)
        End Function

        ''' <summary>
        ''' Создать справочник
        ''' </summary>
        Protected Function CreateSpravochnik(internalId As ESystemSpravochnik,
                                              tableName As String,
                                              nameRu As String,
                                              nameRom As String,
                                              nameEng As String,
                                              Optional isHierarchical As Boolean = False,
                                              Optional isReadOnly As Boolean = False,
                                              Optional guiType As EGuiType = EGuiType.Grid) As Spravochnik

            Dim nameId = AddText(nameRu, nameRom, nameEng)

            Dim sprav As New Spravochnik(Session) With {
                .InternalId = CInt(internalId),
                .TableName = tableName,
                .NameTextId = nameId,
                .IsHierarchical = isHierarchical,
                .AutoIncrement = True,
                .IsUnique = True,
                .SpvType = ESpvType.System,
                .GuiType = guiType,
                .IsCached = True,
                .IsReadOnly = isReadOnly
            }

            Return sprav
        End Function

        ''' <summary>
        ''' Добавить колонку в справочник
        ''' </summary>
        Protected Function AddColumn(sprav As Spravochnik,
                                      columnName As String,
                                      dataType As EDataTypes,
                                      nameRu As String,
                                      nameRom As String,
                                      nameEng As String,
                                      Optional maxLength As Integer = 0,
                                      Optional isAutoFill As Boolean = False,
                                      Optional displayOrder As Integer = 0,
                                      Optional relatedSpravId As Integer = 0) As SpravColumn

            Dim nameId = AddText(nameRu, nameRom, nameEng)

            Dim column As New SpravColumn(Session) With {
                .Spravochnik = sprav,
                .ColumnName = columnName,
                .DataType = dataType,
                .NameTextId = nameId,
                .MaxLength = maxLength,
                .AutoFill = If(isAutoFill, EYesNo.Yes, EYesNo.No),
                .DisplayOrder = displayOrder,
                .IsVisible = True,
                .RelatedSpravochnikId = relatedSpravId
            }
            column.Save()

            Return column
        End Function

        ''' <summary>
        ''' Добавить значение по умолчанию
        ''' </summary>
        Protected Function AddDefault(sprav As Spravochnik,
                                       code As Integer,
                                       value As String) As SpravDefault

            Dim def As New SpravDefault(Session) With {
                .Spravochnik = sprav,
                .Code = code,
                .Value = value
            }
            def.Save()

            Return def
        End Function

    End Class

End Namespace
