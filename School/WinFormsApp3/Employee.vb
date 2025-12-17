Imports System.Data.SqlClient

Public Class Employee

    Private Sub Employee_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Hide()
        DataBase.Show()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim con As New SqlConnection
        Dim cmd As New SqlCommand
        con.ConnectionString = "Data Source=172.17.0.1;Initial Catalog=School;User ID=SA;Password=SKdfc154"
        con.Open()
        If (fName.Text = "" Or lName.Text = "" Or Age.Text = "" Or Gender.Text = "" Or Salary.Text = "" Or Depart.Text = "") Then
            MsgBox("Please Enter all the fields", vbExclamation, "Error")
        Else
            cmd = New SqlCommand($"INSERT INTO Employee VALUES('{Guid.NewGuid()}', '{fName.Text}','{lName.Text}',{Age.Text},'{Gender.Text}','{Salary.Text}','{Depart.Text}')", con)
            cmd.ExecuteReader()
            MsgBox("Successfully Saved")
            Me.Show()
            fName.Clear()
            lName.Clear()
            Age.Clear()
            Gender.Text = ""
            Salary.Clear()
            Depart.Text = ""
        End If
        con.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        fName.Clear()
        lName.Clear()
        Age.Clear()
        Gender.Text = ""
        Salary.Clear()
        Depart.Text = ""
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Hide()
        Form1.Show()
    End Sub
End Class