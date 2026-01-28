Imports DevExpress.Xpo
Imports NRT.Core.Enums
Imports NRT.Core.Services

Namespace Seeding.SystemSpravochniks

    ''' <summary>
    ''' Сидер справочника Пользователи
    ''' </summary>
    Public Class UsersSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            Dim sprav = CreateSpravochnik(
                CType(2, ESystemSpravochnik), ' Users = 2
                "USR",
                "Системные Пользователи",
                "Utilizatori de sistem",
                "System Users",
                isHierarchical:=True
            )
            sprav.Save()

            ' Колонки
            AddColumn(sprav, "USR001", EDataTypes.Numeric, "Код", "Cod", "Code",
                      maxLength:=13, isAutoFill:=True, displayOrder:=1)
            AddColumn(sprav, "USR002", EDataTypes.VarChar, "Имя", "Nume", "Name",
                      maxLength:=100, displayOrder:=2)
            AddColumn(sprav, "USR003", EDataTypes.Numeric, "Примечание", "Notă", "Note",
                      displayOrder:=3)
            AddColumn(sprav, "USR004", EDataTypes.Password, "Пароль", "Parolă", "Password",
                      maxLength:=16, displayOrder:=4)
            AddColumn(sprav, "USR005", EDataTypes.Numeric, "Активен", "Activ", "Active",
                      displayOrder:=5, relatedSpravId:=CInt(ESystemSpravochnik.YesNo))
        End Sub

    End Class

End Namespace
