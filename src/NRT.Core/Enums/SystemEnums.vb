Namespace Enums

    ''' <summary>
    ''' Да/Нет
    ''' </summary>
    Public Enum EYesNo
        No = 0
        Yes = 1
    End Enum

    ''' <summary>
    ''' Тип справочника
    ''' </summary>
    Public Enum ESpvType
        Simple = 1
        Ierarh = 2
        Complex = 3
        System = 0
    End Enum

    ''' <summary>
    ''' Тип GUI отображения
    ''' </summary>
    Public Enum EGuiType
        Combobox = 1
        ButonClick = 2
        Grid = 0
        Tree = 3
        List = 4
    End Enum

    ''' <summary>
    ''' Системные справочники (InternalId)
    ''' Аналог Main.E_SPV из MainLib
    ''' </summary>
    Public Enum ESystemSpravochnik
        All = 0
        Protocol = 1
        Users = 2
        UserGroups = 3
        Workplaces = 4
        Menu = 5
        YesNo = 6
        DaysOfWeek = 7
        Months = 8
        KeyboardKeys = 9
        Displays = 10           ' Otob - Отображения
        Views = 11              ' PredStv - Представления
        Breakdowns = 12         ' RazBiv - Разбивки
        Groups = 13             ' Grup - Группы
        AuthType = 14           ' TypeOfAut - Типы авторизации
        Backup = 15             ' BakUp - Настройки резервного копирования
        Periodicity = 16        ' Periodical - Периодичность
        Images = 17             ' Images - Изображения
    End Enum

    ''' <summary>
    ''' Связи между справочниками (табличные части)
    ''' Аналог Main.E_TabCeasti из MainLib
    ''' </summary>
    Public Enum ETableParts
        UserGroup_User = 1      ' Группы пользователей ↔ Пользователи
        UserGroup_Menu = 2      ' Группы пользователей ↔ Меню
        Display_View = 3        ' Отображения ↔ Представления
        View_Breakdown = 4      ' Представления ↔ Разбивки
    End Enum

    ''' <summary>
    ''' Типы аутентификации
    ''' </summary>
    Public Enum EAuthType
        Biometric = 1
        Password = 2
        List = 3
        BiometricSecure = 4
        Chip = 5
    End Enum

    ''' <summary>
    ''' Периодичность
    ''' </summary>
    Public Enum EPeriodicity
        EveryDay = 1
        EveryWeek = 2
        EveryMonth = 3
        EveryYear = 4
    End Enum

End Namespace
