Namespace Enums

    ''' <summary>
    ''' Типы данных для колонок справочников
    ''' Соответствует E_DataTypes из MainLib
    ''' </summary>
    Public Enum EDataTypes
        ''' <summary>Целое число -> numeric(MaxLen, Precision) IDENTITY</summary>
        Numeric = -3

        ''' <summary>Дата и время -> datetime</summary>
        DateTime = -2

        ''' <summary>Строка фиксированной длины -> nchar(MaxLen)</summary>
        [String] = -1

        ''' <summary>Время -> nchar(10)</summary>
        Time = -4

        ''' <summary>ID изображения -> numeric(13, 0)</summary>
        Images = -8

        ''' <summary>ID файла -> numeric(13, 0)</summary>
        Files = -9

        ''' <summary>Биометрический ID -> numeric(13, 0)</summary>
        Bio = -10

        ''' <summary>Уникальный идентификатор -> uniqueidentifier</summary>
        Guid = -11

        ''' <summary>Цвет -> numeric(10, 0)</summary>
        Color = -12

        ''' <summary>Строка переменной длины -> nvarchar(MaxLen)</summary>
        VarChar = -14

        ''' <summary>Множественные группы -> numeric(13, 0)</summary>
        MultiGroups = -15

        ''' <summary>Новый биометрический ID -> numeric(13, 0)</summary>
        BioNew = -16

        ''' <summary>Пароль (MD5 хеш) -> binary(16)</summary>
        Password = -17

        ''' <summary>XML данные -> nvarchar(3000)</summary>
        XmlData = -18

        ''' <summary>Статус -> numeric(5, 0)</summary>
        Status = -19
    End Enum

End Namespace
