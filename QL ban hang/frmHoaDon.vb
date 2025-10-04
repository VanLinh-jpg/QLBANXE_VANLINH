Imports System.Data.SqlClient

Public Class frmHoaDon
    Private cbMaSP As Object

    ' ---------------- Load -----------------
    Private Sub frmHoaDon_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim f As New ThuVien()
        f.GanNguonDataGridView(dgSanPham, "SELECT * FROM Oto")
        f.GanNguonDataGridView(dgChiTietHoaDon,
            "SELECT MaHD, MaOto, SoLuong, DonGia, (SoLuong*DonGia) AS ThanhTien FROM ChiTietHoaDon")

        ' Không cho nhập mã thủ công
        txtMaHD.ReadOnly = True
        txtTen.ReadOnly = True
    End Sub

    Private Sub LoadData()
        Dim f As New ThuVien()
        f.GanNguonDataGridView(dgSanPham, "SELECT * FROM Oto")
        f.GanNguonDataGridView(dgChiTietHoaDon,
            "SELECT MaHD, MaOto, SoLuong, DonGia, (SoLuong*DonGia) AS ThanhTien FROM ChiTietHoaDon")
    End Sub

    Private Sub ClearText()
        txtMaHD.Text = ""
        txtTen.Text = ""
        txtNgayLap.Text = ""
        txtMaSP.Text = ""
        txtSoLuong.Text = ""
        txtDonGia.Text = ""
        txtThanhTien.Text = ""
    End Sub

    ' ---------------- Thêm Hóa Đơn -----------------
    Private Sub btnThem_Click(sender As Object, e As EventArgs) Handles btnThem.Click
        If txtMaSP.Text = "" Or txtSoLuong.Text = "" Then
            MessageBox.Show("Vui lòng nhập đầy đủ thông tin sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim f As New ThuVien()
        Using conn As SqlConnection = f.KetNoi()

            ' 1. Tạo mới hóa đơn trước
            Dim sqlHoaDon As String =
                "INSERT INTO HoaDon (MaKH, NgayLap, TongTien) 
                 OUTPUT INSERTED.MaHD 
                 VALUES (@MaKH, @NgayLap, 0)"

            Dim cmdHD As New SqlCommand(sqlHoaDon, conn)
            cmdHD.Parameters.AddWithValue("@MaKH", 1) ' hoặc chọn KH từ combobox/danh sách
            cmdHD.Parameters.AddWithValue("@NgayLap", DateTime.Now.Date)

            Dim newMaHD As Integer = Convert.ToInt32(cmdHD.ExecuteScalar())
            txtMaHD.Text = newMaHD.ToString()

            ' 2. Chèn chi tiết hóa đơn
            Dim sqlCTHD As String =
                "INSERT INTO ChiTietHoaDon (MaHD, MaOto, SoLuong, DonGia) 
                 VALUES (@MaHD, @MaOto, @SoLuong, @DonGia)"
            Dim cmdCT As New SqlCommand(sqlCTHD, conn)
            cmdCT.Parameters.AddWithValue("@MaHD", newMaHD)
            cmdCT.Parameters.AddWithValue("@MaOto", txtMaSP.Text)
            cmdCT.Parameters.AddWithValue("@SoLuong", Integer.Parse(txtSoLuong.Text))

            Dim donGia As Decimal
            Decimal.TryParse(txtDonGia.Text.Replace(",", ""), donGia)
            cmdCT.Parameters.AddWithValue("@DonGia", donGia)
            cmdCT.ExecuteNonQuery()

            ' 3. Cập nhật tổng tiền hóa đơn
            Dim sqlUpdate As String =
                "UPDATE HoaDon SET TongTien = (SELECT SUM(SoLuong*DonGia) 
                                              FROM ChiTietHoaDon WHERE MaHD=@MaHD)
                 WHERE MaHD=@MaHD"
            Dim cmdUpdate As New SqlCommand(sqlUpdate, conn)
            cmdUpdate.Parameters.AddWithValue("@MaHD", newMaHD)
            cmdUpdate.ExecuteNonQuery()

            MessageBox.Show("Thêm hóa đơn thành công.")
            LoadData()
            ClearText()
        End Using
    End Sub

    ' ---------------- Xóa Hóa Đơn -----------------
    Private Sub btnXoa_Click(sender As Object, e As EventArgs) Handles btnXoa.Click
        If txtMaHD.Text = "" Then
            MessageBox.Show("Vui lòng chọn hóa đơn cần xóa.")
            Return
        End If

        If MessageBox.Show("Bạn có chắc muốn xóa hóa đơn này?", "Xác nhận", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Dim f As New ThuVien()
            Using conn As SqlConnection = f.KetNoi()
                Dim sql As String = "DELETE FROM ChiTietHoaDon WHERE MaHD=@MaHD"
                Dim cmd As New SqlCommand(sql, conn)
                cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text)
                cmd.ExecuteNonQuery()

                Dim sqlHD As String = "DELETE FROM HoaDon WHERE MaHD=@MaHD"
                Dim cmdHD As New SqlCommand(sqlHD, conn)
                cmdHD.Parameters.AddWithValue("@MaHD", txtMaHD.Text)
                cmdHD.ExecuteNonQuery()
            End Using
            MessageBox.Show("Xóa hóa đơn thành công.")
            LoadData()
            ClearText()
        End If
    End Sub

    ' ---------------- Sửa Chi Tiết -----------------
    Private Sub btnSua_Click(sender As Object, e As EventArgs) Handles btnSua.Click
        If txtMaHD.Text = "" Or txtMaSP.Text = "" Then
            MessageBox.Show("Vui lòng chọn sản phẩm cần sửa.")
            Return
        End If

        Dim f As New ThuVien()
        Using conn As SqlConnection = f.KetNoi()
            Dim sql As String = "UPDATE ChiTietHoaDon 
                                 SET MaOto=@MaOto, SoLuong=@SoLuong, DonGia=@DonGia 
                                 WHERE MaHD=@MaHD AND MaOto=@MaOto"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@MaHD", txtMaHD.Text)
            cmd.Parameters.AddWithValue("@MaOto", txtMaSP.Text)
            cmd.Parameters.AddWithValue("@SoLuong", Integer.Parse(txtSoLuong.Text))
            cmd.Parameters.AddWithValue("@DonGia", Decimal.Parse(txtDonGia.Text.Replace(",", "")))
            cmd.ExecuteNonQuery()

            ' Cập nhật tổng tiền
            Dim sqlUpdate As String =
                "UPDATE HoaDon SET TongTien = (SELECT SUM(SoLuong*DonGia) 
                                              FROM ChiTietHoaDon WHERE MaHD=@MaHD)
                 WHERE MaHD=@MaHD"
            Dim cmdUpdate As New SqlCommand(sqlUpdate, conn)
            cmdUpdate.Parameters.AddWithValue("@MaHD", txtMaHD.Text)
            cmdUpdate.ExecuteNonQuery()
        End Using

        MessageBox.Show("Cập nhật thành công.")
        LoadData()
        ClearText()
    End Sub

    ' ---------------- New -----------------
    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        ClearText()
        txtNgayLap.Text = DateTime.Now.ToString("yyyy-MM-dd")
    End Sub

    ' ---------------- Cell Click -----------------
    Private Sub dgChiTietHoaDon_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgChiTietHoaDon.CellClick
        If e.RowIndex >= 0 Then
            txtMaHD.Text = dgChiTietHoaDon.Rows(e.RowIndex).Cells("MaHD").Value.ToString()
            txtMaSP.Text = dgChiTietHoaDon.Rows(e.RowIndex).Cells("MaOto").Value.ToString()
            txtSoLuong.Text = dgChiTietHoaDon.Rows(e.RowIndex).Cells("SoLuong").Value.ToString()
            txtDonGia.Text = dgChiTietHoaDon.Rows(e.RowIndex).Cells("DonGia").Value.ToString()
            txtThanhTien.Text = dgChiTietHoaDon.Rows(e.RowIndex).Cells("ThanhTien").Value.ToString()
        End If
    End Sub

    ' ---------------- Tính tiền + Hiện Tên ô tô -----------------
    Private Sub txtMaSP_Leave(sender As Object, e As EventArgs) Handles txtMaSP.Leave
        LayThongTinSanPham()
    End Sub

    Private Sub txtSoLuong_TextChanged(sender As Object, e As EventArgs) Handles txtSoLuong.TextChanged
        LayThongTinSanPham()
    End Sub

    Private Sub LayThongTinSanPham()
        If txtMaSP.Text = "" OrElse Not IsNumeric(txtSoLuong.Text) Then
            txtTen.Text = ""
            txtDonGia.Text = ""
            txtThanhTien.Text = ""
            Return
        End If

        Dim f As New ThuVien()
        Using conn As SqlConnection = f.KetNoi()
            Dim cmd As New SqlCommand("SELECT TenOto, GiaBan FROM Oto WHERE MaOto = @MaOto", conn)
            cmd.Parameters.AddWithValue("@MaOto", txtMaSP.Text)

            Dim reader As SqlDataReader = cmd.ExecuteReader()
            If reader.Read() Then
                Dim tenOto As String = reader("TenOto").ToString()
                Dim donGia As Decimal = Convert.ToDecimal(reader("GiaBan"))

                txtTen.Text = tenOto
                txtDonGia.Text = donGia.ToString("N0")

                Dim soLuong As Integer
                If Integer.TryParse(txtSoLuong.Text, soLuong) Then
                    txtThanhTien.Text = (donGia * soLuong).ToString("N0")
                End If
            End If
            reader.Close()
        End Using
    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles Label4.Click

    End Sub
End Class
