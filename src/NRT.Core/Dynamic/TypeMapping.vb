Imports NRT.Core.Enums

Namespace Dynamic

    ''' <summary>
    ''' Маппинг EDataTypes → CLR Type для XPO
    ''' </summary>
    Public Module TypeMapping

        ''' <summary>
        ''' Получить CLR тип для EDataTypes
        ''' </summary>
        ''' <param name="dataType">Тип данных</param>
        ''' <param name="isKey">Не используется (ключ всегда GUID Oid)</param>
        Public Function ToClrType(dataType As EDataTypes, Optional isKey As Boolean = False) As Type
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
                    Return GetType(Integer?)

                Case EDataTypes.Guid
                    Return GetType(Guid)

                Case EDataTypes.Color, EDataTypes.MultiGroups, EDataTypes.Status
                    Return GetType(Integer)

                Case EDataTypes.Password
                    Return GetType(Byte())

                Case Else
                    ' Ссылка на другой справочник (тип > 0)
                    If CInt(dataType) > 0 Then
                        Return GetType(Integer?)
                    End If
                    Return GetType(Object)
            End Select
        End Function

        ''' <summary>
        ''' Получить SQL тип для EDataTypes
        ''' </summary>
        Public Function ToSqlType(dataType As EDataTypes,
                                   Optional maxLength As Integer = 13,
                                   Optional precision As Integer = 0) As String
            Select Case dataType
                Case EDataTypes.Password
                    Return "binary(16)"

                Case EDataTypes.Guid
                    Return "uniqueidentifier"

                Case EDataTypes.Numeric, EDataTypes.Bio, EDataTypes.BioNew,
                     EDataTypes.Images, EDataTypes.Files
                    If precision > 0 Then
                        Return $"numeric({maxLength}, {precision})"
                    Else
                        Return $"numeric({maxLength}, 0)"
                    End If

                Case EDataTypes.String
                    Return $"nchar({maxLength})"

                Case EDataTypes.VarChar
                    Return $"nvarchar({maxLength})"

                Case EDataTypes.Time
                    Return "nchar(10)"

                Case EDataTypes.DateTime
                    Return "datetime"

                Case EDataTypes.XmlData
                    Return "nvarchar(3000)"

                Case EDataTypes.Color
                    Return "numeric(10, 0)"

                Case EDataTypes.MultiGroups
                    Return "numeric(13, 0)"

                Case EDataTypes.Status
                    Return "numeric(5, 0)"

                Case Else
                    Return "numeric(13, 0)"
            End Select
        End Function

    End Module

End Namespace
