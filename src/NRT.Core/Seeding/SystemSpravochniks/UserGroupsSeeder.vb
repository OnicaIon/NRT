Imports DevExpress.Xpo
Imports NRT.Core.Enums
Imports NRT.Core.Services

Namespace Seeding.SystemSpravochniks

    ''' <summary>
    ''' Сидер справочника Группы пользователей
    ''' </summary>
    Public Class UserGroupsSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            Dim sprav = CreateSpravochnik(
                CType(3, ESystemSpravochnik), ' UserGroups = 3
                "UGS",
                "Группы пользователей",
                "Grupuri de utilizatori",
                "User Groups",
                isHierarchical:=False
            )
            sprav.Save()

            ' Колонки
            AddColumn(sprav, "UGS001", EDataTypes.Numeric, "Код", "Cod", "Code",
                      maxLength:=13, isAutoFill:=True, displayOrder:=1)
            AddColumn(sprav, "UGS002", EDataTypes.VarChar, "Название", "Denumire", "Name",
                      maxLength:=100, displayOrder:=2)
            AddColumn(sprav, "UGS003", EDataTypes.Numeric, "Примечание", "Notă", "Note",
                      displayOrder:=3)
        End Sub

    End Class

End Namespace
