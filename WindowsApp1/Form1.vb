Imports MySql.Data.MySqlClient

Public Class Form1

    ' 🔗 MySQL Connection
    Dim conn As New MySqlConnection("server=localhost;user id=root;password=root;database=car_rental_db;")

    ' ============================================================
    '   LOAD DATA
    ' ============================================================
    Public Sub LoadData()
        Try
            Dim query As String = "SELECT id, car_model, renter_name, start_date, end_date 
                                   FROM rental_transactions 
                                   WHERE is_deleted = 0"

            Dim adapter As New MySqlDataAdapter(query, conn)
            Dim table As New DataTable()

            adapter.Fill(table)
            DataGridView1.DataSource = table

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    ' ============================================================
    '   ADD BUTTON
    ' ============================================================
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        If txtRenterName.Text = "" Or txtCarModel.Text = "" Then
            MessageBox.Show("Please fill in all required fields.")
            Exit Sub
        End If

        Try
            conn.Open()

            Dim query As String = "INSERT INTO rental_transactions 
                                  (car_model, renter_name, start_date, end_date)
                                  VALUES 
                                  (@car_model, @renter_name, @start_date, @end_date)"

            Dim cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@car_model", txtCarModel.Text)
            cmd.Parameters.AddWithValue("@renter_name", txtRenterName.Text)
            cmd.Parameters.AddWithValue("@start_date", dtpStartDate.Value)
            cmd.Parameters.AddWithValue("@end_date", dtpEndDate.Value)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Record added successfully!")

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            conn.Close()
            LoadData()
        End Try
    End Sub

    ' ============================================================
    '   UPDATE BUTTON
    ' ============================================================
    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        If txtID.Text = "" Then
            MessageBox.Show("Select a record from the table first.")
            Exit Sub
        End If

        Try
            conn.Open()

            Dim query As String = "UPDATE rental_transactions SET
                                   car_model=@car_model,
                                   renter_name=@renter_name,
                                   start_date=@start_date,
                                   end_date=@end_date
                                   WHERE id=@id"

            Dim cmd As New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@car_model", txtCarModel.Text)
            cmd.Parameters.AddWithValue("@renter_name", txtRenterName.Text)
            cmd.Parameters.AddWithValue("@start_date", dtpStartDate.Value)
            cmd.Parameters.AddWithValue("@end_date", dtpEndDate.Value)
            cmd.Parameters.AddWithValue("@id", txtID.Text)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Record updated!")

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            conn.Close()
            LoadData()
        End Try

    End Sub

    ' ============================================================
    '   DELETE BUTTON (SOFT DELETE)
    ' ============================================================
    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click

        If txtID.Text = "" Then
            MessageBox.Show("Select a record to delete.")
            Exit Sub
        End If

        Try
            conn.Open()

            Dim query As String = "UPDATE rental_transactions 
                                   SET is_deleted = 1 
                                   WHERE id = @id"

            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@id", txtID.Text)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Record deleted successfully (soft delete).")

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            conn.Close()
            LoadData()
        End Try

    End Sub

    ' ============================================================
    '   LOAD BUTTON
    ' ============================================================
    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        LoadData()
    End Sub

    ' ============================================================
    '   SELECT ROW IN DATAGRIDVIEW
    ' ============================================================
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick

        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

            txtID.Text = row.Cells("id").Value.ToString()
            txtCarModel.Text = row.Cells("car_model").Value.ToString()
            txtRenterName.Text = row.Cells("renter_name").Value.ToString()
            dtpStartDate.Value = row.Cells("start_date").Value
            dtpEndDate.Value = row.Cells("end_date").Value
        End If

    End Sub

    ' ============================================================
    '   AUTO-LOAD WHEN FORM OPENS (optional)
    ' ============================================================
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

End Class

