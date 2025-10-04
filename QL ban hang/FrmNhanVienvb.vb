Imports System.Data.SqlClient

Public Class FrmNhanVienvb
    Private Sub frmNhanVien_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    ' Hàm load dữ liệu lên DataGridView
    Private Sub LoadData()
        Dim f As New ThuVien()
        f.GanNguonDataGridView(dgNhanVien, "SELECT * FROM NhanVien")
    End Sub

    ' Xóa trắng ô nhập
    Private Sub ClearText()
        txtMaNV.Text = ""
        txtTenNV.Text = ""
        txtChucVu.Text = ""
        txtSoDT.Text = ""
        txtDiaChi.Text = ""
    End Sub

    ' Thêm nhân viên
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        If txtTenNV.Text = "" Or txtChucVu.Text = "" Or txtSoDT.Text = "" Or txtDiaChi.Text = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim f As New ThuVien()
        Dim sql As String = "INSERT INTO NhanVien (TenNV, ChucVu, SoDT, DiaChi) VALUES (@TenNV, @ChucVu, @SoDT, @DiaChi)"
        Using conn As SqlConnection = f.KetNoi()
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text)
            cmd.Parameters.AddWithValue("@ChucVu", txtChucVu.Text)
            cmd.Parameters.AddWithValue("@SoDT", txtSoDT.Text)
            cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text)

            Try
                cmd.ExecuteNonQuery()
                MessageBox.Show("Thêm nhân viên thành công.")
                LoadData()
                ClearText()
            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message)
            End Try
        End Using
    End Sub

    ' Sửa nhân viên
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        If txtMaNV.Text = "" Then
            MessageBox.Show("Vui lòng chọn nhân viên cần sửa.")
            Return
        End If

        Dim f As New ThuVien()
        Dim sql As String = "UPDATE NhanVien SET TenNV=@TenNV, ChucVu=@ChucVu, SoDT=@SoDT, DiaChi=@DiaChi WHERE MaNV=@MaNV"
        Using conn As SqlConnection = f.KetNoi()
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@TenNV", txtTenNV.Text)
            cmd.Parameters.AddWithValue("@ChucVu", txtChucVu.Text)
            cmd.Parameters.AddWithValue("@SoDT", txtSoDT.Text)
            cmd.Parameters.AddWithValue("@DiaChi", txtDiaChi.Text)
            cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text)

            Try
                cmd.ExecuteNonQuery()
                MessageBox.Show("Cập nhật nhân viên thành công.")
                LoadData()
                ClearText()
            Catch ex As Exception
                MessageBox.Show("Lỗi: " & ex.Message)
            End Try
        End Using
    End Sub

    ' Xóa nhân viên
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If txtMaNV.Text = "" Then
            MessageBox.Show("Vui lòng chọn nhân viên cần xóa.")
            Return
        End If

        If MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Dim f As New ThuVien()
            Dim sql As String = "DELETE FROM NhanVien WHERE MaNV=@MaNV"
            Using conn As SqlConnection = f.KetNoi()
                Dim cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@MaNV", txtMaNV.Text)
                Try
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Xóa nhân viên thành công.")
                    LoadData()
                    ClearText()
                Catch ex As Exception
                    MessageBox.Show("Lỗi: " & ex.Message)
                End Try
            End Using
        End If
    End Sub

    ' Nút New để nhập mới
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearText()
    End Sub

    ' Click chọn dữ liệu trong DataGridView
    Private Sub dgNhanVien_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgNhanVien.CellClick
        If e.RowIndex >= 0 Then
            txtMaNV.Text = dgNhanVien.Rows(e.RowIndex).Cells("MaNV").Value.ToString()
            txtTenNV.Text = dgNhanVien.Rows(e.RowIndex).Cells("TenNV").Value.ToString()
            txtChucVu.Text = dgNhanVien.Rows(e.RowIndex).Cells("ChucVu").Value.ToString()
            txtSoDT.Text = dgNhanVien.Rows(e.RowIndex).Cells("SoDT").Value.ToString()
            txtDiaChi.Text = dgNhanVien.Rows(e.RowIndex).Cells("DiaChi").Value.ToString()
        End If
    End Sub

    Private Sub dgNhanVien_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgNhanVien.CellContentClick

    End Sub
End Class
