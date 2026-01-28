Imports DevExpress.Xpo
Imports NRT.Core.Dynamic
Imports NRT.Core.Enums
Imports NRT.Core.Models.Metadata
Imports NRT.Core.Services

Namespace Seeding.DefaultData

    ''' <summary>
    ''' Заполнение значений по умолчанию из SPP в динамические таблицы
    ''' Аналог InsertPPZnacenia() из MainLib
    ''' </summary>
    Public Class DefaultValuesSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            Dim registry = DynamicTypeRegistry.Instance
            If Not registry.IsInitialized Then Return

            ' Получаем все справочники со значениями по умолчанию
            Dim spravochniks = New XPQuery(Of Spravochnik)(Session) _
                .Where(Function(s) s.DefaultValues.Count > 0) _
                .ToList()

            For Each sprav In spravochniks
                SeedDefaultsForSpravochnik(sprav, registry)
            Next
        End Sub

        Private Sub SeedDefaultsForSpravochnik(sprav As Spravochnik, registry As DynamicTypeRegistry)
            Dim classInfo = registry.GetTypeByInternalId(sprav.InternalId)
            If classInfo Is Nothing Then Return

            ' Получаем колонки для Code и Value
            Dim columns = sprav.Columns.OrderBy(Function(c) c.DisplayOrder).ToList()
            If columns.Count < 2 Then Return

            Dim codeColumn = columns(0)  ' Первая колонка = Code
            Dim valueColumn = columns(1) ' Вторая колонка = Value

            ' Вставляем каждое значение по умолчанию
            Dim insertedCount = 0
            For Each def In sprav.DefaultValues
                Try
                    ' Создаём объект динамического типа
                    Dim record = New XPDataObject(Session, classInfo)

                    ' Устанавливаем Code
                    Dim codeMember = classInfo.GetMember(codeColumn.ColumnName)
                    If codeMember IsNot Nothing Then
                        codeMember.SetValue(record, CDec(def.Code))
                    End If

                    ' Устанавливаем Value
                    Dim valueMember = classInfo.GetMember(valueColumn.ColumnName)
                    If valueMember IsNot Nothing Then
                        valueMember.SetValue(record, def.Value)
                    End If

                    record.Save()
                    insertedCount += 1
                Catch ex As Exception
                    ' Выводим полную ошибку
                    System.Console.WriteLine($"  ! ОШИБКА {def.Code} для {sprav.TableName}:")
                    System.Console.WriteLine($"    {ex.GetType().Name}: {ex.Message}")
                End Try
            Next

            System.Console.WriteLine($"  + {sprav.TableName}: вставлено {insertedCount} из {sprav.DefaultValues.Count}")
        End Sub

    End Class

End Namespace
