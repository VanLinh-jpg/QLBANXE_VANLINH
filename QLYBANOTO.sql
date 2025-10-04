CREATE TABLE Oto(
    MaOto INT IDENTITY(1,1) PRIMARY KEY,
    TenOto NVARCHAR(100) NOT NULL,
    HangSx NVARCHAR(50) NOT NULL,
    GiaBan DECIMAL(18,2) NOT NULL,
    SoLuongTon INT NOT NULL,
    ThongSoKyThuat NVARCHAR(MAX) NOT NULL
);

CREATE TABLE KhachHang(
    MaKH INT IDENTITY(1,1) PRIMARY KEY,
    TenKH NVARCHAR(100) NOT NULL,
    SoDT VARCHAR(20) NOT NULL,
    DiaChi NVARCHAR(200) NOT NULL
);

CREATE TABLE NhanVien(
    MaNV INT IDENTITY(1,1) PRIMARY KEY,
    TenNV NVARCHAR(100) NOT NULL,
    ChucVu NVARCHAR(50) NOT NULL,
    SoDT VARCHAR(20) NOT NULL,
    DiaChi NVARCHAR(200) NOT NULL
);

CREATE TABLE HoaDon(
    MaHD INT IDENTITY(1,1) PRIMARY KEY,
    NgayLap DATETIME NOT NULL,
    MaKH INT,
    MaNV INT,
    TongTien DECIMAL(18,2) NOT NULL,
    FOREIGN KEY(MaKH) REFERENCES KhachHang(MaKH),
    FOREIGN KEY(MaNV) REFERENCES NhanVien(MaNV)
);

CREATE TABLE ChiTietHoaDon(
    MaHD INT,
    MaOto INT,
    SoLuong INT NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL,
    FOREIGN KEY(MaHD) REFERENCES HoaDon(MaHD),
    FOREIGN KEY(MaOto) REFERENCES Oto(MaOto)
);

INSERT INTO Oto (TenOto, HangSX, GiaBan, SoLuongTon, ThongSoKyThuat) VALUES
(N'Toyota Vios', N'Toyota', 500000000, 10, N'Động cơ 1.5L, số tự động, 5 chỗ'),
(N'Vinfast Lux A2.0', N'Vinfast', 900000000, 5, N'Động cơ 2.0L, số tự động, 5 chỗ'),
(N'Mercedes C200', N'Mercedes', 1500000000, 3, N'Động cơ 1.5L Turbo, số tự động, 5 chỗ'),
(N'BMW X5', N'BMW', 4200000000, 2, N'Động cơ 3.0L, số tự động, SUV 7 chỗ'),
(N'Kia Morning', N'Kia', 380000000, 15, N'Động cơ 1.25L, số sàn, 5 chỗ'),
(N'Ferrari 488 GTB', N'Ferrari', 17000000000, 2, N'Động cơ V8 3.9L Twin-Turbo, 670 mã lực, 2 chỗ'),
(N'Lamborghini Aventador S', N'Lamborghini', 20000000000, 1, N'Động cơ V12 6.5L, 730 mã lực, 2 chỗ'),
(N'Rolls-Royce Phantom VIII', N'Rolls-Royce', 46000000000, 1, N'Động cơ V12 6.75L Twin-Turbo, 563 mã lực, siêu sang 4 chỗ'),
(N'Bugatti Chiron', N'Bugatti', 65000000000, 1, N'Động cơ W16 8.0L Quad-Turbo, 1500 mã lực, tốc độ tối đa 420 km/h'),
(N'McLaren 720S', N'McLaren', 15000000000, 2, N'Động cơ V8 4.0L Twin-Turbo, 710 mã lực, 2 chỗ');

INSERT INTO KhachHang (TenKH, SoDT, DiaChi) VALUES
(N'Lê Hồng Sơn', '0901234567', N'Ninh Bình'),
(N'Nguyễn Văn Linh', '0912345678', N'Hà Nội'),
(N'Lò Văn Du', '0923456789', N'Đà Nẵng'),
(N'Hoàng Văn Dương', '0934567890', N'Hải Phòng'),
(N'Lê Minh Sơn', '0945678901', N'Cần Thơ');
INSERT INTO KhachHang (TenKH, SoDT, DiaChi) VALUES
(N'Lê Văn Xơn', '0934567890', N'Hải Phòng'),
(N'Nguyễn Thi Linh Anh', '0945678901', N'Cần Thơ');


INSERT INTO NhanVien (TenNV, ChucVu, SoDT, DiaChi) VALUES
(N'Nguyễn Văn Linh', N'Nhân viên bán hàng', '0961234567', N'Hà Nội'),
(N'Nguyễn Thị Kim Anh', N'Kế toán', '0972345678', N'Hồ Chí Minh'),
(N'Phạm Văn Minh', N'Trưởng phòng kinh doanh', '0983456789', N'Đà Nẵng'),
(N'Trần Thị Lan', N'Tư vấn bán hàng', '0994567890', N'Hải Phòng'),
(N'Hoàng Văn Phúc', N'Quản lý', '0955678901', N'Cần Thơ');

INSERT INTO HoaDon (NgayLap, MaKH, MaNV, TongTien) VALUES
('2025-09-20', 1, 1, 500000000),
('2025-09-21', 2, 2, 900000000),
('2025-09-22', 3, 3, 1500000000),
('2025-09-23', 4, 4, 380000000),
('2025-09-24', 5, 5, 4200000000),
('2025-09-25', 1, 2, 17000000000),
('2025-09-26', 2, 3, 20000000000),
('2025-09-27', 3, 4, 46000000000),
('2025-09-28', 4, 5, 65000000000),
('2025-09-29', 5, 1, 15000000000);

INSERT INTO ChiTietHoaDon (MaHD, MaOto, SoLuong, DonGia) VALUES
(1, 1, 1, 500000000),
(2, 2, 1, 900000000),
(3, 3, 1, 1500000000),
(4, 5, 1, 380000000),
(5, 4, 1, 4200000000),
(6, 6, 1, 17000000000),
(7, 7, 1, 20000000000),
(8, 8, 1, 46000000000),
(9, 9, 1, 65000000000),
(10, 10, 1, 15000000000);


CREATE TABLE NguoiDung (
    ID INT IDENTITY PRIMARY KEY,
    
    TenDangNhap NVARCHAR(50) NOT NULL,
    SDT VARCHAR(15),
    MatKhau NVARCHAR(50) NOT NULL
);
INSERT INTO NguoiDung (TenDangNhap, SDT, MatKhau) VALUES
(N'admin', '092352352351', N'123456'),
(N'linh1', '0900345402', N'abc123'),
(N'lịnh2', '03453303', N'pass456'),
(N'nhanvien', '093453454', N'123'),
(N'hongson', '09343405', N'123');
INSERT INTO HoaDon (NgayLap, MaKH, MaNV, TongTien) VALUES
('2025-09-20', 1, 3, 750000000),
('2025-09-20', 2, 4, 1250000000),
('2025-09-20', 3, 5, 3300000000),
('2025-09-20', 4, 1, 2100000000),
('2025-09-20', 5, 2, 8900000000);


INSERT INTO ChiTietHoaDon (MaHD, MaOto, SoLuong, DonGia) VALUES
(11, 2, 1, 750000000),
(12, 3, 1, 1250000000),
(13, 4, 1, 3300000000),
(14, 5, 1, 2100000000),
(15, 6, 1, 8900000000);
