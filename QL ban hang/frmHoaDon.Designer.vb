<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmHoaDon
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.txtTen = New System.Windows.Forms.TextBox()
        Me.btnNew = New System.Windows.Forms.Button()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtNgayLap = New System.Windows.Forms.DateTimePicker()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.txtMaSP = New System.Windows.Forms.TextBox()
        Me.txtSoLuong = New System.Windows.Forms.TextBox()
        Me.txtDonGia = New System.Windows.Forms.TextBox()
        Me.txtThanhTien = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.dgChiTietHoaDon = New System.Windows.Forms.DataGridView()
        Me.txtMaHD = New System.Windows.Forms.TextBox()
        Me.dgSanPham = New System.Windows.Forms.DataGridView()
        CType(Me.dgChiTietHoaDon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgSanPham, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtTen
        '
        Me.txtTen.Location = New System.Drawing.Point(312, 141)
        Me.txtTen.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtTen.Name = "txtTen"
        Me.txtTen.Size = New System.Drawing.Size(100, 23)
        Me.txtTen.TabIndex = 1
        '
        'btnNew
        '
        Me.btnNew.Location = New System.Drawing.Point(508, 616)
        Me.btnNew.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnNew.Name = "btnNew"
        Me.btnNew.Size = New System.Drawing.Size(93, 66)
        Me.btnNew.TabIndex = 2
        Me.btnNew.Text = "New"
        Me.btnNew.UseVisualStyleBackColor = True
        '
        'btnSua
        '
        Me.btnSua.Location = New System.Drawing.Point(227, 616)
        Me.btnSua.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(84, 66)
        Me.btnSua.TabIndex = 2
        Me.btnSua.Text = "Sửa hóa đơn"
        Me.btnSua.UseVisualStyleBackColor = True
        '
        'btnThem
        '
        Me.btnThem.Location = New System.Drawing.Point(85, 616)
        Me.btnThem.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(91, 66)
        Me.btnThem.TabIndex = 2
        Me.btnThem.Text = "Lưu hóa đơn "
        Me.btnThem.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(165, 314)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(116, 16)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Tổng Thành Tiền"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Times New Roman", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(162, 9)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(149, 38)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Hóa Đơn"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(165, 71)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(83, 16)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "Mã hóa đơn"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(166, 145)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(75, 20)
        Me.Label4.TabIndex = 5
        Me.Label4.Text = "Tên ô tô"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(166, 109)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(62, 16)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "Ngày lập"
        '
        'txtNgayLap
        '
        Me.txtNgayLap.Location = New System.Drawing.Point(312, 109)
        Me.txtNgayLap.Name = "txtNgayLap"
        Me.txtNgayLap.Size = New System.Drawing.Size(200, 23)
        Me.txtNgayLap.TabIndex = 6
        '
        'btnXoa
        '
        Me.btnXoa.Location = New System.Drawing.Point(357, 616)
        Me.btnXoa.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(83, 66)
        Me.btnXoa.TabIndex = 2
        Me.btnXoa.Text = "Xóa hóa đơn"
        Me.btnXoa.UseVisualStyleBackColor = True
        '
        'txtMaSP
        '
        Me.txtMaSP.Location = New System.Drawing.Point(312, 180)
        Me.txtMaSP.Name = "txtMaSP"
        Me.txtMaSP.Size = New System.Drawing.Size(99, 23)
        Me.txtMaSP.TabIndex = 7
        '
        'txtSoLuong
        '
        Me.txtSoLuong.Location = New System.Drawing.Point(312, 223)
        Me.txtSoLuong.Name = "txtSoLuong"
        Me.txtSoLuong.Size = New System.Drawing.Size(99, 23)
        Me.txtSoLuong.TabIndex = 7
        '
        'txtDonGia
        '
        Me.txtDonGia.Location = New System.Drawing.Point(312, 266)
        Me.txtDonGia.Name = "txtDonGia"
        Me.txtDonGia.Size = New System.Drawing.Size(99, 23)
        Me.txtDonGia.TabIndex = 7
        '
        'txtThanhTien
        '
        Me.txtThanhTien.Location = New System.Drawing.Point(312, 307)
        Me.txtThanhTien.Name = "txtThanhTien"
        Me.txtThanhTien.Size = New System.Drawing.Size(99, 23)
        Me.txtThanhTien.TabIndex = 7
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(165, 183)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(92, 16)
        Me.Label7.TabIndex = 5
        Me.Label7.Text = "Mã sản phẩm"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(165, 226)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(65, 16)
        Me.Label8.TabIndex = 5
        Me.Label8.Text = "Số lượng"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(165, 273)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(57, 16)
        Me.Label9.TabIndex = 5
        Me.Label9.Text = "Đơn giá"
        '
        'dgChiTietHoaDon
        '
        Me.dgChiTietHoaDon.BackgroundColor = System.Drawing.Color.LemonChiffon
        Me.dgChiTietHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgChiTietHoaDon.Location = New System.Drawing.Point(62, 361)
        Me.dgChiTietHoaDon.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgChiTietHoaDon.Name = "dgChiTietHoaDon"
        Me.dgChiTietHoaDon.RowHeadersWidth = 51
        Me.dgChiTietHoaDon.Size = New System.Drawing.Size(539, 118)
        Me.dgChiTietHoaDon.TabIndex = 3
        '
        'txtMaHD
        '
        Me.txtMaHD.Location = New System.Drawing.Point(312, 71)
        Me.txtMaHD.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtMaHD.Name = "txtMaHD"
        Me.txtMaHD.Size = New System.Drawing.Size(100, 23)
        Me.txtMaHD.TabIndex = 1
        '
        'dgSanPham
        '
        Me.dgSanPham.BackgroundColor = System.Drawing.Color.LemonChiffon
        Me.dgSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgSanPham.Location = New System.Drawing.Point(62, 479)
        Me.dgSanPham.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgSanPham.Name = "dgSanPham"
        Me.dgSanPham.RowHeadersWidth = 51
        Me.dgSanPham.Size = New System.Drawing.Size(539, 118)
        Me.dgSanPham.TabIndex = 3
        '
        'frmHoaDon
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(652, 882)
        Me.Controls.Add(Me.txtThanhTien)
        Me.Controls.Add(Me.txtDonGia)
        Me.Controls.Add(Me.txtSoLuong)
        Me.Controls.Add(Me.txtMaSP)
        Me.Controls.Add(Me.txtNgayLap)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dgSanPham)
        Me.Controls.Add(Me.dgChiTietHoaDon)
        Me.Controls.Add(Me.btnThem)
        Me.Controls.Add(Me.btnSua)
        Me.Controls.Add(Me.btnXoa)
        Me.Controls.Add(Me.btnNew)
        Me.Controls.Add(Me.txtMaHD)
        Me.Controls.Add(Me.txtTen)
        Me.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "frmHoaDon"
        Me.Text = " "
        CType(Me.dgChiTietHoaDon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgSanPham, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtTen As TextBox
    Friend WithEvents btnNew As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnThem As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtNgayLap As DateTimePicker
    Friend WithEvents btnXoa As Button
    Friend WithEvents txtMaSP As TextBox
    Friend WithEvents txtSoLuong As TextBox
    Friend WithEvents txtDonGia As TextBox
    Friend WithEvents txtThanhTien As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents dgChiTietHoaDon As DataGridView
    Friend WithEvents txtMaHD As TextBox
    Friend WithEvents dgSanPham As DataGridView
End Class
