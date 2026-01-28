Imports DevExpress.Xpo
Imports NRT.Core.Enums
Imports NRT.Core.Services

Namespace Seeding.SystemSpravochniks

    ''' <summary>
    ''' Сидер справочника Дни недели
    ''' </summary>
    Public Class DaysOfWeekSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            Dim sprav = CreateSpravochnik(
                CType(7, ESystemSpravochnik), ' DaysOfWeek = 7
                "DNW",
                "Дни недели",
                "Zilele săptămânii",
                "Days of week",
                isReadOnly:=True,
                guiType:=EGuiType.Combobox
            )
            sprav.Save()

            ' Колонки
            AddColumn(sprav, "DNW001", EDataTypes.Numeric, "Код", "Cod", "Code",
                      maxLength:=13, isAutoFill:=True, displayOrder:=1)
            AddColumn(sprav, "DNW002", EDataTypes.String, "Название", "Denumire", "Name",
                      maxLength:=20, displayOrder:=2)
            AddColumn(sprav, "DNW003", EDataTypes.String, "Сокращение", "Abreviere", "Abbreviation",
                      maxLength:=5, displayOrder:=3)

            ' Значения по умолчанию
            AddDefault(sprav, 1, "Понедельник")
            AddDefault(sprav, 2, "Вторник")
            AddDefault(sprav, 3, "Среда")
            AddDefault(sprav, 4, "Четверг")
            AddDefault(sprav, 5, "Пятница")
            AddDefault(sprav, 6, "Суббота")
            AddDefault(sprav, 7, "Воскресенье")
        End Sub

    End Class

End Namespace
