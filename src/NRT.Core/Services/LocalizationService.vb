Imports DevExpress.Xpo
Imports NRT.Core.Enums
Imports NRT.Core.Models.Metadata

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
            _cache(resource.Oid) = resource
            Return resource.Oid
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
