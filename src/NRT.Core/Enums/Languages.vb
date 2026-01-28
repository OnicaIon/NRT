Namespace Enums

    ''' <summary>
    ''' Поддерживаемые языки системы
    ''' 1 = Русский, 2 = Румынский, 3 = Английский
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
        ''' Получить имя колонки TXT для языка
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
        Public Function GetLanguageName(lang As ELanguage) As String
            Select Case lang
                Case ELanguage.Russian : Return "Русский"
                Case ELanguage.Romanian : Return "Română"
                Case ELanguage.English : Return "English"
                Case Else : Return "Unknown"
            End Select
        End Function

    End Module

End Namespace
