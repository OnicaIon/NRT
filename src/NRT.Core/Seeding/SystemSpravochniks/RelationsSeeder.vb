Imports DevExpress.Xpo
Imports NRT.Core.Enums
Imports NRT.Core.Models.Metadata
Imports NRT.Core.Services

Namespace Seeding.SystemSpravochniks

    ''' <summary>
    ''' Сидер связей между справочниками (табличные части)
    ''' Аналог RelationTableGeneratrion из MainLib
    ''' </summary>
    Public Class RelationsSeeder
        Inherits BaseSeeder

        Public Sub New(session As Session, localization As LocalizationService)
            MyBase.New(session, localization)
        End Sub

        Public Overrides Sub Seed()
            ' Получаем справочники
            Dim userGroups = GetSpravochnik(ESystemSpravochnik.UserGroups)
            Dim users = GetSpravochnik(ESystemSpravochnik.Users)
            Dim menu = GetSpravochnik(ESystemSpravochnik.Menu)
            Dim displays = GetSpravochnik(ESystemSpravochnik.Displays)
            Dim views = GetSpravochnik(ESystemSpravochnik.Views)
            Dim breakdowns = GetSpravochnik(ESystemSpravochnik.Breakdowns)

            ' 1. Группы пользователей ↔ Пользователи (Many-to-Many)
            If userGroups IsNot Nothing AndAlso users IsNot Nothing Then
                CreateRelation(
                    userGroups,
                    users.Id,
                    ETableParts.UserGroup_User,
                    ERelationType.ManyToMany,
                    "SVY_UGS_USR"
                )
            End If

            ' 2. Группы пользователей ↔ Меню (Many-to-Many)
            If userGroups IsNot Nothing AndAlso menu IsNot Nothing Then
                CreateRelation(
                    userGroups,
                    menu.Id,
                    ETableParts.UserGroup_Menu,
                    ERelationType.ManyToMany,
                    "SVY_UGS_MNU"
                )
            End If

            ' 3. Отображения ↔ Представления (Many-to-Many)
            If displays IsNot Nothing AndAlso views IsNot Nothing Then
                CreateRelation(
                    displays,
                    views.Id,
                    ETableParts.Display_View,
                    ERelationType.ManyToMany,
                    "SVY_OTB_PRD"
                )
            End If

            ' 4. Представления ↔ Разбивки (Many-to-Many)
            If views IsNot Nothing AndAlso breakdowns IsNot Nothing Then
                CreateRelation(
                    views,
                    breakdowns.Id,
                    ETableParts.View_Breakdown,
                    ERelationType.ManyToMany,
                    "SVY_PRD_RZB"
                )
            End If
        End Sub

        Private Function GetSpravochnik(internalId As ESystemSpravochnik) As Spravochnik
            Return Session.Query(Of Spravochnik)() _
                .FirstOrDefault(Function(s) s.InternalId = CInt(internalId))
        End Function

        Private Sub CreateRelation(mainSprav As Spravochnik,
                                    secondarySpravId As Integer,
                                    tablePartId As ETableParts,
                                    relationType As ERelationType,
                                    tableName As String)

            Dim relation As New SpravRelation(Session) With {
                .MainSpravochnik = mainSprav,
                .SecondarySpravochnikId = secondarySpravId,
                .InternalId = CInt(tablePartId),
                .RelationType = relationType,
                .RelationTableName = tableName
            }
            relation.Save()

            System.Console.WriteLine($"    + Связь: {mainSprav.TableName} ↔ [{tableName}]")
        End Sub

    End Class

End Namespace
