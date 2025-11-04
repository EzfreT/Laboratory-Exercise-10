Imports System.IO
Imports System.Linq

Public Class Form1

    Private numbers As New List(Of Integer)

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim num As Integer


        If Integer.TryParse(txtNumber.Text, num) Then
            numbers.Add(num)
            lstNumbers.Items.Add(num)
            txtNumber.Clear()
            txtNumber.Focus()
        Else
            MessageBox.Show("Please enter a valid number.")
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Using writer As New StreamWriter("numbers.txt")
                For Each n In numbers
                    writer.WriteLine(n)
                Next
            End Using
            MessageBox.Show("Numbers saved to numbers.txt successfully!")
        Catch ex As Exception
            MessageBox.Show("Error saving file: " & ex.Message)
        End Try
    End Sub

    Private Sub btnRead_Click(sender As Object, e As EventArgs) Handles btnRead.Click
        Try
            Dim fileNumbers As New List(Of Integer)

            Using reader As New StreamReader("numbers.txt")
                While Not reader.EndOfStream
                    Dim line As String = reader.ReadLine()
                    Dim num As Integer
                    If Integer.TryParse(line, num) Then
                        fileNumbers.Add(num)
                    End If
                End While
            End Using


            Dim sortedNumbers = fileNumbers.OrderBy(Function(n) n).ToList()


            lstNumbers.Items.Clear()
            For Each n In sortedNumbers
                lstNumbers.Items.Add(n)
                Console.WriteLine(n)
            Next

            MessageBox.Show("Numbers read and sorted successfully!")

        Catch ex As Exception
            MessageBox.Show("Error reading file: " & ex.Message)
        End Try
    End Sub
End Class