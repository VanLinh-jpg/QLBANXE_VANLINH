Imports System.Data.SqlClient

Public Class frmLichSuMuaHang

    Private Sub frmLichSuMuaHang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Set định dạng cho DateTimePicker
        dtpNgayThang.Format = DateTimePickerFormat.Custom
        dtpNgayThang.CustomFormat = "yyyy-MM-dd"
    End Sub

    ' Nút tìm kiếm
    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btnTimKiem.Click
        Dim ngay As String = dtpNgayThang.Value.ToString("yyyy-MM-dd")
        Dim hoTen As String = txtHoTen.Text.Trim()

        Dim f As New ThuVien()
        Using conn As SqlConnection = f.KetNoi()
            Dim sql As String =
                "SELECT HD.MaHD, KH.TenKH, HD.NgayLap, 
                        SP.TenOto AS TenSanPham, 
                        CTHD.SoLuong, 
                        NV.TenNV AS NhanVienBan,
                        HD.TongTien
                 FROM HoaDon HD
                 JOIN KhachHang KH ON HD.MaKH = KH.MaKH
                 JOIN ChiTietHoaDon CTHD ON HD.MaHD = CTHD.MaHD
                 JOIN Oto SP ON CTHD.MaOto = SP.MaOto
                 JOIN NhanVien NV ON HD.MaNV = NV.MaNV
                 WHERE CONVERT(date, HD.NgayLap) = @NgayLap
                   AND (@TenKH = '' OR KH.TenKH LIKE '%' + @TenKH + '%')"

            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@NgayLap", ngay)
            cmd.Parameters.AddWithValue("@TenKH", hoTen)

            Dim adapter As New SqlDataAdapter(cmd)
            Dim table As New DataTable()
            adapter.Fill(table)

            dgLichSu.DataSource = table
        End Using
    End Sub

    ' Nút đóng
    Private Sub btnDong_Click(sender As Object, e As EventArgs) Handles btnDong.Click
        Me.Close()
    End Sub

End Class
