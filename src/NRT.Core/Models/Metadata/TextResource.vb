Imports DevExpress.Xpo
Imports NRT.Core.Enums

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
        <Persistent("TXT001")>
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
                Case ELanguage.Russian
                    Return TextRussian
                Case ELanguage.Romanian
                    Return If(String.IsNullOrEmpty(TextRomanian), TextRussian, TextRomanian)
                Case ELanguage.English
                    Return If(String.IsNullOrEmpty(TextEnglish), TextRussian, TextEnglish)
                Case Else
                    Return TextRussian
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
