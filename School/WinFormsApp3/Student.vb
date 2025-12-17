Imports System.Data.SqlClient
Public Class Student
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        FName.Clear()
        lName.Clear()
        Address.Clear()
        Age.Clear()
        Gender.Text = ""
    End Sub

    Private Sub Student_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim con As New SqlConnection
        Dim cmd As New SqlCommand
        con.ConnectionString = "Data Source=172.17.0.1;Initial Catalog=School;User ID=SA;Password=SKdfc154"
        con.Open()
        If (FName.Text = "" Or lName.Text = "" Or Address.Text = "" Or Age.Text = "") Then
            MsgBox("Please Enter all the fields", vbExclamation, "Error")
        Else
            cmd = New SqlCommand($"INSERT INTO Student VALUES('{Guid.NewGuid()}', '{FName.Text}','{lName.Text}','{Address.Text}',{Age.Text},'{Gender.Text}')", con)
            cmd.ExecuteReader()
            MsgBox("Successfully Saved")
            Me.Show()
            FName.Clear()
            lName.Clear()
            Address.Clear()
            Age.Clear()
            Gender.Text = ""
        End If
        con.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Hide()
        Form1.Show()
    End Sub
End Class