Imports System.Data.SqlClient

Public Class Data_E
    Dim connection As New SqlConnection("Data Source=172.17.0.1;Initial Catalog=School;User ID=SA;Password=SKdfc154")
    Private Sub Data_S_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim adapter As New SqlDataAdapter("SELECt * From Employee", connection)
        Dim table As New DataTable()
        adapter.Fill(table)
        DataGridView1.DataSource = table


    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
        DataBase.Show()
    End Sub
End Class