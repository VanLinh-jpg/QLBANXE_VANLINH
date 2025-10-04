Public Class Form1
    Private Sub MatHangToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MatHangToolStripMenuItem.Click
        Dim f As New frmMatHang
        f.Show()

    End Sub

    Private Sub KhanhHangToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles KhanhHangToolStripMenuItem.Click
        Dim f As New frmKhachHang
        f.Show()

    End Sub


    Private Sub DangNhapToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DangNhapToolStripMenuItem.Click
        Dim f As New frmDangNhap
        f.Show()

    End Sub

    Private Sub lapHoaDonToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles lapHoaDonToolStripMenuItem.Click
        Dim f As New frmHoaDon
        f.Show()
    End Sub
    Private Sub ThoatToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ThoatToolStripMenuItem.Click

        Application.Exit()
    End Sub
    Private Sub DangXuatToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DangXuatToolStripMenuItem.Click
        Dim result As DialogResult = MessageBox.Show("Bạn có muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            Me.Hide()
            Dim frmDangNhap As New frmDangNhap()
            frmDangNhap.Show()
        End If
    End Sub


    Private Sub NhânViênToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NhânViênToolStripMenuItem.Click
        Dim f As New FrmNhanVienvb
        f.Show()
    End Sub

    Private Sub LịchSửMuaHàngToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LịchSửMuaHàngToolStripMenuItem.Click
        Dim f As New frmLichSuMuaHang
        f.Show()
    End Sub

    Private Sub MenuStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles MenuStrip1.ItemClicked

    End Sub
End Class
