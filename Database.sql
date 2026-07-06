-- =============================================
-- Database: WebCuaNen (Website bán vật liệu xây dựng)
-- SQL Server - Chạy trong SSMS
-- =============================================

IF DB_ID('WebCuaNen') IS NOT NULL
BEGIN
    ALTER DATABASE WebCuaNen SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE WebCuaNen;
END
GO

CREATE DATABASE WebCuaNen;
GO

USE WebCuaNen;
GO

-- =============================================
-- 1. Bảng Loại sản phẩm
-- =============================================
CREATE TABLE LoaiSP (
    MaLoai INT IDENTITY(1,1) PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(500) NULL
);
GO

-- =============================================
-- 2. Bảng Sản phẩm
-- =============================================
CREATE TABLE SanPham (
    MaSP INT IDENTITY(1,1) PRIMARY KEY,
    TenSP NVARCHAR(200) NOT NULL,
    MaLoai INT NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL DEFAULT 0,
    DonVi NVARCHAR(50) NULL,
    SoLuong INT NOT NULL DEFAULT 0,
    MoTa NVARCHAR(1000) NULL,
    HinhAnh NVARCHAR(255) NULL,
    NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
    NoiBat BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_SanPham_LoaiSP FOREIGN KEY (MaLoai) REFERENCES LoaiSP(MaLoai)
);
GO

-- =============================================
-- 3. Bảng Khách hàng
-- =============================================
CREATE TABLE KhachHang (
    MaKH INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
    MatKhau NVARCHAR(100) NOT NULL,
    HoTen NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NULL,
    SDT NVARCHAR(20) NULL,
    DiaChi NVARCHAR(255) NULL,
    NgayDangKy DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- =============================================
-- 4. Bảng Admin (quản trị viên)
-- =============================================
CREATE TABLE Admin (
    MaAdmin INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
    MatKhau NVARCHAR(100) NOT NULL,
    HoTen NVARCHAR(100) NOT NULL
);
GO

-- =============================================
-- 5. Bảng Đơn hàng
-- =============================================
CREATE TABLE DonHang (
    MaDH INT IDENTITY(1,1) PRIMARY KEY,
    MaKH INT NOT NULL,
    NgayDat DATETIME NOT NULL DEFAULT GETDATE(),
    HoTenNhan NVARCHAR(100) NOT NULL,
    SDTNhan NVARCHAR(20) NOT NULL,
    DiaChiGiao NVARCHAR(255) NOT NULL,
    GhiChu NVARCHAR(500) NULL,
    TongTien DECIMAL(18,2) NOT NULL DEFAULT 0,
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'Chờ thanh toán',
    -- Chờ thanh toán / Chờ xử lý / Đã xác nhận / Đang giao / Hoàn thành / Đã hủy
    AnhBill NVARCHAR(300) NULL,
    CONSTRAINT FK_DonHang_KhachHang FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);
GO

-- =============================================
-- 6. Bảng Chi tiết đơn hàng
-- =============================================
CREATE TABLE ChiTietDonHang (
    MaDH INT NOT NULL,
    MaSP INT NOT NULL,
    SoLuong INT NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL,
    CONSTRAINT PK_ChiTietDonHang PRIMARY KEY (MaDH, MaSP),
    CONSTRAINT FK_CTDH_DonHang FOREIGN KEY (MaDH) REFERENCES DonHang(MaDH) ON DELETE CASCADE,
    CONSTRAINT FK_CTDH_SanPham FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);
GO

-- =============================================
-- 7. Bảng Menu (menu điều hướng navbar)
-- =============================================
CREATE TABLE Menu (
    MaMenu INT IDENTITY(1,1) PRIMARY KEY,
    TenMenu NVARCHAR(100) NOT NULL,
    Url NVARCHAR(300) NOT NULL,
    ThuTu INT NOT NULL DEFAULT 0,
    HienThi BIT NOT NULL DEFAULT 1
);
GO

-- =============================================
-- DỮ LIỆU MẪU
-- =============================================

-- Loại sản phẩm
INSERT INTO LoaiSP (TenLoai, MoTa) VALUES
(N'Xi măng', N'Các loại xi măng xây dựng'),
(N'Gạch xây', N'Gạch nung, gạch không nung, gạch ốp lát'),
(N'Sắt thép', N'Sắt thép xây dựng các loại'),
(N'Cát - Đá', N'Cát vàng, cát đen, đá 1x2, đá 4x6'),
(N'Sơn', N'Sơn nội thất, ngoại thất, sơn lót'),
(N'Vật tư điện nước', N'Ống nước, dây điện, phụ kiện');
GO

-- Sản phẩm
INSERT INTO SanPham (TenSP, MaLoai, DonGia, DonVi, SoLuong, MoTa, HinhAnh, NoiBat) VALUES
(N'Xi măng Hà Tiên PCB40', 1, 95000, N'Bao 50kg', 500, N'Xi măng Portland hỗn hợp chất lượng cao', N'ximang-hatien.jpg', 1),
(N'Xi măng Nghi Sơn PCB40', 1, 92000, N'Bao 50kg', 300, N'Xi măng Nghi Sơn phù hợp mọi công trình', N'ximang-nghison.jpg', 1),
(N'Xi măng Bỉm Sơn PCB30', 1, 88000, N'Bao 50kg', 400, N'Xi măng dùng cho công trình dân dụng', N'ximang-bimson.jpg', 0),

(N'Gạch ống 4 lỗ Tuynen', 2, 1500, N'Viên', 10000, N'Gạch nung 4 lỗ tiêu chuẩn', N'gach-ong.jpg', 1),
(N'Gạch đặc Tuynen', 2, 1800, N'Viên', 8000, N'Gạch đặc chịu lực cao', N'gach-dac.jpg', 0),
(N'Gạch không nung', 2, 2200, N'Viên', 5000, N'Gạch bê tông không nung thân thiện môi trường', N'gach-khongnung.jpg', 1),

(N'Thép Hòa Phát phi 6', 3, 15000, N'Kg', 2000, N'Thép cuộn Hòa Phát D6mm', N'thep-hoaphat-6.jpg', 1),
(N'Thép Hòa Phát phi 10', 3, 15500, N'Kg', 1500, N'Thép cây Hòa Phát D10mm', N'thep-hoaphat-10.jpg', 1),
(N'Thép Việt Nhật phi 8', 3, 15200, N'Kg', 1800, N'Thép Việt Nhật D8mm chất lượng cao', N'thep-vietnhat-8.jpg', 0),

(N'Cát vàng xây dựng', 4, 380000, N'M3', 200, N'Cát vàng sạch dùng để xây', N'cat-vang.jpg', 0),
(N'Cát đen san lấp', 4, 180000, N'M3', 300, N'Cát đen san lấp mặt bằng', N'cat-den.jpg', 0),
(N'Đá 1x2', 4, 320000, N'M3', 150, N'Đá 1x2 đổ bê tông', N'da-1x2.jpg', 1),

(N'Sơn Dulux ngoại thất', 5, 850000, N'Thùng 5L', 100, N'Sơn Dulux ngoại thất chống thấm', N'son-dulux-ngoai.jpg', 1),
(N'Sơn Jotun nội thất', 5, 780000, N'Thùng 5L', 120, N'Sơn Jotun nội thất bền màu', N'son-jotun-noi.jpg', 1),
(N'Sơn lót Nippon', 5, 620000, N'Thùng 5L', 80, N'Sơn lót chống kiềm Nippon', N'son-nippon-lot.jpg', 0),

(N'Ống nhựa PVC phi 21', 6, 25000, N'Cây 4m', 500, N'Ống nhựa PVC Tiền Phong', N'ong-pvc-21.jpg', 0),
(N'Dây điện Cadivi 2x1.5', 6, 12000, N'Mét', 1000, N'Dây điện đôi Cadivi CV 2x1.5', N'day-cadivi.jpg', 1);
GO

-- Admin mặc định (username: admin / password: admin123)
INSERT INTO Admin (TenDangNhap, MatKhau, HoTen) VALUES
(N'admin', N'admin123', N'Quản trị viên');
GO

-- Menu điều hướng mẫu
INSERT INTO Menu (TenMenu, Url, ThuTu, HienThi) VALUES
(N'Trang chủ',   N'/',                       1, 1),
(N'Giới thiệu',  N'/User/Home/GioiThieu',    2, 1),
(N'Liên hệ',     N'/User/Home/LienHe',       3, 1);
GO

-- Khách hàng mẫu (username: user1 / password: 123456)
INSERT INTO KhachHang (TenDangNhap, MatKhau, HoTen, Email, SDT, DiaChi) VALUES
(N'user1', N'123456', N'Nguyễn Văn A', N'nguyenvana@gmail.com', N'0912345678', N'123 Nguyễn Trãi, Q.1, TP.HCM');
GO

PRINT N'>> Database WebCuaNen đã được tạo thành công!';
PRINT N'>> Tài khoản Admin: admin / admin123';
PRINT N'>> Tài khoản User mẫu: user1 / 123456';
GO
