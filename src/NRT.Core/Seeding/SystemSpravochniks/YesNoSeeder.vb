Imports DevExpress.Xpo
Imports NRT.Core.Enums
Imports NRT.Core.Services

Namespace Seeding.SystemSpravochniks

    ''' <summary>
    ''' Сидер справочника Да/Нет
    ''' </summary>
    Public Class YesNoSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            ' Создаём справочник
            Dim sprav = CreateSpravochnik(
                CType(6, ESystemSpravochnik), ' YesNo = 6
                "YEN",
                "Да - Нет",
                "Da - Nu",
                "Yes - No",
                isReadOnly:=True,
                guiType:=EGuiType.Combobox
            )
            sprav.Save()

            ' Колонки
            AddColumn(sprav, "YEN001", EDataTypes.Numeric, "Код", "Cod", "Code",
                      maxLength:=13, isAutoFill:=True, displayOrder:=1)
            AddColumn(sprav, "YEN002", EDataTypes.String, "Название", "Denumire", "Name",
                      maxLength:=50, displayOrder:=2)
            AddColumn(sprav, "YEN003", EDataTypes.Numeric, "Примечание", "Notă", "Note",
                      displayOrder:=3)

            ' Значения по умолчанию
            AddDefault(sprav, EYesNo.No, "Нет")
            AddDefault(sprav, EYesNo.Yes, "Да")
        End Sub

    End Class

End Namespace
