Option Strict On
Option Infer Off

Imports System
Imports System.Collections.Generic
Imports System.IO

Module Module1

    Sub Main(ByVal args As String())
        ' todos.txt は exe と同じ場所（bin\Debug 等）に作られる
        Dim dataPath As String = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "todos.txt")
        Dim store As New TodoStore(dataPath)

        If args Is Nothing OrElse args.Length = 0 Then
            PrintHelp()
            Console.ReadLine()
            Return
        End If

        Dim cmd As String = args(0).ToLowerInvariant()

        Try
            Select Case cmd
                Case "add"
                    If args.Length < 2 Then
                        Console.WriteLine("add はテキストが必要です。例: add ""牛乳を買う""")
                        Return
                    End If

                    Dim text As String = String.Join(" ", args, 1, args.Length - 1)
                    store.Add(text)
                    Console.WriteLine("追加しました: " & text)

                Case "list"
                    Dim items As List(Of TodoItem) = store.ListAll()
                    If items.Count = 0 Then
                        Console.WriteLine("(Todoは空です)")
                    Else
                        Dim i As Integer
                        For i = 0 To items.Count - 1
                            Dim mark As String = If(items(i).Done, "[x]", "[ ]")
                            Console.WriteLine((i + 1).ToString() & ". " & mark & " " & items(i).Text)
                        Next
                    End If

                Case "done"
                    If args.Length < 2 Then
                        Console.WriteLine("done は番号が必要です。例: done 1")
                        Return
                    End If

                    Dim n As Integer
                    If Not Integer.TryParse(args(1), n) OrElse n <= 0 Then
                        Console.WriteLine("番号は 1 以上の整数で指定してください。")
                        Return
                    End If

                    If store.MarkDone(n) Then
                        Console.WriteLine("完了にしました: " & n.ToString())
                    Else
                        Console.WriteLine("その番号は存在しません: " & n.ToString())
                    End If

                Case "clear"
                    store.ClearAll()
                    Console.WriteLine("全消ししました。")

                Case Else
                    PrintHelp()
            End Select

        Catch ex As Exception
            Console.WriteLine("エラー: " & ex.Message)
        End Try

        ' 黒い画面がすぐ消えないように
        Console.WriteLine("")
        Console.WriteLine("Enterキーで終了")
        Console.ReadLine()
    End Sub

    Private Sub PrintHelp()
        Console.WriteLine("MiniTodo - 使い方")
        Console.WriteLine("  add ""text""  : Todo追加")
        Console.WriteLine("  list        : 一覧表示")
        Console.WriteLine("  done n      : n番目を完了")
        Console.WriteLine("  clear       : 全消し")
    End Sub

End Module
