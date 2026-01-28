Imports DevExpress.Xpo
Imports NRT.Core.Enums
Imports NRT.Core.Services

Namespace Seeding.SystemSpravochniks

    ''' <summary>
    ''' Сидер справочника Протокол
    ''' </summary>
    Public Class ProtocolSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            Dim sprav = CreateSpravochnik(
                ESystemSpravochnik.Protocol,
                "PRT",
                "Протокол",
                "Protocol",
                "Protocol",
                isHierarchical:=False
            )
            sprav.Save()

            AddColumn(sprav, "PRT001", EDataTypes.Numeric, "Код", "Cod", "Code",
                      maxLength:=13, isAutoFill:=True, displayOrder:=1)
            AddColumn(sprav, "PRT002", EDataTypes.VarChar, "Название", "Denumire", "Name",
                      maxLength:=100, displayOrder:=2)
            AddColumn(sprav, "PRT003", EDataTypes.Numeric, "Примечание", "Notă", "Note",
                      displayOrder:=3)
            AddColumn(sprav, "PRT004", EDataTypes.Numeric, "Активен", "Activ", "Active",
                      displayOrder:=4, relatedSpravId:=CInt(ESystemSpravochnik.YesNo))
        End Sub
    End Class

    ''' <summary>
    ''' Сидер справочника Рабочие места
    ''' </summary>
    Public Class WorkplacesSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            Dim sprav = CreateSpravochnik(
                ESystemSpravochnik.Workplaces,
                "WRK",
                "Рабочие места",
                "Locuri de muncă",
                "Workplaces",
                isHierarchical:=False
            )
            sprav.Save()

            AddColumn(sprav, "WRK001", EDataTypes.Numeric, "Код", "Cod", "Code",
                      maxLength:=13, isAutoFill:=True, displayOrder:=1)
            AddColumn(sprav, "WRK002", EDataTypes.VarChar, "Название", "Denumire", "Name",
                      maxLength:=100, displayOrder:=2)
            AddColumn(sprav, "WRK003", EDataTypes.Numeric, "Примечание", "Notă", "Note",
                      displayOrder:=3)
            AddColumn(sprav, "WRK004", EDataTypes.Numeric, "Удалённое", "La distanță", "Is Remote",
                      displayOrder:=4, relatedSpravId:=CInt(ESystemSpravochnik.YesNo))
        End Sub
    End Class

    ''' <summary>
    ''' Сидер справочника Элементы клавиатуры
    ''' </summary>
    Public Class KeyboardKeysSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            Dim sprav = CreateSpravochnik(
                ESystemSpravochnik.KeyboardKeys,
                "KEY",
                "Элементы клавиатуры",
                "Elemente tastatură",
                "Keyboard Keys",
                isReadOnly:=True,
                guiType:=EGuiType.Combobox
            )
            sprav.Save()

            AddColumn(sprav, "KEY001", EDataTypes.Numeric, "Код", "Cod", "Code",
                      maxLength:=13, isAutoFill:=True, displayOrder:=1)
            AddColumn(sprav, "KEY002", EDataTypes.VarChar, "Название", "Denumire", "Name",
                      maxLength:=50, displayOrder:=2)
            AddColumn(sprav, "KEY003", EDataTypes.Numeric, "Примечание", "Notă", "Note",
                      displayOrder:=3)
        End Sub
    End Class

    ''' <summary>
    ''' Сидер справочника Отображения
    ''' </summary>
    Public Class DisplaysSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            Dim sprav = CreateSpravochnik(
                ESystemSpravochnik.Displays,
                "OTB",
                "Отображения",
                "Afișaje",
                "Displays",
                isHierarchical:=False
            )
            sprav.Save()

            AddColumn(sprav, "OTB001", EDataTypes.Numeric, "Код", "Cod", "Code",
                      maxLength:=13, isAutoFill:=True, displayOrder:=1)
            AddColumn(sprav, "OTB002", EDataTypes.VarChar, "Название", "Denumire", "Name",
                      maxLength:=100, displayOrder:=2)
            AddColumn(sprav, "OTB003", EDataTypes.Numeric, "Примечание", "Notă", "Note",
                      displayOrder:=3)
        End Sub
    End Class

    ''' <summary>
    ''' Сидер справочника Представления
    ''' </summary>
    Public Class ViewsSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            Dim sprav = CreateSpravochnik(
                ESystemSpravochnik.Views,
                "PRD",
                "Представления",
                "Vizualizări",
                "Views",
                isHierarchical:=False
            )
            sprav.Save()

            AddColumn(sprav, "PRD001", EDataTypes.Numeric, "Код", "Cod", "Code",
                      maxLength:=13, isAutoFill:=True, displayOrder:=1)
            AddColumn(sprav, "PRD002", EDataTypes.VarChar, "Название", "Denumire", "Name",
                      maxLength:=100, displayOrder:=2)
            AddColumn(sprav, "PRD003", EDataTypes.Numeric, "Примечание", "Notă", "Note",
                      displayOrder:=3)
        End Sub
    End Class

    ''' <summary>
    ''' Сидер справочника Разбивки
    ''' </summary>
    Public Class BreakdownsSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            Dim sprav = CreateSpravochnik(
                ESystemSpravochnik.Breakdowns,
                "RZB",
                "Разбивки",
                "Descompuneri",
                "Breakdowns",
                isHierarchical:=False
            )
            sprav.Save()

            AddColumn(sprav, "RZB001", EDataTypes.Numeric, "Код", "Cod", "Code",
                      maxLength:=13, isAutoFill:=True, displayOrder:=1)
            AddColumn(sprav, "RZB002", EDataTypes.VarChar, "Название", "Denumire", "Name",
                      maxLength:=100, displayOrder:=2)
            AddColumn(sprav, "RZB003", EDataTypes.Numeric, "Примечание", "Notă", "Note",
                      displayOrder:=3)
        End Sub
    End Class

    ''' <summary>
    ''' Сидер справочника Группы
    ''' </summary>
    Public Class GroupsSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            Dim sprav = CreateSpravochnik(
                ESystemSpravochnik.Groups,
                "GRP",
                "Группы",
                "Grupuri",
                "Groups",
                isHierarchical:=True
            )
            sprav.Save()

            AddColumn(sprav, "GRP001", EDataTypes.Numeric, "Код", "Cod", "Code",
                      maxLength:=13, isAutoFill:=True, displayOrder:=1)
            AddColumn(sprav, "GRP002", EDataTypes.VarChar, "Название", "Denumire", "Name",
                      maxLength:=100, displayOrder:=2)
            AddColumn(sprav, "GRP003", EDataTypes.Numeric, "Примечание", "Notă", "Note",
                      displayOrder:=3)
        End Sub
    End Class

    ''' <summary>
    ''' Сидер справочника Периодичность
    ''' </summary>
    Public Class PeriodicitySeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            Dim sprav = CreateSpravochnik(
                ESystemSpravochnik.Periodicity,
                "PER",
                "Периодичность",
                "Periodicitate",
                "Periodicity",
                isReadOnly:=True,
                guiType:=EGuiType.Combobox
            )
            sprav.Save()

            AddColumn(sprav, "PER001", EDataTypes.Numeric, "Код", "Cod", "Code",
                      maxLength:=13, isAutoFill:=True, displayOrder:=1)
            AddColumn(sprav, "PER002", EDataTypes.VarChar, "Название", "Denumire", "Name",
                      maxLength:=50, displayOrder:=2)

            ' Значения по умолчанию
            AddDefault(sprav, EPeriodicity.EveryDay, "Каждый день")
            AddDefault(sprav, EPeriodicity.EveryWeek, "Каждую неделю")
            AddDefault(sprav, EPeriodicity.EveryMonth, "Каждый месяц")
            AddDefault(sprav, EPeriodicity.EveryYear, "Каждый год")
        End Sub
    End Class

    ''' <summary>
    ''' Сидер справочника Настройки резервного копирования
    ''' </summary>
    Public Class BackupSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            Dim sprav = CreateSpravochnik(
                ESystemSpravochnik.Backup,
                "BAQ",
                "Настройки резервного копирования",
                "Setări backup",
                "Backup Settings",
                isHierarchical:=True,
                guiType:=EGuiType.ButonClick
            )
            sprav.Save()

            AddColumn(sprav, "BAQ001", EDataTypes.Numeric, "Код", "Cod", "Code",
                      maxLength:=13, isAutoFill:=True, displayOrder:=1)
            AddColumn(sprav, "BAQ002", EDataTypes.VarChar, "Название", "Denumire", "Name",
                      maxLength:=100, displayOrder:=2)
            AddColumn(sprav, "BAQ003", EDataTypes.Numeric, "Примечание", "Notă", "Note",
                      displayOrder:=3)
        End Sub
    End Class

    ''' <summary>
    ''' Сидер справочника Изображения
    ''' </summary>
    Public Class ImagesSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            Dim sprav = CreateSpravochnik(
                ESystemSpravochnik.Images,
                "IMG",
                "Изображения",
                "Imagini",
                "Images",
                isHierarchical:=False
            )
            sprav.Save()

            AddColumn(sprav, "IMG001", EDataTypes.Numeric, "Код", "Cod", "Code",
                      maxLength:=13, isAutoFill:=True, displayOrder:=1)
            AddColumn(sprav, "IMG002", EDataTypes.VarChar, "Название", "Denumire", "Name",
                      maxLength:=100, displayOrder:=2)
            AddColumn(sprav, "IMG003", EDataTypes.Images, "Изображение", "Imagine", "Image",
                      displayOrder:=3)
        End Sub
    End Class

End Namespace
