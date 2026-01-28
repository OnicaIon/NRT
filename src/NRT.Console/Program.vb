Imports NRT.Core.Core

Module Program

    ''' <summary>
    ''' Точка входа приложения NRT
    ''' </summary>
    Sub Main(args As String())
        System.Console.OutputEncoding = System.Text.Encoding.UTF8
        System.Console.WriteLine()
        System.Console.WriteLine("╔════════════════════════════════════════════════════════════╗")
        System.Console.WriteLine("║           NRT - New Retail Technology                      ║")
        System.Console.WriteLine("║           .NET 8 + DevExpress XPO 24.x                     ║")
        System.Console.WriteLine("╚════════════════════════════════════════════════════════════╝")
        System.Console.WriteLine()

        ' Строка подключения (можно вынести в конфиг)
        Dim connectionString = "Data Source=DESKTOP-RULFD9F;Initial Catalog=NRT_Database;Integrated Security=True;TrustServerCertificate=True"

        ' Проверяем аргументы командной строки
        If args.Length > 0 Then
            connectionString = args(0)
        End If

        System.Console.WriteLine($"Строка подключения: {connectionString}")
        System.Console.WriteLine()

        Dim app As NrtApplication = Nothing

        Try
            ' Создаём и инициализируем приложение
            app = New NrtApplication(connectionString)
            app.Initialize()

            ' Показываем статистику
            app.ShowStatistics()

            System.Console.WriteLine("Нажмите любую клавишу для выхода...")
            System.Console.ReadKey()

        Catch ex As Exception
            System.Console.WriteLine()
            System.Console.WriteLine("═══ ОШИБКА ═══")
            System.Console.WriteLine(ex.Message)
            System.Console.WriteLine()
            System.Console.WriteLine("Stack trace:")
            System.Console.WriteLine(ex.StackTrace)
            System.Console.WriteLine()
            System.Console.WriteLine("Нажмите любую клавишу для выхода...")
            System.Console.ReadKey()

        Finally
            app?.Shutdown()
        End Try

    End Sub

End Module
