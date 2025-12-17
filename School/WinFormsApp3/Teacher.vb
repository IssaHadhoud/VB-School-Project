Imports System.Data.SqlClient
Imports System.Net

Public Class Teacher
    Private Sub Teacher_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim con As New SqlConnection
        Dim cmd As New SqlCommand
        con.ConnectionString = "Data Source=172.17.0.1;Initial Catalog=School;User ID=SA;Password=SKdfc154"
        con.Open()
        If (fName.Text = "" Or lName.Text = "" Or Salary.Text = "" Or Age.Text = "" Or Allocated.Text = "") Then
            MsgBox("Please Enter all the fields", vbExclamation, "Error")
        Else
            cmd = New SqlCommand($"INSERT INTO Teacher VALUES('{Guid.NewGuid()}','{fName.Text}','{lName.Text}','{Salary.Text}','{Age.Text}','{Allocated.Text}','{Gender.Text}')", con)
            cmd.ExecuteReader()
            MsgBox("Successfully Saved")
            Me.Show()
            fName.Clear()
            lName.Clear()
            Salary.Clear()
            Age.Clear()
            Allocated.Clear()
            Gender.Text = ""
        End If
        con.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        fName.Clear()
        lName.Clear()
        Salary.Clear()
        Age.Clear()
        Allocated.Clear()
        Gender.Text = ""
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Hide()
        Form1.Show()
    End Sub

    Private Sub Label7_Click(sender As Object, e As EventArgs) Handles Label7.Click

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Gender.SelectedIndexChanged

    End Sub
End Class