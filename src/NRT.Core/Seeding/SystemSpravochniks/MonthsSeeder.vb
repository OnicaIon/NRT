Imports DevExpress.Xpo
Imports NRT.Core.Enums
Imports NRT.Core.Services

Namespace Seeding.SystemSpravochniks

    ''' <summary>
    ''' Сидер справочника Месяцы
    ''' </summary>
    Public Class MonthsSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            Dim sprav = CreateSpravochnik(
                CType(8, ESystemSpravochnik), ' Months = 8
                "MON",
                "Месяцы",
                "Luni",
                "Months",
                isReadOnly:=True,
                guiType:=EGuiType.Combobox
            )
            sprav.Save()

            ' Колонки
            AddColumn(sprav, "MON001", EDataTypes.Numeric, "Код", "Cod", "Code",
                      maxLength:=13, isAutoFill:=True, displayOrder:=1)
            AddColumn(sprav, "MON002", EDataTypes.String, "Название", "Denumire", "Name",
                      maxLength:=20, displayOrder:=2)

            ' Значения по умолчанию
            AddDefault(sprav, 1, "Январь")
            AddDefault(sprav, 2, "Февраль")
            AddDefault(sprav, 3, "Март")
            AddDefault(sprav, 4, "Апрель")
            AddDefault(sprav, 5, "Май")
            AddDefault(sprav, 6, "Июнь")
            AddDefault(sprav, 7, "Июль")
            AddDefault(sprav, 8, "Август")
            AddDefault(sprav, 9, "Сентябрь")
            AddDefault(sprav, 10, "Октябрь")
            AddDefault(sprav, 11, "Ноябрь")
            AddDefault(sprav, 12, "Декабрь")
        End Sub

    End Class

End Namespace
