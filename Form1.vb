Imports System.IO
Public Class Form1
    Dim Digits As New List(Of Integer)

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim bin As String = "ListofDigits.txt"

    End Sub

    Private Sub btnEnter_Click(sender As Object, e As EventArgs) Handles btnEnter.Click
        Dim entra As Integer
        Using writer As New StreamWriter(entra, True)
            writer.WriteLine(Digits.ToString)
        End Using
        Digits.Add(NumericUpDown.Value.ToString())
    End Sub
    Private Sub btnRead_Click(sender As Object, e As EventArgs) Handles btnRead.Click
        Digits.ToList.ToString()
        For Each List In Digits
            lstBox.Items.Add(List)
        Next
    End Sub
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Environment.Exit(0)
    End Sub

    Private Sub NumericUpDown_ValueChanged(sender As Object, e As EventArgs) Handles NumericUpDown.ValueChanged

    End Sub
End Class
