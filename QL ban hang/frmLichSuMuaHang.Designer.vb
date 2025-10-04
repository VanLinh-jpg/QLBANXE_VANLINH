<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLichSuMuaHang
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
        Me.dgLichSu = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnTimKiem = New System.Windows.Forms.Button()
        Me.txtHoTen = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.dtpNgayThang = New System.Windows.Forms.DateTimePicker()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnDong = New System.Windows.Forms.Button()
        CType(Me.dgLichSu, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'dgLichSu
        '
        Me.dgLichSu.BackgroundColor = System.Drawing.Color.LemonChiffon
        Me.dgLichSu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgLichSu.Location = New System.Drawing.Point(83, 70)
        Me.dgLichSu.Margin = New System.Windows.Forms.Padding(2)
        Me.dgLichSu.Name = "dgLichSu"
        Me.dgLichSu.RowHeadersWidth = 82
        Me.dgLichSu.Size = New System.Drawing.Size(1061, 176)
        Me.dgLichSu.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 22.125!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(405, 18)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(380, 50)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "LỊCH SỬ MUA HÀNG"
        '
        'btnTimKiem
        '
        Me.btnTimKiem.Font = New System.Drawing.Font("Segoe UI", 13.875!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTimKiem.Location = New System.Drawing.Point(451, 381)
        Me.btnTimKiem.Margin = New System.Windows.Forms.Padding(2)
        Me.btnTimKiem.Name = "btnTimKiem"
        Me.btnTimKiem.Size = New System.Drawing.Size(139, 46)
        Me.btnTimKiem.TabIndex = 2
        Me.btnTimKiem.Text = "Tìm kiếm"
        Me.btnTimKiem.UseVisualStyleBackColor = True
        '
        'txtHoTen
        '
        Me.txtHoTen.Font = New System.Drawing.Font("Segoe UI", 13.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHoTen.Location = New System.Drawing.Point(817, 300)
        Me.txtHoTen.Margin = New System.Windows.Forms.Padding(2)
        Me.txtHoTen.Name = "txtHoTen"
        Me.txtHoTen.Size = New System.Drawing.Size(290, 38)
        Me.txtHoTen.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 13.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(77, 301)
        Me.Label2.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(151, 32)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Ngày Tháng "
        '
        'dtpNgayThang
        '
        Me.dtpNgayThang.Font = New System.Drawing.Font("Segoe UI", 13.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpNgayThang.Location = New System.Drawing.Point(242, 298)
        Me.dtpNgayThang.Margin = New System.Windows.Forms.Padding(2)
        Me.dtpNgayThang.Name = "dtpNgayThang"
        Me.dtpNgayThang.Size = New System.Drawing.Size(360, 38)
        Me.dtpNgayThang.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 13.875!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(712, 301)
        Me.Label3.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(87, 32)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Họ tên"
        '
        'btnDong
        '
        Me.btnDong.Font = New System.Drawing.Font("Segoe UI", 13.875!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDong.Location = New System.Drawing.Point(619, 381)
        Me.btnDong.Margin = New System.Windows.Forms.Padding(2)
        Me.btnDong.Name = "btnDong"
        Me.btnDong.Size = New System.Drawing.Size(139, 46)
        Me.btnDong.TabIndex = 2
        Me.btnDong.Text = "Đóng"
        Me.btnDong.UseVisualStyleBackColor = True
        '
        'frmLichSuMuaHang
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1186, 459)
        Me.Controls.Add(Me.dtpNgayThang)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtHoTen)
        Me.Controls.Add(Me.btnDong)
        Me.Controls.Add(Me.btnTimKiem)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.dgLichSu)
        Me.Margin = New System.Windows.Forms.Padding(2)
        Me.Name = "frmLichSuMuaHang"
        Me.Text = "LichSuMuaHang"
        CType(Me.dgLichSu, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents dgLichSu As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents btnTimKiem As Button
    Friend WithEvents txtHoTen As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents dtpNgayThang As DateTimePicker
    Friend WithEvents Label3 As Label
    Friend WithEvents btnDong As Button
End Class
