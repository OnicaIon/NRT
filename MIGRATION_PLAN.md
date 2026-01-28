# План миграции RetailMaster на .NET 8

## Проект: NRT (New Retail Technology)
**Дата**: 28 января 2026
**Целевая платформа**: .NET 8, VB.NET, DevExpress XPO 24.x
**Подход**: Полностью XPO (включая динамические типы)

---

## Архитектура: Полностью XPO

```
┌─────────────────────────────────────────────────────────────┐
│  СТАТИЧЕСКИЕ XPO КЛАССЫ (компилируемые)                     │
│  Spravochnik, SpravColumn, TextResource, ReplicationLog...  │
│  Создаются через session.UpdateSchema()                     │
└─────────────────────────────────────────────────────────────┘
                            ↓
                    читаем метаданные
                            ↓
┌─────────────────────────────────────────────────────────────┐
│  ДИНАМИЧЕСКИЕ XPO КЛАССЫ (runtime)                          │
│  Users, Products, Menu... → XPDictionary.CreateClass()      │
│  Структура из SPV/SPK, полная поддержка LINQ/XPQuery        │
└─────────────────────────────────────────────────────────────┘
```

---

## Фаза 1: Структура Solution

```
C:\Retail\NRT\
├── NRT.sln
├── src\
│   ├── NRT.Core\                        # Ядро
│   │   ├── NRT.Core.vbproj
│   │   ├── Models\
│   │   │   ├── Metadata\                # Статические XPO классы
│   │   │   │   ├── Spravochnik.vb       # SPV
│   │   │   │   ├── SpravColumn.vb       # SPK
│   │   │   │   ├── SpravDefault.vb      # SPP
│   │   │   │   ├── TextResource.vb      # TXT (многоязычный)
│   │   │   │   └── TablePart.vb         # SVY
│   │   │   ├── Hierarchy\
│   │   │   │   └── HierarchyData.vb     # IEE
│   │   │   ├── Replication\
│   │   │   │   ├── TransactionData.vb   # TRAD
│   │   │   │   └── ReplicationLog.vb    # TRAP
│   │   │   └── System\
│   │   │       └── VersionLog.vb
│   │   ├── Enums\
│   │   │   ├── DataTypes.vb
│   │   │   ├── Languages.vb             # Языки: Ru, Rom, Eng
│   │   │   └── SystemEnums.vb           # YesNo, SpvType, etc.
│   │   └── Interfaces\
│   │       └── ISuperclass.vb
│   │
│   ├── NRT.Dynamic\                     # Динамические XPO типы
│   │   ├── NRT.Dynamic.vbproj
│   │   ├── DynamicTypeBuilder.vb        # Создание XPO классов в runtime
│   │   ├── DynamicTypeRegistry.vb       # Реестр динамических типов
│   │   └── TypeMapping.vb               # EDataTypes → CLR Type
│   │
│   ├── NRT.Data\                        # Доступ к данным
│   │   ├── NRT.Data.vbproj
│   │   ├── Context\
│   │   │   ├── NrtDataLayer.vb          # XPO DataLayer
│   │   │   └── NrtUnitOfWork.vb
│   │   └── Repositories\
│   │       ├── SpravochnikRepository.vb
│   │       └── DynamicRepository.vb     # Работа с динамическими типами
│   │
│   ├── NRT.Seeding\                     # НАЧАЛЬНОЕ ЗАПОЛНЕНИЕ
│   │   ├── NRT.Seeding.vbproj
│   │   ├── DatabaseSeeder.vb            # Главный класс
│   │   ├── SystemSpravochniks\          # Системные справочники
│   │   │   ├── YesNoSeeder.vb           # Да/Нет
│   │   │   ├── AuthTypeSeeder.vb        # Типы аутентификации
│   │   │   ├── DaysOfWeekSeeder.vb      # Дни недели
│   │   │   ├── MonthsSeeder.vb          # Месяцы
│   │   │   ├── UsersSeeder.vb           # Пользователи
│   │   │   ├── UserGroupsSeeder.vb      # Группы пользователей
│   │   │   ├── MenuSeeder.vb            # Меню
│   │   │   └── WorkplacesSeeder.vb      # Рабочие места
│   │   ├── DefaultData\
│   │   │   ├── AdminSeeder.vb           # Создание администратора
│   │   │   └── DefaultValuesSeeder.vb   # SPP значения
│   │   └── Localization\
│   │       ├── TextSeeder.vb            # Заполнение TXT
│   │       └── Resources\
│   │           ├── Texts.ru.json
│   │           ├── Texts.rom.json
│   │           └── Texts.eng.json
│   │
│   └── NRT.Services\
│       ├── NRT.Services.vbproj
│       └── SpravochnikService.vb
│
├── tests\
│   └── NRT.Tests\
│       └── NRT.Tests.vbproj
│
└── tools\
    └── NRT.DbMigrator\
        └── NRT.DbMigrator.vbproj
```

---

## Фаза 2: Многоязычность

### 2.1 Перечисление языков (Languages.vb)

```vb
Namespace Enums

    ''' <summary>
    ''' Поддерживаемые языки системы
    ''' </summary>
    Public Enum ELanguage
        ''' <summary>Русский (1)</summary>
        Russian = 1

        ''' <summary>Румынский (2)</summary>
        Romanian = 2

        ''' <summary>Английский (3)</summary>
        English = 3
    End Enum

    ''' <summary>
    ''' Расширения для работы с языками
    ''' </summary>
    Public Module LanguageExtensions

        ''' <summary>
        ''' Получить код языка для БД
        ''' </summary>
        Public Function ToDbCode(lang As ELanguage) As Integer
            Return CInt(lang)
        End Function

        ''' <summary>
        ''' Получить имя колонки для языка
        ''' </summary>
        Public Function ToColumnName(lang As ELanguage) As String
            Select Case lang
                Case ELanguage.Russian : Return "TXT002"
                Case ELanguage.Romanian : Return "TXT003"
                Case ELanguage.English : Return "TXT004"
                Case Else : Return "TXT002"
            End Select
        End Function

        ''' <summary>
        ''' Получить название языка
        ''' </summary>
        Public Function GetName(lang As ELanguage) As String
            Select Case lang
                Case ELanguage.Russian : Return "Русский"
                Case ELanguage.Romanian : Return "Română"
                Case ELanguage.English : Return "English"
                Case Else : Return "Unknown"
            End Select
        End Function

    End Module

End Namespace
```

### 2.2 Многоязычная таблица TXT (TextResource.vb)

```vb
Imports DevExpress.Xpo

Namespace Models.Metadata

    ''' <summary>
    ''' Текстовые ресурсы (многоязычные)
    ''' Таблица TXT
    ''' </summary>
    <Persistent("TXT")>
    Public Class TextResource
        Inherits XPObject

        Public Sub New()
        End Sub

        Public Sub New(session As Session)
            MyBase.New(session)
        End Sub

        ''' <summary>ID текстового ресурса</summary>
        <Key(True), Persistent("TXT001")>
        Public Property Id As Integer

        ''' <summary>Текст на русском языке (1)</summary>
        <Persistent("TXT002"), Size(500)>
        Public Property TextRussian As String

        ''' <summary>Текст на румынском языке (2)</summary>
        <Persistent("TXT003"), Size(500)>
        Public Property TextRomanian As String

        ''' <summary>Текст на английском языке (3)</summary>
        <Persistent("TXT004"), Size(500)>
        Public Property TextEnglish As String

        ''' <summary>
        ''' Получить текст на указанном языке
        ''' </summary>
        Public Function GetText(language As ELanguage) As String
            Select Case language
                Case ELanguage.Russian : Return TextRussian
                Case ELanguage.Romanian : Return If(String.IsNullOrEmpty(TextRomanian), TextRussian, TextRomanian)
                Case ELanguage.English : Return If(String.IsNullOrEmpty(TextEnglish), TextRussian, TextEnglish)
                Case Else : Return TextRussian
            End Select
        End Function

        ''' <summary>
        ''' Установить текст на указанном языке
        ''' </summary>
        Public Sub SetText(language As ELanguage, text As String)
            Select Case language
                Case ELanguage.Russian : TextRussian = text
                Case ELanguage.Romanian : TextRomanian = text
                Case ELanguage.English : TextEnglish = text
            End Select
        End Sub

        ''' <summary>
        ''' Создать текстовый ресурс с текстами на всех языках
        ''' </summary>
        Public Shared Function Create(session As Session,
                                       russian As String,
                                       Optional romanian As String = Nothing,
                                       Optional english As String = Nothing) As TextResource
            Dim resource As New TextResource(session) With {
                .TextRussian = russian,
                .TextRomanian = If(romanian, russian),
                .TextEnglish = If(english, russian)
            }
            Return resource
        End Function

    End Class

End Namespace
```

### 2.3 Сервис локализации (LocalizationService.vb)

```vb
Imports DevExpress.Xpo

Namespace Services

    ''' <summary>
    ''' Сервис локализации - аналог super.TR() из MainLib
    ''' </summary>
    Public Class LocalizationService

        Private ReadOnly _session As Session
        Private ReadOnly _cache As New Dictionary(Of Integer, TextResource)
        Private _currentLanguage As ELanguage = ELanguage.Russian

        Public Sub New(session As Session)
            _session = session
        End Sub

        ''' <summary>
        ''' Текущий язык системы
        ''' </summary>
        Public Property CurrentLanguage As ELanguage
            Get
                Return _currentLanguage
            End Get
            Set(value As ELanguage)
                _currentLanguage = value
            End Set
        End Property

        ''' <summary>
        ''' Получить перевод по ID (аналог super.TR)
        ''' </summary>
        Public Function TR(textId As Integer) As String
            Dim resource = GetResource(textId)
            Return If(resource?.GetText(_currentLanguage), $"[{textId}]")
        End Function

        ''' <summary>
        ''' Добавить новый текстовый ресурс
        ''' </summary>
        Public Function AddText(russian As String,
                                 Optional romanian As String = Nothing,
                                 Optional english As String = Nothing) As Integer
            Dim resource = TextResource.Create(_session, russian, romanian, english)
            resource.Save()
            _cache(resource.Id) = resource
            Return resource.Id
        End Function

        ''' <summary>
        ''' Получить ресурс из кэша или БД
        ''' </summary>
        Private Function GetResource(textId As Integer) As TextResource
            If _cache.ContainsKey(textId) Then
                Return _cache(textId)
            End If

            Dim resource = _session.GetObjectByKey(Of TextResource)(textId)
            If resource IsNot Nothing Then
                _cache(textId) = resource
            End If
            Return resource
        End Function

        ''' <summary>
        ''' Очистить кэш
        ''' </summary>
        Public Sub ClearCache()
            _cache.Clear()
        End Sub

    End Class

End Namespace
```

---

## Фаза 3: Статические XPO модели

### 3.1 Spravochnik (SPV)

```vb
Imports DevExpress.Xpo

Namespace Models.Metadata

    ''' <summary>
    ''' Справочник (метаданные)
    ''' Таблица SPV
    ''' </summary>
    <Persistent("SPV")>
    Public Class Spravochnik
        Inherits XPObject

        Public Sub New()
        End Sub

        Public Sub New(session As Session)
            MyBase.New(session)
        End Sub

        <Key(True), Persistent("SPV001")>
        Public Property Id As Integer

        ''' <summary>ID текстового ресурса с названием</summary>
        <Persistent("SPV002")>
        Public Property NameTextId As Integer

        ''' <summary>Имя таблицы в БД (например "USR", "YEN")</summary>
        <Persistent("SPV003"), Size(50)>
        Public Property TableName As String

        ''' <summary>Иерархический справочник</summary>
        <Persistent("SPV004")>
        Public Property IsHierarchical As Boolean

        ''' <summary>Максимальная глубина иерархии</summary>
        <Persistent("SPV005")>
        Public Property MaxHierarchyDepth As Integer

        ''' <summary>Автоинкремент ID</summary>
        <Persistent("SPV006")>
        Public Property AutoIncrement As Boolean

        ''' <summary>Уникальность значений</summary>
        <Persistent("SPV007")>
        Public Property IsUnique As Boolean

        ''' <summary>Версия справочника</summary>
        <Persistent("SPV008")>
        Public Property Version As Integer

        ''' <summary>Тип справочника</summary>
        <Persistent("SPV009")>
        Public Property SpvType As ESpvType

        ''' <summary>Тип GUI отображения</summary>
        <Persistent("SPV010")>
        Public Property GuiType As EGuiType

        ''' <summary>Кэшировать (создавать триггеры)</summary>
        <Persistent("SPV011")>
        Public Property IsCached As Boolean

        ''' <summary>Внутренний ID (E_SPV enum)</summary>
        <Persistent("SPV012")>
        Public Property InternalId As Integer

        ''' <summary>Только для чтения</summary>
        <Persistent("SPV013")>
        Public Property IsReadOnly As Boolean

        ' === Связи ===

        <Association("Spravochnik-Columns")>
        Public ReadOnly Property Columns As XPCollection(Of SpravColumn)
            Get
                Return GetCollection(Of SpravColumn)(NameOf(Columns))
            End Get
        End Property

        <Association("Spravochnik-Defaults")>
        Public ReadOnly Property DefaultValues As XPCollection(Of SpravDefault)
            Get
                Return GetCollection(Of SpravDefault)(NameOf(DefaultValues))
            End Get
        End Property

        ' === Навигация ===

        ''' <summary>Получить название на текущем языке</summary>
        Public Function GetName(localization As LocalizationService) As String
            Return localization.TR(NameTextId)
        End Function

    End Class

End Namespace
```

### 3.2 SpravColumn (SPK)

```vb
Imports DevExpress.Xpo

Namespace Models.Metadata

    ''' <summary>
    ''' Колонка справочника
    ''' Таблица SPK
    ''' </summary>
    <Persistent("SPK")>
    Public Class SpravColumn
        Inherits XPObject

        Public Sub New()
        End Sub

        Public Sub New(session As Session)
            MyBase.New(session)
        End Sub

        <Key(True), Persistent("SPK001")>
        Public Property Id As Integer

        ''' <summary>Справочник-владелец</summary>
        <Persistent("SPK002"), Association("Spravochnik-Columns")>
        Public Property Spravochnik As Spravochnik

        ''' <summary>ID текста названия колонки</summary>
        <Persistent("SPK003")>
        Public Property NameTextId As Integer

        ''' <summary>Тип данных</summary>
        <Persistent("SPK004")>
        Public Property DataType As EDataTypes

        ''' <summary>Имя колонки в БД</summary>
        <Persistent("SPK005"), Size(50)>
        Public Property ColumnName As String

        ''' <summary>Ссылка на справочник (если тип > 0)</summary>
        <Persistent("SPK006")>
        Public Property RelatedSpravochnikId As Integer

        ''' <summary>Максимальная длина</summary>
        <Persistent("SPK007")>
        Public Property MaxLength As Integer

        ''' <summary>Точность (для numeric)</summary>
        <Persistent("SPK008")>
        Public Property Precision As Integer

        ''' <summary>Обязательное поле</summary>
        <Persistent("SPK009")>
        Public Property IsRequired As Boolean

        ''' <summary>Видимость в UI</summary>
        <Persistent("SPK010")>
        Public Property IsVisible As Boolean

        ''' <summary>Порядок отображения</summary>
        <Persistent("SPK011")>
        Public Property DisplayOrder As Integer

        ''' <summary>Значение по умолчанию</summary>
        <Persistent("SPK012"), Size(255)>
        Public Property DefaultValue As String

        ''' <summary>Автозаполнение (IDENTITY)</summary>
        <Persistent("SPK013")>
        Public Property AutoFill As EYesNo

        ''' <summary>Только для чтения</summary>
        <Persistent("SPK014")>
        Public Property IsReadOnly As Boolean

        ''' <summary>Специальный флаг (99999 = не генерировать имя)</summary>
        <Persistent("SPK015")>
        Public Property SpecialFlag As Integer

        ''' <summary>Ширина колонки в UI</summary>
        <Persistent("SPK016")>
        Public Property Width As Integer

        ''' <summary>Группировка</summary>
        <Persistent("SPK017")>
        Public Property GroupId As Integer

        ''' <summary>Индекс внутренний</summary>
        <Persistent("SPK019")>
        Public Property InternalIndex As Integer

    End Class

End Namespace
```

### 3.3 Перечисления (SystemEnums.vb)

```vb
Namespace Enums

    ''' <summary>Типы данных колонок</summary>
    Public Enum EDataTypes
        Numeric = -3
        DateTime = -2
        [String] = -1
        Time = -4
        Images = -8
        Files = -9
        Bio = -10
        Guid = -11
        Color = -12
        VarChar = -14
        MultiGroups = -15
        BioNew = -16
        Password = -17
        XmlData = -18
        Status = -19
    End Enum

    ''' <summary>Да/Нет</summary>
    Public Enum EYesNo
        No = 0
        Yes = 1
    End Enum

    ''' <summary>Тип справочника</summary>
    Public Enum ESpvType
        Simple = 0
        Document = 1
        System = 2
    End Enum

    ''' <summary>Тип GUI отображения</summary>
    Public Enum EGuiType
        Grid = 0
        Combobox = 1
        Tree = 2
        List = 3
    End Enum

    ''' <summary>
    ''' Системные справочники (InternalId)
    ''' Аналог Main.E_SPV из MainLib
    ''' </summary>
    Public Enum ESystemSpravochnik
        YesNo = 1
        AuthType = 2
        DaysOfWeek = 3
        Months = 4
        Users = 5
        UserGroups = 6
        Menu = 7
        Workplaces = 8
        Products = 9
        ProductGroups = 10
        Protocol = 11
        Backup = 12
        Periodicity = 13
        Representatives = 14
        Images = 15
        Displays = 16
        ' ... добавить остальные
    End Enum

    ''' <summary>
    ''' Типы аутентификации
    ''' </summary>
    Public Enum EAuthType
        Biometric = 1
        Password = 2
        List = 3
        Chip = 4
    End Enum

End Namespace
```

---

## Фаза 4: Динамические XPO типы

### 4.1 Маппинг типов (TypeMapping.vb)

```vb
Imports DevExpress.Xpo.Metadata

Namespace Dynamic

    ''' <summary>
    ''' Маппинг EDataTypes → CLR Type для XPO
    ''' </summary>
    Public Module TypeMapping

        ''' <summary>
        ''' Получить CLR тип для EDataTypes
        ''' </summary>
        Public Function ToClrType(dataType As EDataTypes) As Type
            Select Case dataType
                Case EDataTypes.Numeric
                    Return GetType(Decimal)

                Case EDataTypes.DateTime
                    Return GetType(DateTime?)

                Case EDataTypes.String, EDataTypes.VarChar, EDataTypes.XmlData
                    Return GetType(String)

                Case EDataTypes.Time
                    Return GetType(TimeSpan?)

                Case EDataTypes.Images, EDataTypes.Files, EDataTypes.Bio, EDataTypes.BioNew
                    Return GetType(Integer?)  ' ID ссылки

                Case EDataTypes.Guid
                    Return GetType(Guid)

                Case EDataTypes.Color
                    Return GetType(Integer)

                Case EDataTypes.MultiGroups
                    Return GetType(Integer)

                Case EDataTypes.Password
                    Return GetType(Byte())

                Case EDataTypes.Status
                    Return GetType(Integer)

                Case Else
                    ' Ссылка на другой справочник
                    If CInt(dataType) > 0 Then
                        Return GetType(Integer?)  ' FK
                    End If
                    Return GetType(Object)
            End Select
        End Function

        ''' <summary>
        ''' Получить XPO тип свойства
        ''' </summary>
        Public Function ToXpoMemberType(dataType As EDataTypes, maxLength As Integer) As XPMemberInfo
            ' Используется при создании динамических свойств
            Return Nothing ' Реализация в DynamicTypeBuilder
        End Function

    End Module

End Namespace
```

### 4.2 Построитель динамических типов (DynamicTypeBuilder.vb)

```vb
Imports DevExpress.Xpo
Imports DevExpress.Xpo.Metadata

Namespace Dynamic

    ''' <summary>
    ''' Построитель динамических XPO классов на основе метаданных SPV/SPK
    ''' </summary>
    Public Class DynamicTypeBuilder

        Private ReadOnly _dictionary As XPDictionary
        Private ReadOnly _session As Session

        Public Sub New(session As Session)
            _session = session
            _dictionary = session.Dictionary
        End Sub

        ''' <summary>
        ''' Создать динамический XPO класс для справочника
        ''' </summary>
        Public Function BuildType(spravochnik As Spravochnik) As XPClassInfo
            ' Проверяем, не создан ли уже
            Dim existingClass = _dictionary.QueryClassInfo(spravochnik.TableName)
            If existingClass IsNot Nothing Then
                Return existingClass
            End If

            ' Создаём новый класс, наследующий от XPBaseObject
            Dim baseClass = _dictionary.QueryClassInfo(GetType(XPBaseObject))
            Dim dynamicClass = _dictionary.CreateClass(baseClass, spravochnik.TableName)

            ' Устанавливаем имя таблицы
            dynamicClass.TableName = spravochnik.TableName

            ' Добавляем колонки из SPK
            Dim sortedColumns = spravochnik.Columns.OrderBy(Function(c) c.DisplayOrder).ToList()
            Dim hasKey As Boolean = False

            For Each column In sortedColumns
                Dim memberName = column.ColumnName.Trim()
                Dim clrType = TypeMapping.ToClrType(column.DataType)

                ' Создаём свойство
                Dim member = dynamicClass.CreateMember(memberName, clrType)

                ' Устанавливаем атрибуты
                member.AddAttribute(New PersistentAttribute(memberName))

                ' Первая колонка с AutoFill = Primary Key
                If column.AutoFill = EYesNo.Yes AndAlso Not hasKey Then
                    member.AddAttribute(New KeyAttribute(True))
                    hasKey = True
                End If

                ' Размер для строк
                If clrType Is GetType(String) AndAlso column.MaxLength > 0 Then
                    member.AddAttribute(New SizeAttribute(column.MaxLength))
                End If
            Next

            Return dynamicClass
        End Function

        ''' <summary>
        ''' Создать все динамические типы для всех справочников
        ''' </summary>
        Public Sub BuildAllTypes()
            Dim spravochniks = New XPQuery(Of Spravochnik)(_session).ToList()

            For Each sprav In spravochniks
                BuildType(sprav)
            Next
        End Sub

        ''' <summary>
        ''' Обновить схему БД для динамического типа
        ''' </summary>
        Public Sub UpdateSchema(spravochnik As Spravochnik)
            Dim classInfo = BuildType(spravochnik)
            _session.UpdateSchema(classInfo)
        End Sub

        ''' <summary>
        ''' Обновить схему для всех динамических типов
        ''' </summary>
        Public Sub UpdateAllSchemas()
            BuildAllTypes()

            Dim allClasses = _dictionary.Classes _
                .Cast(Of XPClassInfo)() _
                .Where(Function(c) c.IsPersistent) _
                .ToArray()

            _session.UpdateSchema(allClasses)
        End Sub

    End Class

End Namespace
```

### 4.3 Реестр динамических типов (DynamicTypeRegistry.vb)

```vb
Imports DevExpress.Xpo
Imports DevExpress.Xpo.Metadata

Namespace Dynamic

    ''' <summary>
    ''' Реестр динамических типов - кэширует созданные классы
    ''' </summary>
    Public Class DynamicTypeRegistry

        Private Shared _instance As DynamicTypeRegistry
        Private ReadOnly _types As New Dictionary(Of Integer, XPClassInfo)
        Private ReadOnly _typesByName As New Dictionary(Of String, XPClassInfo)
        Private _builder As DynamicTypeBuilder

        Private Sub New()
        End Sub

        ''' <summary>
        ''' Singleton экземпляр
        ''' </summary>
        Public Shared ReadOnly Property Instance As DynamicTypeRegistry
            Get
                If _instance Is Nothing Then
                    _instance = New DynamicTypeRegistry()
                End If
                Return _instance
            End Get
        End Property

        ''' <summary>
        ''' Инициализировать реестр
        ''' </summary>
        Public Sub Initialize(session As Session)
            _builder = New DynamicTypeBuilder(session)

            ' Загружаем все справочники и создаём типы
            Dim spravochniks = New XPQuery(Of Spravochnik)(session).ToList()

            For Each sprav In spravochniks
                Dim classInfo = _builder.BuildType(sprav)
                _types(sprav.InternalId) = classInfo
                _typesByName(sprav.TableName) = classInfo
            Next
        End Sub

        ''' <summary>
        ''' Получить тип по InternalId справочника
        ''' </summary>
        Public Function GetType(internalId As ESystemSpravochnik) As XPClassInfo
            Return GetType(CInt(internalId))
        End Function

        ''' <summary>
        ''' Получить тип по InternalId
        ''' </summary>
        Public Function GetType(internalId As Integer) As XPClassInfo
            If _types.ContainsKey(internalId) Then
                Return _types(internalId)
            End If
            Return Nothing
        End Function

        ''' <summary>
        ''' Получить тип по имени таблицы
        ''' </summary>
        Public Function GetTypeByName(tableName As String) As XPClassInfo
            If _typesByName.ContainsKey(tableName) Then
                Return _typesByName(tableName)
            End If
            Return Nothing
        End Function

        ''' <summary>
        ''' Создать коллекцию для динамического типа
        ''' </summary>
        Public Function CreateCollection(session As Session, internalId As Integer) As XPCollection
            Dim classInfo = GetType(internalId)
            If classInfo Is Nothing Then Return Nothing
            Return New XPCollection(session, classInfo)
        End Function

    End Class

End Namespace
```

---

## Фаза 5: Начальное заполнение (Seeding)

### 5.1 Базовый класс сидера (BaseSeeder.vb)

```vb
Imports DevExpress.Xpo

Namespace Seeding

    ''' <summary>
    ''' Базовый класс для сидеров
    ''' </summary>
    Public MustInherit Class BaseSeeder

        Protected ReadOnly Session As Session
        Protected ReadOnly Localization As LocalizationService

        Public Sub New(session As Session, localization As LocalizationService)
            Me.Session = session
            Me.Localization = localization
        End Sub

        ''' <summary>
        ''' Выполнить заполнение
        ''' </summary>
        Public MustOverride Sub Seed()

        ''' <summary>
        ''' Добавить текст на всех языках
        ''' </summary>
        Protected Function AddText(russian As String,
                                    Optional romanian As String = Nothing,
                                    Optional english As String = Nothing) As Integer
            Return Localization.AddText(russian, romanian, english)
        End Function

        ''' <summary>
        ''' Создать справочник
        ''' </summary>
        Protected Function CreateSpravochnik(internalId As ESystemSpravochnik,
                                              tableName As String,
                                              nameRu As String,
                                              nameRom As String,
                                              nameEng As String,
                                              Optional isHierarchical As Boolean = False,
                                              Optional isReadOnly As Boolean = False,
                                              Optional guiType As EGuiType = EGuiType.Grid) As Spravochnik

            Dim nameId = AddText(nameRu, nameRom, nameEng)

            Dim sprav As New Spravochnik(Session) With {
                .InternalId = internalId,
                .TableName = tableName,
                .NameTextId = nameId,
                .IsHierarchical = isHierarchical,
                .AutoIncrement = True,
                .IsUnique = True,
                .SpvType = ESpvType.System,
                .GuiType = guiType,
                .IsCached = True,
                .IsReadOnly = isReadOnly
            }

            Return sprav
        End Function

        ''' <summary>
        ''' Добавить колонку в справочник
        ''' </summary>
        Protected Function AddColumn(sprav As Spravochnik,
                                      columnName As String,
                                      dataType As EDataTypes,
                                      nameRu As String,
                                      nameRom As String,
                                      nameEng As String,
                                      Optional maxLength As Integer = 0,
                                      Optional isAutoFill As Boolean = False,
                                      Optional displayOrder As Integer = 0) As SpravColumn

            Dim nameId = AddText(nameRu, nameRom, nameEng)

            Dim column As New SpravColumn(Session) With {
                .Spravochnik = sprav,
                .ColumnName = columnName,
                .DataType = dataType,
                .NameTextId = nameId,
                .MaxLength = maxLength,
                .AutoFill = If(isAutoFill, EYesNo.Yes, EYesNo.No),
                .DisplayOrder = displayOrder,
                .IsVisible = True
            }

            Return column
        End Function

        ''' <summary>
        ''' Добавить значение по умолчанию
        ''' </summary>
        Protected Function AddDefault(sprav As Spravochnik,
                                       code As Integer,
                                       value As String) As SpravDefault

            Dim def As New SpravDefault(Session) With {
                .Spravochnik = sprav,
                .Code = code,
                .Value = value
            }

            Return def
        End Function

    End Class

End Namespace
```

### 5.2 YesNo сидер (YesNoSeeder.vb)

```vb
Namespace Seeding.SystemSpravochniks

    ''' <summary>
    ''' Сидер справочника Да/Нет
    ''' </summary>
    Public Class YesNoSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            ' Создаём справочник
            Dim sprav = CreateSpravochnik(
                ESystemSpravochnik.YesNo,
                "YEN",
                "Да - Нет",
                "Da - Nu",
                "Yes - No",
                isReadOnly:=True,
                guiType:=EGuiType.Combobox
            )
            sprav.Save()

            ' Колонки
            AddColumn(sprav, "YEN001", EDataTypes.Numeric, "Код", "Cod", "Code",
                      maxLength:=13, isAutoFill:=True, displayOrder:=1)
            AddColumn(sprav, "YEN002", EDataTypes.String, "Название", "Denumire", "Name",
                      maxLength:=50, displayOrder:=2)
            AddColumn(sprav, "YEN003", EDataTypes.Numeric, "Примечание", "Notă", "Note",
                      displayOrder:=3)

            ' Значения по умолчанию
            AddDefault(sprav, EYesNo.No, "Нет")
            AddDefault(sprav, EYesNo.Yes, "Да")

            Session.CommitChanges()
        End Sub

    End Class

End Namespace
```

### 5.3 Users сидер (UsersSeeder.vb)

```vb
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
            ' Создаём справочник
            Dim sprav = CreateSpravochnik(
                ESystemSpravochnik.Users,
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
                      displayOrder:=5)  ' Ссылка на YesNo

            Session.CommitChanges()
        End Sub

    End Class

End Namespace
```

### 5.4 Дни недели (DaysOfWeekSeeder.vb)

```vb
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
                ESystemSpravochnik.DaysOfWeek,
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

            Session.CommitChanges()
        End Sub

    End Class

End Namespace
```

### 5.5 Месяцы (MonthsSeeder.vb)

```vb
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
                ESystemSpravochnik.Months,
                "MON",
                "Месяцы",
                "Luni",
                "Months",
                isReadOnly:=True,
                guiType:=EGuiType.Combobox
            )
            sprav.Save()

            AddColumn(sprav, "MON001", EDataTypes.Numeric, "Код", "Cod", "Code",
                      maxLength:=13, isAutoFill:=True, displayOrder:=1)
            AddColumn(sprav, "MON002", EDataTypes.String, "Название", "Denumire", "Name",
                      maxLength:=20, displayOrder:=2)

            ' Значения
            Dim months = {
                (1, "Январь", "Ianuarie", "January"),
                (2, "Февраль", "Februarie", "February"),
                (3, "Март", "Martie", "March"),
                (4, "Апрель", "Aprilie", "April"),
                (5, "Май", "Mai", "May"),
                (6, "Июнь", "Iunie", "June"),
                (7, "Июль", "Iulie", "July"),
                (8, "Август", "August", "August"),
                (9, "Сентябрь", "Septembrie", "September"),
                (10, "Октябрь", "Octombrie", "October"),
                (11, "Ноябрь", "Noiembrie", "November"),
                (12, "Декабрь", "Decembrie", "December")
            }

            For Each m In months
                AddDefault(sprav, m.Item1, m.Item2)
            Next

            Session.CommitChanges()
        End Sub

    End Class

End Namespace
```

### 5.6 Администратор (AdminSeeder.vb)

```vb
Imports System.Security.Cryptography
Imports System.Text
Imports DevExpress.Xpo

Namespace Seeding.DefaultData

    ''' <summary>
    ''' Создание пользователя Администратор
    ''' Аналог InsertAdminsRight() из MainLib
    ''' </summary>
    Public Class AdminSeeder
        Inherits BaseSeeder

        Private ReadOnly _typeRegistry As DynamicTypeRegistry

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
            _typeRegistry = DynamicTypeRegistry.Instance
        End Sub

        Public Overrides Sub Seed()
            CreateAdminUser()
            CreateAdminGroup()
            AssignAdminToGroup()
            AssignMenuPermissions()

            Session.CommitChanges()
        End Sub

        Private Sub CreateAdminUser()
            Dim usersClass = _typeRegistry.GetType(ESystemSpravochnik.Users)
            Dim users = New XPCollection(Session, usersClass)

            ' Создаём объект пользователя
            Dim admin = usersClass.CreateNewObject(Session)

            ' Устанавливаем значения через рефлексию XPO
            usersClass.GetMember("USR002").SetValue(admin, "Администратор")
            usersClass.GetMember("USR004").SetValue(admin, GetEmptyPasswordHash())
            usersClass.GetMember("USR005").SetValue(admin, EYesNo.Yes)  ' Активен

            CType(admin, IXPSimpleObject).Save()
        End Sub

        Private Sub CreateAdminGroup()
            Dim groupsClass = _typeRegistry.GetType(ESystemSpravochnik.UserGroups)

            Dim adminGroup = groupsClass.CreateNewObject(Session)
            groupsClass.GetMember("UGS002").SetValue(adminGroup, "Администраторы")

            CType(adminGroup, IXPSimpleObject).Save()
        End Sub

        Private Sub AssignAdminToGroup()
            ' Связь пользователь-группа через SVY
            ' TODO: реализовать через TablePart
        End Sub

        Private Sub AssignMenuPermissions()
            ' Назначаем все пункты меню группе администраторов
            ' TODO: реализовать через SVY
        End Sub

        ''' <summary>
        ''' MD5 хеш пустого пароля
        ''' </summary>
        Private Function GetEmptyPasswordHash() As Byte()
            Using md5 = MD5.Create()
                Return md5.ComputeHash(Encoding.UTF8.GetBytes(""))
            End Using
        End Function

    End Class

End Namespace
```

### 5.7 Главный сидер (DatabaseSeeder.vb)

```vb
Imports DevExpress.Xpo

Namespace Seeding

    ''' <summary>
    ''' Главный класс инициализации базы данных
    ''' Аналог BaseGenerate() из MainLib
    ''' </summary>
    Public Class DatabaseSeeder

        Private ReadOnly _session As Session
        Private ReadOnly _localization As LocalizationService

        Public Sub New(session As Session)
            _session = session
            _localization = New LocalizationService(session)
        End Sub

        ''' <summary>
        ''' Полная инициализация базы данных
        ''' </summary>
        Public Sub SeedAll()
            ' 1. Создаём схему метаданных (статические XPO классы)
            UpdateMetadataSchema()

            ' 2. Заполняем системные справочники
            SeedSystemSpravochniks()

            ' 3. Создаём динамические типы и их схемы
            BuildDynamicTypes()

            ' 4. Заполняем значения по умолчанию
            SeedDefaultValues()

            ' 5. Создаём администратора
            SeedAdmin()
        End Sub

        Private Sub UpdateMetadataSchema()
            _session.UpdateSchema(
                GetType(Spravochnik),
                GetType(SpravColumn),
                GetType(SpravDefault),
                GetType(TextResource),
                GetType(TablePart),
                GetType(HierarchyData),
                GetType(TransactionData),
                GetType(ReplicationLog)
            )
            _session.CommitChanges()
        End Sub

        Private Sub SeedSystemSpravochniks()
            ' Порядок важен! Сначала базовые справочники

            ' 1. Да/Нет (используется другими)
            Call New YesNoSeeder(_session, _localization).Seed()

            ' 2. Типы аутентификации
            Call New AuthTypeSeeder(_session, _localization).Seed()

            ' 3. Дни недели
            Call New DaysOfWeekSeeder(_session, _localization).Seed()

            ' 4. Месяцы
            Call New MonthsSeeder(_session, _localization).Seed()

            ' 5. Меню
            Call New MenuSeeder(_session, _localization).Seed()

            ' 6. Пользователи
            Call New UsersSeeder(_session, _localization).Seed()

            ' 7. Группы пользователей
            Call New UserGroupsSeeder(_session, _localization).Seed()

            ' 8. Рабочие места
            Call New WorkplacesSeeder(_session, _localization).Seed()

            ' ... другие справочники
        End Sub

        Private Sub BuildDynamicTypes()
            ' Инициализируем реестр динамических типов
            DynamicTypeRegistry.Instance.Initialize(_session)

            ' Создаём схемы для динамических таблиц
            Dim builder As New DynamicTypeBuilder(_session)
            builder.UpdateAllSchemas()
        End Sub

        Private Sub SeedDefaultValues()
            Call New DefaultValuesSeeder(_session, _localization).Seed()
        End Sub

        Private Sub SeedAdmin()
            Call New AdminSeeder(_session, _localization).Seed()
        End Sub

    End Class

End Namespace
```

---

## Фаза 6: Инициализация приложения

### 6.1 Точка входа (Program.vb)

```vb
Imports DevExpress.Xpo
Imports DevExpress.Xpo.DB

Module Program

    Sub Main()
        ' Строка подключения
        Dim connectionString = "Data Source=.\SQLEXPRESS;Initial Catalog=NRT;Integrated Security=True"

        ' Инициализация XPO
        Dim dataStore = XpoDefault.GetConnectionProvider(
            connectionString,
            AutoCreateOption.DatabaseAndSchema
        )

        Using dataLayer = New SimpleDataLayer(dataStore)
            Using session = New Session(dataLayer)

                ' Проверяем, нужна ли инициализация
                If IsFirstRun(session) Then
                    Console.WriteLine("Первый запуск. Инициализация базы данных...")

                    Dim seeder As New DatabaseSeeder(session)
                    seeder.SeedAll()

                    Console.WriteLine("База данных инициализирована!")
                Else
                    Console.WriteLine("База данных уже инициализирована.")

                    ' Загружаем динамические типы
                    DynamicTypeRegistry.Instance.Initialize(session)
                End If

                ' Далее работа с приложением...

            End Using
        End Using
    End Sub

    Private Function IsFirstRun(session As Session) As Boolean
        Try
            Dim count = session.Query(Of Spravochnik)().Count()
            Return count = 0
        Catch
            Return True
        End Try
    End Function

End Module
```

---

## Этапы реализации

### Этап 1: Создание Solution (День 1)
- [ ] Создать NRT.sln
- [ ] Создать проекты: NRT.Core, NRT.Dynamic, NRT.Data, NRT.Seeding
- [ ] Добавить DevExpress.Xpo v24.x
- [ ] Настроить SDK-style проекты

### Этап 2: Базовые модели (День 1-2)
- [ ] Enums (EDataTypes, ELanguage, EYesNo, ESystemSpravochnik)
- [ ] TextResource (многоязычный)
- [ ] Spravochnik, SpravColumn, SpravDefault
- [ ] LocalizationService

### Этап 3: Динамические типы (День 2-3)
- [ ] TypeMapping
- [ ] DynamicTypeBuilder
- [ ] DynamicTypeRegistry

### Этап 4: Сидеры (День 3-4)
- [ ] BaseSeeder
- [ ] YesNoSeeder, DaysOfWeekSeeder, MonthsSeeder
- [ ] UsersSeeder, UserGroupsSeeder
- [ ] MenuSeeder
- [ ] AdminSeeder
- [ ] DatabaseSeeder

### Этап 5: Тесты (День 4-5)
- [ ] Unit тесты сидеров
- [ ] Интеграционные тесты с тестовой БД
- [ ] Тесты динамических типов

---

## Маппинг типов (полный)

| EDataTypes | CLR Type | SQL Type | XPO Attribute |
|------------|----------|----------|---------------|
| Numeric (-3) | Decimal | numeric(13,0) IDENTITY | Key(True) |
| DateTime (-2) | DateTime? | datetime | - |
| String (-1) | String | nchar(MaxLen) | Size(MaxLen) |
| Time (-4) | TimeSpan? | nchar(10) | Size(10) |
| Images (-8) | Integer? | numeric(13,0) | - |
| Files (-9) | Integer? | numeric(13,0) | - |
| Bio (-10) | Integer? | numeric(13,0) | - |
| Guid (-11) | Guid | uniqueidentifier | - |
| Color (-12) | Integer | numeric(10,0) | - |
| VarChar (-14) | String | nvarchar(MaxLen) | Size(MaxLen) |
| MultiGroups (-15) | Integer | numeric(13,0) | - |
| BioNew (-16) | Integer? | numeric(13,0) | - |
| Password (-17) | Byte() | binary(16) | Size(16) |
| XmlData (-18) | String | nvarchar(3000) | Size(3000) |
| Status (-19) | Integer | numeric(5,0) | - |
| > 0 (FK) | Integer? | numeric(13,0) | - |

---

*План обновлён: 28.01.2026*
