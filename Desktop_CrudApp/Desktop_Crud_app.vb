
Imports System.Data.OleDb
Public Class Desktop_Crud_app
    Dim conn As New OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\Users\Ndanji\Documents\FSample.mdb")
    Private Sub bind_data()
        Dim cmd1 As New OleDbCommand("SELECT * FROM MyTable", conn)
        Dim da As New OleDbDataAdapter
        da.SelectCommand = cmd1
        Dim SampleTable1 As New DataTable
        SampleTable1.Clear()
        da.Fill(SampleTable1)
        DataGridView1.DataSource = SampleTable1
    End Sub

    Private Sub Desktop_Crud_app_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        bind_data()
    End Sub

    Private Sub btnInsert_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnInsert.Click
        Dim strsql As String
        strsql = "Insert into MyTable(ID,firstname,lastname,sum1)Values(@id,@firstname,@lastname,@sum1)"
        Dim cmd2 As New OleDbCommand(strsql, conn)
        cmd2.Parameters.AddWithValue("@id", txtID.Text)
        cmd2.Parameters.AddWithValue("@firstname", txtFirst.Text)
        cmd2.Parameters.AddWithValue("@lastname", txtLast.Text)
        cmd2.Parameters.AddWithValue("@sum1", txtSum.Text)
        conn.Open()
        cmd2.ExecuteNonQuery()
        conn.Close()
        bind_data()
    End Sub

    Private Sub btnClear_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClear.Click
        txtFirst.Clear()
        txtID.Clear()
        txtLast.Clear()
        txtSum.Clear()
    End Sub

    Private Sub DataGridView1_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Dim index As Integer
        index = e.RowIndex
        Dim selectedRow As DataGridViewRow = DataGridView1.Rows(index)
        txtID.Text = selectedRow.Cells(0).Value.ToString
        txtFirst.Text = selectedRow.Cells(1).Value.ToString
        txtLast.Text = selectedRow.Cells(2).Value.ToString
        txtSum.Text = selectedRow.Cells(3).Value.ToString
    End Sub

    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Dim cmd4 As New OleDbCommand("Update MyTable set firstname='" & txtFirst.Text & "',lastname='" & txtLast.Text & "',sum1=" & txtSum.Text & " where id=" & txtID.Text & "", conn)
        conn.Open()
        cmd4.ExecuteNonQuery()
        conn.Close()
        bind_data()
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Dim cmd5 As New OleDbCommand("DELETE FROM MyTable where ID=@id", conn)
        cmd5.Parameters.AddWithValue("@id", txtID.Text)
        conn.Open()
        cmd5.ExecuteNonQuery()
        conn.Close()
        bind_data()
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        PrintPreviewDialog1.Document = PrintDocument1
        PrintPreviewDialog1.PrintPreviewControl.Zoom = 1
        PrintPreviewDialog1.ShowDialog()
    End Sub

    Private Sub PrintDocument1_PrintPage(ByVal sender As System.Object, ByVal e As System.Drawing.Printing.PrintPageEventArgs) Handles PrintDocument1.PrintPage
        Dim imagebmp As New Bitmap(Me.DataGridView1.Width, Me.DataGridView1.Height)
        DataGridView1.DrawToBitmap(imagebmp, New Rectangle(0, 0, Me.DataGridView1.Width, Me.DataGridView1.Height))
        e.Graphics.DrawImage(imagebmp, 120, 20)
    End Sub

    
    Private Sub btnSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Dim cmd1 As New OleDbCommand("SELECT * FROM MyTable where firstname like '%' +@parm1+ '%' ", conn)
        cmd1.Parameters.AddWithValue("@parm1", txtSearch.Text)
        Dim da As New OleDbDataAdapter
        da.SelectCommand = cmd1
        Dim SampleTable1 As New DataTable
        SampleTable1.Clear()
        da.Fill(SampleTable1)
        DataGridView1.DataSource = SampleTable1
    End Sub
End Class
