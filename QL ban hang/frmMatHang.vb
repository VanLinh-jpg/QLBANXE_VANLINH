Imports System.Data.SqlClient

Public Class frmMatHang
    Private Sub frmMatHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub LoadData()
        Dim f As New ThuVien()
        f.GanNguonDataGridView(dgSanPham, "SELECT * FROM Oto")
    End Sub

    Private Sub ClearText()
        txtMaSP.Text = ""   ' hiển thị mã sản phẩm
        txtTenSP.Text = ""
        txtHangSX.Text = ""
        txtThongSo.Text = ""
        txtSoLuong.Text = ""
        txtGiaBan.Text = ""
    End Sub

    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        If txtTenSP.Text = "" Or txtHangSX.Text = "" Or txtThongSo.Text = "" Or txtSoLuong.Text = "" Or txtGiaBan.Text = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim f As New ThuVien()
        Dim sql As String = "INSERT INTO Oto (TenOto, HangSX, GiaBan, SoLuongTon, ThongSoKyThuat) 
                             VALUES (@TenOto, @HangSX, @GiaBan, @SoLuongTon, @ThongSoKyThuat)"
        Using conn As SqlConnection = f.KetNoi()
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@TenOto", txtTenSP.Text)
            cmd.Parameters.AddWithValue("@HangSX", txtHangSX.Text)
            cmd.Parameters.AddWithValue("@GiaBan", txtGiaBan.Text)
            cmd.Parameters.AddWithValue("@SoLuongTon", txtSoLuong.Text)
            cmd.Parameters.AddWithValue("@ThongSoKyThuat", txtThongSo.Text)
            Try
                cmd.ExecuteNonQuery()
                MessageBox.Show("Thêm sản phẩm thành công.")
                LoadData()
                ClearText()
            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        If txtMaSP.Text = "" Then
            MessageBox.Show("Vui lòng chọn sản phẩm cần sửa.")
            Return
        End If

        Dim f As New ThuVien()
        Dim sql As String = "UPDATE Oto 
                             SET TenOto=@TenOto, HangSX=@HangSX, GiaBan=@GiaBan, 
                                 SoLuongTon=@SoLuongTon, ThongSoKyThuat=@ThongSoKyThuat 
                             WHERE MaOto=@MaOto"
        Using conn As SqlConnection = f.KetNoi()
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@TenOto", txtTenSP.Text)
            cmd.Parameters.AddWithValue("@HangSX", txtHangSX.Text)
            cmd.Parameters.AddWithValue("@GiaBan", txtGiaBan.Text)
            cmd.Parameters.AddWithValue("@SoLuongTon", txtSoLuong.Text)
            cmd.Parameters.AddWithValue("@ThongSoKyThuat", txtThongSo.Text)
            cmd.Parameters.AddWithValue("@MaOto", txtMaSP.Text)
            Try
                cmd.ExecuteNonQuery()
                MessageBox.Show("Cập nhật sản phẩm thành công.")
                LoadData()
                ClearText()
            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message)
            End Try
        End Using
    End Sub

    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If txtMaSP.Text = "" Then
            MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.")
            Return
        End If

        If MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Dim f As New ThuVien()
            Dim sql As String = "DELETE FROM Oto WHERE MaOto=@MaOto"
            Using conn As SqlConnection = f.KetNoi()
                Dim cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@MaOto", txtMaSP.Text)
                Try
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Xóa sản phẩm thành công.")
                    LoadData()
                    ClearText()
                Catch ex As Exception
                    MessageBox.Show("Lỗi: " & ex.Message)
                End Try
            End Using
        End If
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearText()
    End Sub

    Private Sub dgSanPham_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgSanPham.CellClick
        If e.RowIndex >= 0 Then
            txtMaSP.Text = dgSanPham.Rows(e.RowIndex).Cells("MaOto").Value.ToString()
            txtTenSP.Text = dgSanPham.Rows(e.RowIndex).Cells("TenOto").Value.ToString()
            txtHangSX.Text = dgSanPham.Rows(e.RowIndex).Cells("HangSX").Value.ToString()
            txtGiaBan.Text = dgSanPham.Rows(e.RowIndex).Cells("GiaBan").Value.ToString()
            txtSoLuong.Text = dgSanPham.Rows(e.RowIndex).Cells("SoLuongTon").Value.ToString()
            txtThongSo.Text = dgSanPham.Rows(e.RowIndex).Cells("ThongSoKyThuat").Value.ToString()
        End If
    End Sub
End Class
