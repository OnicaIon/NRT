Imports DevExpress.Xpo
Imports DevExpress.Xpo.Metadata
Imports NRT.Core.Enums
Imports NRT.Core.Models.Metadata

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

            ' Устанавливаем имя таблицы через атрибут
            dynamicClass.AddAttribute(New PersistentAttribute(spravochnik.TableName))

            ' Добавляем GUID ключ (Oid) - стандартный подход XPO
            Dim oidMember = dynamicClass.CreateMember("Oid", GetType(Guid))
            oidMember.AddAttribute(New KeyAttribute(True))
            oidMember.AddAttribute(New PersistentAttribute("Oid"))

            ' Добавляем колонки из SPK
            Dim sortedColumns = spravochnik.Columns.OrderBy(Function(c) c.DisplayOrder).ToList()

            For Each column In sortedColumns
                Dim memberName = column.ColumnName.Trim()
                Dim clrType = TypeMapping.ToClrType(column.DataType, isKey:=False)

                ' Создаём свойство
                Dim member = dynamicClass.CreateMember(memberName, clrType)

                ' Устанавливаем атрибуты
                member.AddAttribute(New PersistentAttribute(memberName))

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
