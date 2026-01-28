Imports System.Linq
Imports DevExpress.Xpo
Imports NRT.Core.Dynamic
Imports NRT.Core.Enums
Imports NRT.Core.Models.Metadata

Namespace Services

    ''' <summary>
    ''' Сервис работы со справочниками
    ''' Аналог K_Spravocnik из MainLib
    ''' </summary>
    Public Class SpravochnikService

        Private ReadOnly _session As Session
        Private ReadOnly _localization As LocalizationService

#Region "Конструктор"

        Public Sub New(session As Session)
            _session = session
            _localization = New LocalizationService(session)
        End Sub

        Public Sub New(session As Session, localization As LocalizationService)
            _session = session
            _localization = localization
        End Sub

#End Region

#Region "SPV - Справочники"

        ''' <summary>
        ''' Получить справочник по ID
        ''' </summary>
        Public Function SPV_Read(id As Integer) As Spravochnik
            Return _session.GetObjectByKey(Of Spravochnik)(id)
        End Function

        ''' <summary>
        ''' Получить справочник по InternalId (E_SPV enum)
        ''' </summary>
        Public Function SPV_ReadByInternalId(internalId As ESystemSpravochnik) As Spravochnik
            Return SPV_ReadByInternalId(CInt(internalId))
        End Function

        ''' <summary>
        ''' Получить справочник по InternalId
        ''' </summary>
        Public Function SPV_ReadByInternalId(internalId As Integer) As Spravochnik
            Return _session.Query(Of Spravochnik)() _
                .FirstOrDefault(Function(s) s.InternalId = internalId)
        End Function

        ''' <summary>
        ''' Получить справочник по имени таблицы
        ''' </summary>
        Public Function SPV_ReadByTableName(tableName As String) As Spravochnik
            Return _session.Query(Of Spravochnik)() _
                .FirstOrDefault(Function(s) s.TableName = tableName)
        End Function

        ''' <summary>
        ''' Получить все справочники
        ''' </summary>
        Public Function SPV_GetAll() As List(Of Spravochnik)
            Return _session.Query(Of Spravochnik)() _
                .OrderBy(Function(s) s.InternalId) _
                .ToList()
        End Function

        ''' <summary>
        ''' Создать новый справочник
        ''' </summary>
        Public Function SPV_Create(tableName As String,
                                    nameRu As String,
                                    nameRom As String,
                                    nameEng As String,
                                    Optional internalId As Integer = 0,
                                    Optional isHierarchical As Boolean = False,
                                    Optional guiType As EGuiType = EGuiType.Grid) As Spravochnik

            Dim nameTextId = _localization.AddText(nameRu, nameRom, nameEng)

            Dim sprav As New Spravochnik(_session) With {
                .InternalId = If(internalId = 0, GetNextInternalId(), internalId),
                .TableName = tableName,
                .NameTextId = nameTextId,
                .IsHierarchical = isHierarchical,
                .AutoIncrement = True,
                .IsUnique = True,
                .SpvType = ESpvType.Simple,
                .GuiType = guiType,
                .IsCached = True,
                .IsReadOnly = False
            }
            sprav.Save()

            Return sprav
        End Function

        ''' <summary>
        ''' Обновить справочник
        ''' </summary>
        Public Function SPV_Update(sprav As Spravochnik) As Boolean
            Try
                sprav.Save()
                Return True
            Catch
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Удалить справочник
        ''' </summary>
        Public Function SPV_Delete(id As Integer) As Boolean
            Dim sprav = SPV_Read(id)
            If sprav Is Nothing Then Return False

            If Not SPV_IsDeletable(id) Then Return False

            Try
                ' Удаляем связанные данные
                SPV_DeleteAllDefaults(id)
                SPV_DeleteAllColumns(id)

                ' Удаляем справочник
                _session.Delete(sprav)
                Return True
            Catch
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Проверить, можно ли удалить справочник
        ''' </summary>
        Public Function SPV_IsDeletable(id As Integer) As Boolean
            Dim sprav = SPV_Read(id)
            If sprav Is Nothing Then Return False

            ' Системные справочники нельзя удалять
            If sprav.SpvType = ESpvType.System Then Return False

            ' TODO: проверить, есть ли данные в таблице
            Return True
        End Function

        ''' <summary>
        ''' Удалить все колонки справочника
        ''' </summary>
        Public Function SPV_DeleteAllColumns(spvId As Integer) As Boolean
            Try
                Dim columns = _session.Query(Of SpravColumn)() _
                    .Where(Function(c) c.Spravochnik.Id = spvId) _
                    .ToList()

                For Each col In columns
                    _session.Delete(col)
                Next
                Return True
            Catch
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Удалить все значения по умолчанию справочника
        ''' </summary>
        Public Function SPV_DeleteAllDefaults(spvId As Integer) As Boolean
            Try
                Dim defaults = _session.Query(Of SpravDefault)() _
                    .Where(Function(d) d.Spravochnik.Id = spvId) _
                    .ToList()

                For Each def In defaults
                    _session.Delete(def)
                Next
                Return True
            Catch
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Получить следующий InternalId
        ''' </summary>
        Private Function GetNextInternalId() As Integer
            Dim maxId = _session.Query(Of Spravochnik)() _
                .Select(Function(s) s.InternalId) _
                .DefaultIfEmpty(0) _
                .Max()
            Return maxId + 1
        End Function

#End Region

#Region "Col - Колонки"

        ''' <summary>
        ''' Получить колонку по ID
        ''' </summary>
        Public Function Col_Read(id As Integer) As SpravColumn
            Return _session.GetObjectByKey(Of SpravColumn)(id)
        End Function

        ''' <summary>
        ''' Получить все колонки справочника
        ''' </summary>
        Public Function Col_GetList(spvId As Integer) As List(Of SpravColumn)
            Return _session.Query(Of SpravColumn)() _
                .Where(Function(c) c.Spravochnik.Id = spvId) _
                .OrderBy(Function(c) c.DisplayOrder) _
                .ToList()
        End Function

        ''' <summary>
        ''' Добавить колонку
        ''' </summary>
        Public Function Col_Add(sprav As Spravochnik,
                                 columnName As String,
                                 dataType As EDataTypes,
                                 nameRu As String,
                                 nameRom As String,
                                 nameEng As String,
                                 Optional maxLength As Integer = 0,
                                 Optional displayOrder As Integer = 0,
                                 Optional relatedSpravId As Integer = 0) As SpravColumn

            Dim nameTextId = _localization.AddText(nameRu, nameRom, nameEng)

            Dim column As New SpravColumn(_session) With {
                .Spravochnik = sprav,
                .ColumnName = columnName,
                .DataType = dataType,
                .NameTextId = nameTextId,
                .MaxLength = maxLength,
                .DisplayOrder = If(displayOrder = 0, GetNextDisplayOrder(sprav.Id), displayOrder),
                .IsVisible = True,
                .RelatedSpravochnikId = relatedSpravId
            }
            column.Save()

            Return column
        End Function

        ''' <summary>
        ''' Обновить колонку
        ''' </summary>
        Public Function Col_Update(column As SpravColumn) As Boolean
            Try
                column.Save()
                Return True
            Catch
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Удалить колонку
        ''' </summary>
        Public Function Col_Delete(id As Integer) As Boolean
            Dim column = Col_Read(id)
            If column Is Nothing Then Return False

            Try
                _session.Delete(column)
                Return True
            Catch
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Получить следующий DisplayOrder для колонки
        ''' </summary>
        Private Function GetNextDisplayOrder(spvId As Integer) As Integer
            Dim maxOrder = _session.Query(Of SpravColumn)() _
                .Where(Function(c) c.Spravochnik.Id = spvId) _
                .Select(Function(c) c.DisplayOrder) _
                .DefaultIfEmpty(0) _
                .Max()
            Return maxOrder + 1
        End Function

#End Region

#Region "Ppz - Значения по умолчанию"

        ''' <summary>
        ''' Получить значение по умолчанию по ID
        ''' </summary>
        Public Function Ppz_Read(id As Integer) As SpravDefault
            Return _session.GetObjectByKey(Of SpravDefault)(id)
        End Function

        ''' <summary>
        ''' Получить все значения по умолчанию справочника
        ''' </summary>
        Public Function Ppz_GetList(spvId As Integer) As List(Of SpravDefault)
            Return _session.Query(Of SpravDefault)() _
                .Where(Function(d) d.Spravochnik.Id = spvId) _
                .OrderBy(Function(d) d.Code) _
                .ToList()
        End Function

        ''' <summary>
        ''' Добавить значение по умолчанию
        ''' </summary>
        Public Function Ppz_Add(sprav As Spravochnik, code As Integer, value As String) As SpravDefault
            Dim def As New SpravDefault(_session) With {
                .Spravochnik = sprav,
                .Code = code,
                .Value = value
            }
            def.Save()

            Return def
        End Function

        ''' <summary>
        ''' Обновить значение по умолчанию
        ''' </summary>
        Public Function Ppz_Update(def As SpravDefault) As Boolean
            Try
                def.Save()
                Return True
            Catch
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Удалить значение по умолчанию
        ''' </summary>
        Public Function Ppz_Delete(id As Integer) As Boolean
            Dim def = Ppz_Read(id)
            If def Is Nothing Then Return False

            Try
                _session.Delete(def)
                Return True
            Catch
                Return False
            End Try
        End Function

#End Region

#Region "Data - Работа с данными динамических таблиц"

        ''' <summary>
        ''' Получить все записи из динамической таблицы
        ''' </summary>
        Public Function Data_GetAll(internalId As Integer) As XPCollection
            Dim registry = DynamicTypeRegistry.Instance
            Return registry.CreateCollection(_session, internalId)
        End Function

        ''' <summary>
        ''' Получить все записи из динамической таблицы
        ''' </summary>
        Public Function Data_GetAll(internalId As ESystemSpravochnik) As XPCollection
            Return Data_GetAll(CInt(internalId))
        End Function

        ''' <summary>
        ''' Создать новую запись в динамической таблице
        ''' </summary>
        Public Function Data_Create(internalId As Integer) As XPDataObject
            Dim registry = DynamicTypeRegistry.Instance
            Return registry.CreateObject(_session, internalId)
        End Function

        ''' <summary>
        ''' Создать новую запись в динамической таблице
        ''' </summary>
        Public Function Data_Create(internalId As ESystemSpravochnik) As XPDataObject
            Return Data_Create(CInt(internalId))
        End Function

        ''' <summary>
        ''' Сохранить запись
        ''' </summary>
        Public Function Data_Save(record As XPDataObject) As Boolean
            Try
                record.Save()
                Return True
            Catch
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Удалить запись
        ''' </summary>
        Public Function Data_Delete(record As XPDataObject) As Boolean
            Try
                _session.Delete(record)
                Return True
            Catch
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Установить значение поля
        ''' </summary>
        Public Sub Data_SetValue(record As XPDataObject, columnName As String, value As Object)
            Dim classInfo = record.ClassInfo
            Dim member = classInfo.GetMember(columnName)
            If member IsNot Nothing Then
                member.SetValue(record, value)
            End If
        End Sub

        ''' <summary>
        ''' Получить значение поля
        ''' </summary>
        Public Function Data_GetValue(record As XPDataObject, columnName As String) As Object
            Dim classInfo = record.ClassInfo
            Dim member = classInfo.GetMember(columnName)
            If member IsNot Nothing Then
                Return member.GetValue(record)
            End If
            Return Nothing
        End Function

#End Region

#Region "Schema - Работа со схемой"

        ''' <summary>
        ''' Создать таблицу в БД для справочника
        ''' </summary>
        Public Function Schema_CreateTable(sprav As Spravochnik) As Boolean
            Try
                Dim builder As New DynamicTypeBuilder(_session)
                Dim classInfo = builder.BuildType(sprav)
                _session.UpdateSchema(classInfo)

                ' Регистрируем тип
                DynamicTypeRegistry.Instance.RegisterType(sprav, classInfo)

                Return True
            Catch
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Обновить схему для всех справочников
        ''' </summary>
        Public Function Schema_UpdateAll() As Boolean
            Try
                DynamicTypeRegistry.Instance.Reset()
                DynamicTypeRegistry.Instance.Initialize(_session)

                Dim allClasses = _session.Dictionary.Classes _
                    .Cast(Of DevExpress.Xpo.Metadata.XPClassInfo)() _
                    .Where(Function(c) c.IsPersistent AndAlso c.TableName IsNot Nothing) _
                    .ToArray()

                _session.UpdateSchema(allClasses)
                Return True
            Catch
                Return False
            End Try
        End Function

#End Region

#Region "Локализация"

        ''' <summary>
        ''' Получить название справочника на текущем языке
        ''' </summary>
        Public Function GetSpravochnikName(sprav As Spravochnik) As String
            Return _localization.TR(sprav.NameTextId)
        End Function

        ''' <summary>
        ''' Получить название колонки на текущем языке
        ''' </summary>
        Public Function GetColumnName(column As SpravColumn) As String
            Return _localization.TR(column.NameTextId)
        End Function

#End Region

#Region "POD - Связи между справочниками (метаданные)"

        ''' <summary>
        ''' Получить связь по ID
        ''' </summary>
        Public Function POD_Read(id As Integer) As SpravRelation
            Return _session.GetObjectByKey(Of SpravRelation)(id)
        End Function

        ''' <summary>
        ''' Получить все связи справочника
        ''' </summary>
        Public Function POD_GetList(spvId As Integer) As List(Of SpravRelation)
            Return _session.Query(Of SpravRelation)() _
                .Where(Function(r) r.MainSpravochnik.Id = spvId) _
                .ToList()
        End Function

        ''' <summary>
        ''' Получить связь по InternalId
        ''' </summary>
        Public Function POD_GetByInternalId(internalId As Integer) As SpravRelation
            Return _session.Query(Of SpravRelation)() _
                .FirstOrDefault(Function(r) r.InternalId = internalId)
        End Function

        ''' <summary>
        ''' Создать связь между справочниками
        ''' </summary>
        Public Function POD_Create(mainSprav As Spravochnik,
                                    secondarySpravId As Integer,
                                    relationType As ERelationType,
                                    Optional internalId As Integer = 0,
                                    Optional relationTableName As String = Nothing) As SpravRelation

            Dim relation As New SpravRelation(_session) With {
                .MainSpravochnik = mainSprav,
                .SecondarySpravochnikId = secondarySpravId,
                .RelationType = relationType,
                .InternalId = internalId,
                .RelationTableName = relationTableName
            }
            relation.Save()

            Return relation
        End Function

        ''' <summary>
        ''' Обновить связь
        ''' </summary>
        Public Function POD_Update(relation As SpravRelation) As Boolean
            Try
                relation.Save()
                Return True
            Catch
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Удалить связь
        ''' </summary>
        Public Function POD_Delete(id As Integer) As Boolean
            Dim relation = POD_Read(id)
            If relation Is Nothing Then Return False

            Try
                ' Удаляем все данные связей
                Tab_DeleteByRelation(id)

                _session.Delete(relation)
                Return True
            Catch
                Return False
            End Try
        End Function

#End Region

#Region "Tab - Данные табличных частей (SVY)"

        ''' <summary>
        ''' Получить запись табличной части по ID
        ''' </summary>
        Public Function Tab_Read(id As Integer) As TablePart
            Return _session.GetObjectByKey(Of TablePart)(id)
        End Function

        ''' <summary>
        ''' Получить все записи табличной части по связи и мастер-записи
        ''' </summary>
        Public Function Tab_GetList(relationId As Integer, masterRecordId As Integer) As List(Of TablePart)
            Return _session.Query(Of TablePart)() _
                .Where(Function(t) t.RelationId = relationId AndAlso t.MasterRecordId = masterRecordId) _
                .OrderBy(Function(t) t.SortOrder) _
                .ToList()
        End Function

        ''' <summary>
        ''' Добавить запись в табличную часть
        ''' </summary>
        Public Function Tab_Add(relationId As Integer,
                                 masterRecordId As Integer,
                                 secondaryRecordId As Integer,
                                 Optional isDefault As Integer = 0) As TablePart

            Dim sortOrder = GetNextTabSortOrder(relationId, masterRecordId)

            Dim tab As New TablePart(_session) With {
                .RelationId = relationId,
                .MasterRecordId = masterRecordId,
                .SecondaryRecordId = secondaryRecordId,
                .SortOrder = sortOrder,
                .IsDefault = isDefault
            }
            tab.Save()

            Return tab
        End Function

        ''' <summary>
        ''' Обновить запись табличной части
        ''' </summary>
        Public Function Tab_Update(tab As TablePart) As Boolean
            Try
                tab.Save()
                Return True
            Catch
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Удалить запись табличной части
        ''' </summary>
        Public Function Tab_Delete(id As Integer) As Boolean
            Dim tab = Tab_Read(id)
            If tab Is Nothing Then Return False

            Try
                _session.Delete(tab)
                Return True
            Catch
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Удалить все записи табличной части по связи
        ''' </summary>
        Public Function Tab_DeleteByRelation(relationId As Integer) As Boolean
            Try
                Dim tabItems = _session.Query(Of TablePart)() _
                    .Where(Function(t) t.RelationId = relationId) _
                    .ToList()

                For Each item In tabItems
                    _session.Delete(item)
                Next
                Return True
            Catch
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Удалить все записи табличной части для мастер-записи
        ''' </summary>
        Public Function Tab_DeleteByMaster(relationId As Integer, masterRecordId As Integer) As Boolean
            Try
                Dim tabItems = Tab_GetList(relationId, masterRecordId)
                For Each item In tabItems
                    _session.Delete(item)
                Next
                Return True
            Catch
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Переместить запись вверх
        ''' </summary>
        Public Function Tab_MoveUp(id As Integer) As Boolean
            Dim tab = Tab_Read(id)
            If tab Is Nothing Then Return False

            Dim prevTab = _session.Query(Of TablePart)() _
                .Where(Function(t) t.RelationId = tab.RelationId _
                              AndAlso t.MasterRecordId = tab.MasterRecordId _
                              AndAlso t.SortOrder < tab.SortOrder) _
                .OrderByDescending(Function(t) t.SortOrder) _
                .FirstOrDefault()

            If prevTab IsNot Nothing Then
                Dim tempOrder = tab.SortOrder
                tab.SortOrder = prevTab.SortOrder
                prevTab.SortOrder = tempOrder
                tab.Save()
                prevTab.Save()
                Return True
            End If

            Return False
        End Function

        ''' <summary>
        ''' Переместить запись вниз
        ''' </summary>
        Public Function Tab_MoveDown(id As Integer) As Boolean
            Dim tab = Tab_Read(id)
            If tab Is Nothing Then Return False

            Dim nextTab = _session.Query(Of TablePart)() _
                .Where(Function(t) t.RelationId = tab.RelationId _
                              AndAlso t.MasterRecordId = tab.MasterRecordId _
                              AndAlso t.SortOrder > tab.SortOrder) _
                .OrderBy(Function(t) t.SortOrder) _
                .FirstOrDefault()

            If nextTab IsNot Nothing Then
                Dim tempOrder = tab.SortOrder
                tab.SortOrder = nextTab.SortOrder
                nextTab.SortOrder = tempOrder
                tab.Save()
                nextTab.Save()
                Return True
            End If

            Return False
        End Function

        ''' <summary>
        ''' Получить следующий SortOrder
        ''' </summary>
        Private Function GetNextTabSortOrder(relationId As Integer, masterRecordId As Integer) As Integer
            Dim maxOrder = _session.Query(Of TablePart)() _
                .Where(Function(t) t.RelationId = relationId AndAlso t.MasterRecordId = masterRecordId) _
                .Select(Function(t) t.SortOrder) _
                .DefaultIfEmpty(0) _
                .Max()
            Return maxOrder + 1
        End Function

#End Region

    End Class

End Namespace
