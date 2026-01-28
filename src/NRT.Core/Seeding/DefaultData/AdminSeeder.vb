Imports System.Security.Cryptography
Imports System.Text
Imports DevExpress.Xpo
Imports NRT.Core.Dynamic
Imports NRT.Core.Enums
Imports NRT.Core.Services

Namespace Seeding.DefaultData

    ''' <summary>
    ''' Создание пользователя Администратор
    ''' Аналог InsertAdminsRight() из MainLib
    ''' </summary>
    Public Class AdminSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            CreateAdminUser()
            CreateAdminGroup()
        End Sub

        Private Sub CreateAdminUser()
            Dim registry = DynamicTypeRegistry.Instance
            If Not registry.IsInitialized Then Return

            Dim usersClass = registry.GetTypeByInternalId(ESystemSpravochnik.Users)
            If usersClass Is Nothing Then Return

            ' Создаём объект пользователя (динамический тип)
            Dim admin = registry.CreateObject(Session, CInt(ESystemSpravochnik.Users))
            If admin Is Nothing Then Return

            ' Устанавливаем значения
            Dim nameField = usersClass.GetMember("USR002")
            Dim passField = usersClass.GetMember("USR004")
            Dim activeField = usersClass.GetMember("USR005")

            If nameField IsNot Nothing Then nameField.SetValue(admin, "Администратор")
            If passField IsNot Nothing Then passField.SetValue(admin, GetEmptyPasswordHash())
            If activeField IsNot Nothing Then activeField.SetValue(admin, CDec(EYesNo.Yes))

            admin.Save()

            System.Console.WriteLine("  + Создан пользователь: Администратор")
        End Sub

        Private Sub CreateAdminGroup()
            Dim registry = DynamicTypeRegistry.Instance
            If Not registry.IsInitialized Then Return

            Dim groupsClass = registry.GetTypeByInternalId(ESystemSpravochnik.UserGroups)
            If groupsClass Is Nothing Then Return

            ' Создаём группу (динамический тип)
            Dim adminGroup = registry.CreateObject(Session, CInt(ESystemSpravochnik.UserGroups))
            If adminGroup Is Nothing Then Return

            Dim nameField = groupsClass.GetMember("UGS002")
            If nameField IsNot Nothing Then nameField.SetValue(adminGroup, "Администраторы")

            adminGroup.Save()

            System.Console.WriteLine("  + Создана группа: Администраторы")
        End Sub

        ''' <summary>
        ''' MD5 хеш пустого пароля
        ''' </summary>
        Private Function GetEmptyPasswordHash() As Byte()
            Dim md5Hasher As MD5 = MD5.Create()
            Return md5Hasher.ComputeHash(Encoding.UTF8.GetBytes(""))
        End Function

    End Class

End Namespace
