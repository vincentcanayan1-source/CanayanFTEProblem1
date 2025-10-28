Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1
    Private Sub AddArtwork_Click(sender As Object, e As EventArgs) Handles AddArtwork.Click
        Try
            Dim title As String = ArtworkTitle.Text.Trim()
            Dim name As String = ArtistName.Text.Trim()
            Dim category As String = ArtworkCategory.Text.Trim()
            Dim price As Double = ArtworkPrice.Text.Trim()
            DataGridView1.Rows.Add(title, name, category, price)
            Dim average As Double
            average += price
        Catch ex As FormatException
            MessageBox.Show("please input a number")
        Catch ex As ArgumentOutOfRangeException
            MessageBox.Show("error:" & ex.Message)
        Catch ex As Exception
            MessageBox.Show("invalid input")
        End Try




    End Sub

    Private Sub Clear_Click(sender As Object, e As EventArgs) Handles Clear.Click
        DataGridView1.Rows.Clear()

    End Sub

    Private Sub Compute_Click(sender As Object, e As EventArgs) Handles Compute.Click

        Dim totalArtwork As String = DataGridView1.RowCount()
        totalArtwork -= 1
        MessageBox.Show(totalArtwork)
    End Sub

    Private Sub ArtworkCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ArtworkCategory.SelectedIndexChanged

    End Sub
End Class
