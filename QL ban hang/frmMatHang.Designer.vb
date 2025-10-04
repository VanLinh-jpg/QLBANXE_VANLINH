<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMatHang
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.sp = New System.Windows.Forms.Label()
        Me.sa = New System.Windows.Forms.Label()
        Me.ms = New System.Windows.Forms.Label()
        Me.txtTenSP = New System.Windows.Forms.TextBox()
        Me.txtThongSo = New System.Windows.Forms.TextBox()
        Me.btnThem = New System.Windows.Forms.Button()
        Me.btnSua = New System.Windows.Forms.Button()
        Me.btnXoa = New System.Windows.Forms.Button()
        Me.btnNew = New System.Windows.Forms.Button()
        Me.dgSanPham = New System.Windows.Forms.DataGridView()
        Me.txt = New System.Windows.Forms.Label()
        Me.slg = New System.Windows.Forms.Label()
        Me.txtHangSX = New System.Windows.Forms.TextBox()
        Me.txtSoLuong = New System.Windows.Forms.TextBox()
        Me.txtGiaBan = New System.Windows.Forms.TextBox()
        Me.msp = New System.Windows.Forms.Label()
        Me.txtMaSP = New System.Windows.Forms.TextBox()
        CType(Me.dgSanPham, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Snow
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 19.8!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.ImageAlign = System.Drawing.ContentAlignment.TopLeft
        Me.Label1.Location = New System.Drawing.Point(409, 36)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(310, 78)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "THÔNG TIN Ô TÔ" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'sp
        '
        Me.sp.AutoSize = True
        Me.sp.Location = New System.Drawing.Point(125, 250)
        Me.sp.Name = "sp"
        Me.sp.Size = New System.Drawing.Size(117, 29)
        Me.sp.TabIndex = 1
        Me.sp.Text = "Tên Ô Tô"
        '
        'sa
        '
        Me.sa.AutoSize = True
        Me.sa.Location = New System.Drawing.Point(69, 305)
        Me.sa.Name = "sa"
        Me.sa.Size = New System.Drawing.Size(173, 29)
        Me.sa.TabIndex = 1
        Me.sa.Text = "Hãng Sản Xuất"
        '
        'ms
        '
        Me.ms.AutoSize = True
        Me.ms.Location = New System.Drawing.Point(23, 470)
        Me.ms.Name = "ms"
        Me.ms.Size = New System.Drawing.Size(219, 29)
        Me.ms.TabIndex = 1
        Me.ms.Text = "Thông Số Kỹ Thuật"
        '
        'txtTenSP
        '
        Me.txtTenSP.Location = New System.Drawing.Point(248, 250)
        Me.txtTenSP.Name = "txtTenSP"
        Me.txtTenSP.Size = New System.Drawing.Size(220, 34)
        Me.txtTenSP.TabIndex = 2
        '
        'txtThongSo
        '
        Me.txtThongSo.Location = New System.Drawing.Point(248, 470)
        Me.txtThongSo.Name = "txtThongSo"
        Me.txtThongSo.Size = New System.Drawing.Size(220, 34)
        Me.txtThongSo.TabIndex = 2
        '
        'btnThem
        '
        Me.btnThem.Location = New System.Drawing.Point(491, 426)
        Me.btnThem.Name = "btnThem"
        Me.btnThem.Size = New System.Drawing.Size(116, 42)
        Me.btnThem.TabIndex = 4
        Me.btnThem.Text = "Thêm"
        Me.btnThem.UseVisualStyleBackColor = True
        '
        'btnSua
        '
        Me.btnSua.Location = New System.Drawing.Point(655, 426)
        Me.btnSua.Name = "btnSua"
        Me.btnSua.Size = New System.Drawing.Size(116, 42)
        Me.btnSua.TabIndex = 4
        Me.btnSua.Text = "Sửa"
        Me.btnSua.UseVisualStyleBackColor = True
        '
        'btnXoa
        '
        Me.btnXoa.Location = New System.Drawing.Point(827, 426)
        Me.btnXoa.Name = "btnXoa"
        Me.btnXoa.Size = New System.Drawing.Size(116, 42)
        Me.btnXoa.TabIndex = 4
        Me.btnXoa.Text = "Xóa"
        Me.btnXoa.UseVisualStyleBackColor = True
        '
        'btnNew
        '
        Me.btnNew.Location = New System.Drawing.Point(999, 426)
        Me.btnNew.Name = "btnNew"
        Me.btnNew.Size = New System.Drawing.Size(116, 42)
        Me.btnNew.TabIndex = 4
        Me.btnNew.Text = "New"
        Me.btnNew.UseVisualStyleBackColor = True
        '
        'dgSanPham
        '
        Me.dgSanPham.BackgroundColor = System.Drawing.Color.Beige
        Me.dgSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgSanPham.Location = New System.Drawing.Point(501, 194)
        Me.dgSanPham.Name = "dgSanPham"
        Me.dgSanPham.RowHeadersWidth = 51
        Me.dgSanPham.Size = New System.Drawing.Size(639, 190)
        Me.dgSanPham.TabIndex = 5
        '
        'txt
        '
        Me.txt.AutoSize = True
        Me.txt.Location = New System.Drawing.Point(126, 415)
        Me.txt.Name = "txt"
        Me.txt.Size = New System.Drawing.Size(116, 29)
        Me.txt.TabIndex = 1
        Me.txt.Text = "Số Lượng"
        '
        'slg
        '
        Me.slg.AutoSize = True
        Me.slg.Location = New System.Drawing.Point(144, 356)
        Me.slg.Name = "slg"
        Me.slg.Size = New System.Drawing.Size(98, 29)
        Me.slg.TabIndex = 1
        Me.slg.Text = "Giá Bán"
        '
        'txtHangSX
        '
        Me.txtHangSX.Location = New System.Drawing.Point(248, 302)
        Me.txtHangSX.Name = "txtHangSX"
        Me.txtHangSX.Size = New System.Drawing.Size(220, 34)
        Me.txtHangSX.TabIndex = 2
        '
        'txtSoLuong
        '
        Me.txtSoLuong.Location = New System.Drawing.Point(248, 415)
        Me.txtSoLuong.Name = "txtSoLuong"
        Me.txtSoLuong.Size = New System.Drawing.Size(220, 34)
        Me.txtSoLuong.TabIndex = 2
        '
        'txtGiaBan
        '
        Me.txtGiaBan.Location = New System.Drawing.Point(248, 356)
        Me.txtGiaBan.Name = "txtGiaBan"
        Me.txtGiaBan.Size = New System.Drawing.Size(220, 34)
        Me.txtGiaBan.TabIndex = 2
        '
        'msp
        '
        Me.msp.AutoSize = True
        Me.msp.Location = New System.Drawing.Point(135, 197)
        Me.msp.Name = "msp"
        Me.msp.Size = New System.Drawing.Size(107, 29)
        Me.msp.TabIndex = 1
        Me.msp.Text = "Mã Ô Tô"
        '
        'txtMaSP
        '
        Me.txtMaSP.Location = New System.Drawing.Point(248, 194)
        Me.txtMaSP.Name = "txtMaSP"
        Me.txtMaSP.Size = New System.Drawing.Size(220, 34)
        Me.txtMaSP.TabIndex = 2
        '
        'frmMatHang
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(14.0!, 29.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(1152, 629)
        Me.Controls.Add(Me.btnNew)
        Me.Controls.Add(Me.btnXoa)
        Me.Controls.Add(Me.btnSua)
        Me.Controls.Add(Me.btnThem)
        Me.Controls.Add(Me.txtThongSo)
        Me.Controls.Add(Me.txtGiaBan)
        Me.Controls.Add(Me.txtSoLuong)
        Me.Controls.Add(Me.txtHangSX)
        Me.Controls.Add(Me.txtTenSP)
        Me.Controls.Add(Me.txtMaSP)
        Me.Controls.Add(Me.slg)
        Me.Controls.Add(Me.txt)
        Me.Controls.Add(Me.ms)
        Me.Controls.Add(Me.sa)
        Me.Controls.Add(Me.sp)
        Me.Controls.Add(Me.msp)
        Me.Controls.Add(Me.dgSanPham)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(6)
        Me.Name = "frmMatHang"
        Me.Text = "    "
        CType(Me.dgSanPham, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents sp As Label
    Friend WithEvents sa As Label
    Friend WithEvents ms As Label
    Friend WithEvents txtTenSP As TextBox
    Friend WithEvents txtThongSo As TextBox
    Friend WithEvents btnThem As Button
    Friend WithEvents btnSua As Button
    Friend WithEvents btnXoa As Button
    Friend WithEvents btnNew As Button
    Friend WithEvents dgSanPham As DataGridView
    Friend WithEvents txt As Label
    Friend WithEvents slg As Label
    Friend WithEvents txtHangSX As TextBox
    Friend WithEvents txtSoLuong As TextBox
    Friend WithEvents txtGiaBan As TextBox
    Friend WithEvents msp As Label
    Friend WithEvents txtMaSP As TextBox
End Class
