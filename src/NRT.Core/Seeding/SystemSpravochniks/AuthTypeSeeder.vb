Imports DevExpress.Xpo
Imports NRT.Core.Enums
Imports NRT.Core.Services

Namespace Seeding.SystemSpravochniks

    ''' <summary>
    ''' Сидер справочника Типы аутентификации
    ''' </summary>
    Public Class AuthTypeSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            Dim sprav = CreateSpravochnik(
                CType(14, ESystemSpravochnik), ' AuthType = 14
                "TAU",
                "Тип автора",
                "Tipul autorului",
                "Author Type",
                isReadOnly:=True,
                guiType:=EGuiType.Combobox
            )
            sprav.Save()

            ' Колонки
            AddColumn(sprav, "TAU001", EDataTypes.Numeric, "Код", "Cod", "Code",
                      maxLength:=13, isAutoFill:=True, displayOrder:=1)
            AddColumn(sprav, "TAU002", EDataTypes.String, "Название", "Denumire", "Name",
                      maxLength:=50, displayOrder:=2)
            AddColumn(sprav, "TAU003", EDataTypes.Numeric, "Примечание", "Notă", "Note",
                      displayOrder:=3)

            ' Значения по умолчанию
            AddDefault(sprav, EAuthType.Biometric, "Биометрические данные")
            AddDefault(sprav, EAuthType.Password, "Пароль")
            AddDefault(sprav, EAuthType.List, "Список")
            AddDefault(sprav, EAuthType.Chip, "Чип")
        End Sub

    End Class

End Namespace
