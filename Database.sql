-- ============================================================
-- Database: webcuanen
-- MySQL 8+ / MariaDB 10.4+ - có thể Import trực tiếp bằng phpMyAdmin
-- LƯU Ý: script khởi tạo lại các bảng và dữ liệu mẫu.
-- ============================================================

CREATE DATABASE IF NOT EXISTS webcuanen
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE webcuanen;

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;
DROP TABLE IF EXISTS ChiTietDonHang;
DROP TABLE IF EXISTS DonHang;
DROP TABLE IF EXISTS Menu;
DROP TABLE IF EXISTS Admin;
DROP TABLE IF EXISTS KhachHang;
DROP TABLE IF EXISTS SanPham;
DROP TABLE IF EXISTS LoaiSP;
SET FOREIGN_KEY_CHECKS = 1;

CREATE TABLE LoaiSP (
    MaLoai INT NOT NULL AUTO_INCREMENT,
    TenLoai VARCHAR(100) NOT NULL,
    MoTa VARCHAR(500) NULL,
    PRIMARY KEY (MaLoai)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE SanPham (
    MaSP INT NOT NULL AUTO_INCREMENT,
    TenSP VARCHAR(200) NOT NULL,
    MaLoai INT NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL DEFAULT 0,
    DonVi VARCHAR(50) NULL,
    SoLuong INT NOT NULL DEFAULT 0,
    MoTa VARCHAR(1000) NULL,
    HinhAnh VARCHAR(255) NULL,
    NgayTao DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    NoiBat TINYINT(1) NOT NULL DEFAULT 0,
    PRIMARY KEY (MaSP),
    CONSTRAINT FK_SanPham_LoaiSP
      FOREIGN KEY (MaLoai) REFERENCES LoaiSP(MaLoai)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE KhachHang (
    MaKH INT NOT NULL AUTO_INCREMENT,
    TenDangNhap VARCHAR(50) NOT NULL,
    MatKhau VARCHAR(100) NOT NULL,
    HoTen VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NULL,
    SDT VARCHAR(20) NULL,
    DiaChi VARCHAR(255) NULL,
    NgayDangKy DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (MaKH),
    UNIQUE KEY UQ_KhachHang_TenDangNhap (TenDangNhap)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE Admin (
    MaAdmin INT NOT NULL AUTO_INCREMENT,
    TenDangNhap VARCHAR(50) NOT NULL,
    MatKhau VARCHAR(100) NOT NULL,
    HoTen VARCHAR(100) NOT NULL,
    PRIMARY KEY (MaAdmin),
    UNIQUE KEY UQ_Admin_TenDangNhap (TenDangNhap)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE DonHang (
    MaDH INT NOT NULL AUTO_INCREMENT,
    MaKH INT NOT NULL,
    NgayDat DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    HoTenNhan VARCHAR(100) NOT NULL,
    SDTNhan VARCHAR(20) NOT NULL,
    DiaChiGiao VARCHAR(255) NOT NULL,
    GhiChu VARCHAR(500) NULL,
    TongTien DECIMAL(18,2) NOT NULL DEFAULT 0,
    TrangThai VARCHAR(30) NOT NULL DEFAULT 'Chờ thanh toán',
    AnhBill VARCHAR(300) NULL,
    PRIMARY KEY (MaDH),
    KEY IX_DonHang_MaKH (MaKH),
    KEY IX_DonHang_TrangThai (TrangThai),
    CONSTRAINT FK_DonHang_KhachHang
      FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE ChiTietDonHang (
    MaDH INT NOT NULL,
    MaSP INT NOT NULL,
    SoLuong INT NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL,
    PRIMARY KEY (MaDH, MaSP),
    CONSTRAINT FK_CTDH_DonHang
      FOREIGN KEY (MaDH) REFERENCES DonHang(MaDH) ON DELETE CASCADE,
    CONSTRAINT FK_CTDH_SanPham
      FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE Menu (
    MaMenu INT NOT NULL AUTO_INCREMENT,
    TenMenu VARCHAR(100) NOT NULL,
    Url VARCHAR(300) NOT NULL,
    ThuTu INT NOT NULL DEFAULT 0,
    HienThi TINYINT(1) NOT NULL DEFAULT 1,
    PRIMARY KEY (MaMenu)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

INSERT INTO LoaiSP (TenLoai, MoTa) VALUES
('Xi măng', 'Các loại xi măng xây dựng'),
('Gạch xây', 'Gạch nung, gạch không nung, gạch ốp lát'),
('Sắt thép', 'Sắt thép xây dựng các loại'),
('Cát - Đá', 'Cát vàng, cát đen, đá 1x2, đá 4x6'),
('Sơn', 'Sơn nội thất, ngoại thất, sơn lót'),
('Vật tư điện nước', 'Ống nước, dây điện, phụ kiện');

INSERT INTO SanPham (TenSP, MaLoai, DonGia, DonVi, SoLuong, MoTa, HinhAnh, NoiBat) VALUES
('Xi măng Hà Tiên PCB40', 1, 95000, 'Bao 50kg', 500, 'Xi măng Portland hỗn hợp chất lượng cao', 'ximang-hatien.jpg', 1),
('Xi măng Nghi Sơn PCB40', 1, 92000, 'Bao 50kg', 300, 'Xi măng Nghi Sơn phù hợp mọi công trình', 'ximang-nghison.jpg', 1),
('Xi măng Bỉm Sơn PCB30', 1, 88000, 'Bao 50kg', 400, 'Xi măng dùng cho công trình dân dụng', 'ximang-bimson.jpg', 0),
('Gạch ống 4 lỗ Tuynen', 2, 1500, 'Viên', 10000, 'Gạch nung 4 lỗ tiêu chuẩn', 'gach-ong.jpg', 1),
('Gạch đặc Tuynen', 2, 1800, 'Viên', 8000, 'Gạch đặc chịu lực cao', 'gach-dac.jpg', 0),
('Gạch không nung', 2, 2200, 'Viên', 5000, 'Gạch bê tông không nung thân thiện môi trường', 'gach-khongnung.jpg', 1),
('Thép Hòa Phát phi 6', 3, 15000, 'Kg', 2000, 'Thép cuộn Hòa Phát D6mm', 'thep-hoaphat-6.jpg', 1),
('Thép Hòa Phát phi 10', 3, 15500, 'Kg', 1500, 'Thép cây Hòa Phát D10mm', 'thep-hoaphat-10.jpg', 1),
('Thép Việt Nhật phi 8', 3, 15200, 'Kg', 1800, 'Thép Việt Nhật D8mm chất lượng cao', 'thep-vietnhat-8.jpg', 0),
('Cát vàng xây dựng', 4, 380000, 'M3', 200, 'Cát vàng sạch dùng để xây', 'cat-vang.jpg', 0),
('Cát đen san lấp', 4, 180000, 'M3', 300, 'Cát đen san lấp mặt bằng', 'cat-den.jpg', 0),
('Đá 1x2', 4, 320000, 'M3', 150, 'Đá 1x2 đổ bê tông', 'da-1x2.jpg', 1),
('Sơn Dulux ngoại thất', 5, 850000, 'Thùng 5L', 100, 'Sơn Dulux ngoại thất chống thấm', 'son-dulux-ngoai.jpg', 1),
('Sơn Jotun nội thất', 5, 780000, 'Thùng 5L', 120, 'Sơn Jotun nội thất bền màu', 'son-jotun-noi.jpg', 1),
('Sơn lót Nippon', 5, 620000, 'Thùng 5L', 80, 'Sơn lót chống kiềm Nippon', 'son-nippon-lot.jpg', 0),
('Ống nhựa PVC phi 21', 6, 25000, 'Cây 4m', 500, 'Ống nhựa PVC Tiền Phong', 'ong-pvc-21.jpg', 0),
('Dây điện Cadivi 2x1.5', 6, 12000, 'Mét', 1000, 'Dây điện đôi Cadivi CV 2x1.5', 'day-cadivi.jpg', 1);

-- Tài khoản mẫu (chỉ phục vụ bài tập/demo)
INSERT INTO Admin (TenDangNhap, MatKhau, HoTen)
VALUES ('admin', 'admin123', 'Quản trị viên');

INSERT INTO Menu (TenMenu, Url, ThuTu, HienThi) VALUES
('Trang chủ', '/', 1, 1),
('Giới thiệu', '/User/Home/GioiThieu', 2, 1),
('Liên hệ', '/User/Home/LienHe', 3, 1);

INSERT INTO KhachHang (TenDangNhap, MatKhau, HoTen, Email, SDT, DiaChi)
VALUES ('user1', '123456', 'Nguyễn Văn A', 'nguyenvana@gmail.com', '0912345678', '123 Nguyễn Trãi, Q.1, TP.HCM');

-- Admin: admin / admin123
-- User:  user1 / 123456
