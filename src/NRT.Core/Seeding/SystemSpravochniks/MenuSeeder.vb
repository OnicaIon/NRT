Imports DevExpress.Xpo
Imports NRT.Core.Enums
Imports NRT.Core.Services

Namespace Seeding.SystemSpravochniks

    ''' <summary>
    ''' Сидер справочника Меню
    ''' </summary>
    Public Class MenuSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            Dim sprav = CreateSpravochnik(
                CType(5, ESystemSpravochnik), ' Menu = 5
                "MNU",
                "Меню",
                "Meniu",
                "Menu",
                isHierarchical:=True
            )
            sprav.Save()

            ' Колонки
            AddColumn(sprav, "MNU001", EDataTypes.Numeric, "Код", "Cod", "Code",
                      maxLength:=13, isAutoFill:=True, displayOrder:=1)
            AddColumn(sprav, "MNU002", EDataTypes.VarChar, "Название", "Denumire", "Name",
                      maxLength:=100, displayOrder:=2)
            AddColumn(sprav, "MNU003", EDataTypes.Numeric, "Примечание", "Notă", "Note",
                      displayOrder:=3)
            AddColumn(sprav, "MNU004", EDataTypes.Numeric, "Код действия", "Codul acțiunii", "Action Code",
                      displayOrder:=4)
        End Sub

    End Class

End Namespace
