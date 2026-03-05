Option Strict On
Option Infer Off

Imports System
Imports System.Collections.Generic
Imports System.IO
Imports System.Text

Public Class TodoItem
    Public Property Done As Boolean
    Public Property Text As String

    Public Sub New(ByVal done As Boolean, ByVal text As String)
        Me.Done = done
        Me.Text = If(text, "")
    End Sub
End Class

Public Class TodoStore

    Private ReadOnly _path As String

    Public Sub New(ByVal path As String)
        _path = path
    End Sub

    Public Sub Add(ByVal text As String)
        If text Is Nothing Then text = ""
        ' 区切り文字が壊れないように簡易置換
        text = text.Replace("|", "｜")

        Dim items As List(Of TodoItem) = LoadItems()
        items.Add(New TodoItem(False, text))
        SaveItems(items)
    End Sub

    Public Function ListAll() As List(Of TodoItem)
        Return LoadItems()
    End Function

    ' n は 1始まり
    Public Function MarkDone(ByVal n As Integer) As Boolean
        Dim items As List(Of TodoItem) = LoadItems()
        Dim idx As Integer = n - 1
        If idx < 0 OrElse idx >= items.Count Then Return False

        items(idx).Done = True
        SaveItems(items)
        Return True
    End Function

    Public Sub ClearAll()
        If File.Exists(_path) Then
            File.Delete(_path)
        End If
    End Sub

    ' 保存形式: 0|text  または 1|text
    Private Function LoadItems() As List(Of TodoItem)
        Dim items As New List(Of TodoItem)()

        If Not File.Exists(_path) Then
            Return items
        End If

        Dim lines() As String = File.ReadAllLines(_path, Encoding.UTF8)
        Dim i As Integer
        For i = 0 To lines.Length - 1
            Dim line As String = lines(i)
            If String.IsNullOrEmpty(line) Then Continue For

            Dim bar As Integer = line.IndexOf("|"c)
            If bar < 0 Then Continue For

            Dim donePart As String = line.Substring(0, bar).Trim()
            Dim textPart As String = line.Substring(bar + 1)

            Dim done As Boolean = (donePart = "1")
            items.Add(New TodoItem(done, textPart))
        Next

        Return items
    End Function

    Private Sub SaveItems(ByVal items As List(Of TodoItem))
        Dim lines As New List(Of String)()

        Dim i As Integer
        For i = 0 To items.Count - 1
            Dim it As TodoItem = items(i)
            Dim d As String = If(it.Done, "1", "0")
            lines.Add(d & "|" & it.Text)
        Next

        File.WriteAllLines(_path, lines.ToArray(), Encoding.UTF8)
    End Sub

End Class
