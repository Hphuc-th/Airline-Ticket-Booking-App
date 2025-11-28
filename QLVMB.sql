
USE MASTER
DROP DATABASE QLVMB
CREATE DATABASE QLVMB
USE QLVMB
GO

CREATE TABLE THAMSO (
	SoSanBayTGToiDa TINYINT NOT NULL,
	TGBayToiThieu TIME NOT NULL,
	TGDungToiThieu TIME NOT NULL,
	TGDungToiDa TIME NOT NULL,
	TGDatVeChamNhat TINYINT NOT NULL,
	TGHuyChamNhat TINYINT NOT NULL,
)

CREATE TABLE NHOMNGUOIDUNG (
	MaNhom CHAR(1) PRIMARY KEY,
	TenNhom NVARCHAR(100) NOT NULL
)

CREATE TABLE NGUOIDUNG (
	MaDangNhap CHAR(15) PRIMARY KEY,
	MatKhau NVARCHAR(255) NOT NULL,
	MaNhom CHAR(1) NOT NULL FOREIGN KEY REFERENCES NHOMNGUOIDUNG(MaNhom),
	TenNguoiDung NVARCHAR(150) NOT NULL,
	DinhDanh VARCHAR(20),
	SoDienThoai VARCHAR(15) NOT NULL,
	Email VARCHAR(255),
	NgaySinh DATETIME2 NOT NULL
)

CREATE TABLE SANBAY (
	MaSanBay CHAR(10) PRIMARY KEY, 
	TenSanBay NVARCHAR(50) NOT NULL,
	DiaChi NVARCHAR(250)
)

CREATE TABLE CHUYENBAY (
	MaChuyenBay CHAR(10) PRIMARY KEY,
	MaSanBayDi CHAR(10) FOREIGN KEY REFERENCES SANBAY(MaSanBay) NOT NULL,
	MaSanBayDen CHAR(10) FOREIGN KEY REFERENCES SANBAY(MaSanBay) NOT NULL,
	NgayGioBay DATETIME2 NOT NULL,
	ThoiGianBay TIME NOT NULL,
	GiaCoBan MONEY NOT NULL
)

CREATE TABLE TRUNGGIAN (
	MaSanBay CHAR(10) REFERENCES SANBAY(MaSanBay) NOT NULL,
	MaChuyenBay CHAR(10) REFERENCES CHUYENBAY(MaChuyenBay) NOT NULL,
	ThoiGianDung TIME	NOT NULL, 
	GhiChu NTEXT,

	PRIMARY KEY (MaSanBay, MaChuyenBay)
)

CREATE TABLE HANGVE (
	MaHangVe CHAR(10) PRIMARY KEY,
	TenHangVe NVARCHAR(50) NOT NULL,
	TiLeGiaVe FLOAT NOT NULL
)

CREATE TABLE CT_HANGVE (
	MaHangVe CHAR(10) FOREIGN KEY REFERENCES HANGVE(MaHangVe),
	MaChuyenBay CHAR(10) FOREIGN KEY REFERENCES CHUYENBAY(MaChuyenBay),
	SoLuong SMALLINT NOT NULL

	PRIMARY KEY (MaHangVe, MaChuyenBay)
)

CREATE TABLE BANVE (
	MaChuyenBay CHAR(10) FOREIGN KEY REFERENCES CHUYENBAY(MaChuyenBay),
	MaHangVe CHAR(10) FOREIGN KEY REFERENCES HANGVE(MaHangVe),
	NgayLap DATETIME2 NOT NULL,
	TenKhachHang NVARCHAR(150) NOT NULL,
	DinhDanh VARCHAR(20) NOT NULL,
	SoDienThoai VARCHAR(15) NOT NULL,
	Email VARCHAR(255) NOT NULL,
	primary key(DinhDanh, MaChuyenBay)
)

CREATE TABLE CT_DATVE (
	MaChiTietDatVe INT IDENTITY(1,1) PRIMARY KEY,
	MaChuyenBay CHAR(10) NOT NULL,
	MaNguoiDat CHAR(15) FOREIGN KEY REFERENCES NGUOIDUNG(MaDangNhap),
	MaHangVe CHAR(10) FOREIGN KEY REFERENCES HANGVE(MaHangVe),
	NgayLap DATETIME2 NOT NULL,
	TinhTrang NVARCHAR(25) NOT NULL,

	CONSTRAINT fk_MaChuyenBay_ctdv 
	FOREIGN KEY (MaChuyenBay)
	REFERENCES CHUYENBAY(MaChuyenBay)
	ON DELETE CASCADE
)

CREATE UNIQUE NONCLUSTERED INDEX idx_MaNguoiDat_when_notnull
ON CT_DATVE(MaNguoiDat, MaChuyenBay)
WHERE MaNguoiDat IS NOT NULL;

CREATE TRIGGER chk_CHUYENBAY
ON CHUYENBAY
FOR UPDATE, DELETE
AS
BEGIN
	IF EXISTS(
		SELECT *
		FROM deleted
		JOIN CT_DATVE ctdv ON ctdv.MaChuyenBay = deleted.MaChuyenBay
	) 
	BEGIN
		PRINT 'ERROR'
		ROLLBACK TRAN
	END
END

INSERT INTO NHOMNGUOIDUNG VALUES ('0', N'Quản trị viên')
INSERT INTO NHOMNGUOIDUNG VALUES ('1', N'Nhân viên')
INSERT INTO NHOMNGUOIDUNG VALUES ('2', N'Khách hàng')



INSERT INTO SANBAY VALUES 
('CXR', N'Sân bay Quốc tế Cam Ranh', N'Khánh Hoà'),
('DAD', N'Sân bay Quốc tế Đà Nẵng', N'Đà Nẵng'),
('HAN', N'Sân bay Quốc tế Nội Bài', N'Hà Nội'),
('HUI', N'Sân bay Quốc tế Phú Bài', N'Huế'),
('PQC', N'Sân bay Quốc tế Phú Quốc', N'Kiên Giang'),
('SGN', N'Sân bay Quốc tế Tân Sơn Nhất', N'Thành phố Hồ Chí Minh'),
('VCL', N'Sân bay Chu Lai', N'Quảng Nam');

INSERT INTO CHUYENBAY (MaChuyenBay, MaSanBayDi, MaSanBayDen, NgayGioBay, ThoiGianBay, GiaCoBan) VALUES
('CB1101', 'CXR', 'HAN', '2024-11-01 08:30:00', '02:30:00', 1500000),
('CB1102', 'DAD', 'SGN', '2024-11-02 10:00:00', '01:45:00', 1300000),
('CB1103', 'HAN', 'PQC', '2024-11-03 12:15:00', '03:00:00', 1700000),
('CB1104', 'SGN', 'DAD', '2024-11-04 14:20:00', '02:00:00', 1400000),
('CB1105', 'PQC', 'CXR', '2024-11-05 09:00:00', '01:15:00', 1200000),
('CB1106', 'HAN', 'HUI', '2024-11-06 16:30:00', '02:20:00', 1600000),
('CB1107', 'HUI', 'SGN', '2024-11-07 18:00:00', '01:50:00', 1350000),
('CB1108', 'DAD', 'CXR', '2024-11-08 07:00:00', '01:40:00', 1250000),
('CB1109', 'SGN', 'HAN', '2024-11-09 19:45:00', '02:10:00', 1450000),
('CB1110', 'HAN', 'DAD', '2024-11-10 06:15:00', '01:55:00', 1300000),
('CB1111', 'CXR', 'PQC', '2024-11-11 17:30:00', '01:10:00', 1150000),
('CB1112', 'PQC', 'SGN', '2024-11-12 20:00:00', '02:05:00', 1400000),
('CB1113', 'HUI', 'HAN', '2024-11-13 11:45:00', '02:35:00', 1600000),
('CB1114', 'SGN', 'HUI', '2024-11-14 13:15:00', '01:30:00', 1350000),
('CB1115', 'HAN', 'CXR', '2024-11-15 09:20:00', '03:00:00', 1500000),
('CB1116', 'CXR', 'SGN', '2024-11-16 14:10:00', '01:45:00', 1250000),
('CB1117', 'DAD', 'HUI', '2024-11-17 12:40:00', '01:15:00', 1150000),
('CB1118', 'HUI', 'DAD', '2024-11-18 19:30:00', '01:20:00', 1200000),
('CB1119', 'SGN', 'PQC', '2024-11-19 10:25:00', '02:25:00', 1450000),
('CB1120', 'PQC', 'HAN', '2024-11-20 16:00:00', '02:55:00', 1650000);

INSERT INTO CHUYENBAY (MaChuyenBay, MaSanBayDi, MaSanBayDen, NgayGioBay, ThoiGianBay, GiaCoBan) VALUES
('CB1201', 'HAN', 'SGN', '2024-12-01 09:30:00', '02:00:00', 1450000),
('CB1202', 'SGN', 'PQC', '2024-12-02 11:45:00', '01:40:00', 1350000),
('CB1203', 'PQC', 'CXR', '2024-12-03 07:30:00', '01:20:00', 1200000),
('CB1204', 'CXR', 'DAD', '2024-12-04 15:45:00', '02:15:00', 1500000),
('CB1205', 'DAD', 'HUI', '2024-12-05 10:10:00', '01:10:00', 1150000),
('CB1206', 'HUI', 'HAN', '2024-12-06 16:20:00', '01:55:00', 1300000),
('CB1207', 'HAN', 'SGN', '2024-12-07 08:40:00', '02:10:00', 1400000),
('CB1208', 'SGN', 'HUI', '2024-12-08 19:15:00', '01:50:00', 1350000),
('CB1209', 'HUI', 'PQC', '2024-12-09 12:30:00', '01:35:00', 1250000),
('CB1210', 'PQC', 'HAN', '2024-12-10 14:50:00', '02:50:00', 1600000),
('CB1211', 'CXR', 'DAD', '2024-12-11 11:00:00', '02:30:00', 1500000),
('CB1212', 'DAD', 'SGN', '2024-12-12 09:45:00', '02:00:00', 1400000),
('CB1213', 'SGN', 'CXR', '2024-12-13 16:30:00', '01:40:00', 1250000),
('CB1214', 'HAN', 'DAD', '2024-12-14 07:10:00', '01:55:00', 1350000),
('CB1215', 'HUI', 'PQC', '2024-12-15 20:30:00', '01:45:00', 1450000),
('CB1216', 'SGN', 'HAN', '2024-12-16 18:25:00', '02:15:00', 1500000),
('CB1217', 'PQC', 'DAD', '2024-12-17 10:15:00', '01:50:00', 1400000),
('CB1218', 'DAD', 'CXR', '2024-12-18 13:45:00', '02:10:00', 1300000),
('CB1219', 'HAN', 'HUI', '2024-12-19 15:20:00', '02:35:00', 1550000),
('CB1220', 'CXR', 'PQC', '2024-12-20 09:30:00', '01:20:00', 1200000);

-- username: admin 
-- password: admin
-- Admin
INSERT INTO NGUOIDUNG VALUES ('admin', 'C7AD44CBAD762A5DA0A452F9E854FDC1E0E7A52A38015F23F3EAB1D80B931DD472634DFAC71CD34EBC35D16AB7FB8A90C81F975113D6C7538DC69DD8DE9077EC', 0, 'Admin', '123456789012', '0123456789', 'admin@admin.com', '2001-01-01')

-- username: staff
-- password: staff
-- Staff
INSERT INTO NGUOIDUNG VALUES ('staff', '9040A19CE8ACEE009516B4EA917066E06A5DEB15F5879C5645BF3E9B7C8877E512BE42BCCDC08B2370194D9427ADCF1855FCE60036FA73F689A281D898FB1A48', 1, 'Staff', '123456789011', '0444444444', 'email@gmail.com', '2002-01-01');

INSERT INTO NGUOIDUNG (MaDangNhap, MatKhau, MaNhom, TenNguoiDung, DinhDanh, SoDienThoai, Email, NgaySinh) VALUES 
('nguyenvana', 'matkhau_nguyenvana', 2, N'Nguyễn Văn A', '123456789100', '0911111111', 'nguyenvana@example.com', '1990-01-01'),
('nguyenvanb', 'matkhau_nguyenvanb', 2, N'Nguyễn Văn B', '123456789101', '0911111112', 'nguyenvanb@example.com', '1991-02-01'),
('tranthic', 'matkhau_tranthic', 2, N'Trần Thị C', '123456789102', '0911111113', 'tranthic@example.com', '1992-03-01'),
('led', 'matkhau_led', 2, N'Lê D', '123456789103', '0911111114', 'led@example.com', '1993-04-01'),
('hoanglong', 'matkhau_hoanglong', 2, N'Hoàng Long', '123456789104', '0911111115', 'hoanglong@example.com', '1994-05-01'),
('phamquyen', 'matkhau_phamquyen', 2, N'Phạm Quyền', '123456789105', '0911111116', 'phamquyen@example.com', '1995-06-01'),
('dangbao', 'matkhau_dangbao', 2, N'Đặng Bảo', '123456789106', '0911111117', 'dangbao@example.com', '1996-07-01'),
('buigiang', 'matkhau_buigiang', 2, N'Bùi Giang', '123456789107', '0911111118', 'buigiang@example.com', '1997-08-01'),
('vuminh', 'matkhau_vuminh', 2, N'Vũ Minh', '123456789108', '0911111119', 'vuminh@example.com', '1998-09-01'),
('hoduc', 'matkhau_hoduc', 2, N'Hồ Đức', '123456789109', '0911111120', 'hoduc@example.com', '1999-10-01'),
('tranhieu', 'matkhau_tranhieu', 2, N'Trần Hiếu', '123456789110', '0911111121', 'tranhieu@example.com', '1990-11-01'),
('lenhat', 'matkhau_lenhat', 2, N'Lê Nhật', '123456789111', '0911111122', 'lenhat@example.com', '1991-12-01'),
('nguyenbao', 'matkhau_nguyenbao', 2, N'Nguyễn Bảo', '123456789112', '0911111123', 'nguyenbao@example.com', '1992-01-01'),
('hoanhan', 'matkhau_hoanhan', 2, N'Hồ Anh', '123456789113', '0911111124', 'hoanhan@example.com', '1993-02-01'),
('doan', 'matkhau_doan', 2, N'Đỗ An', '123456789114', '0911111125', 'doan@example.com', '1994-03-01'),
('tranghi', 'matkhau_tranghi', 2, N'Trần Nghi', '123456789115', '0911111126', 'tranghi@example.com', '1995-04-01'),
('lelan', 'matkhau_lelan', 2, N'Lê Lan', '123456789116', '0911111127', 'lelan@example.com', '1996-05-01'),
('nguyenhoa', 'matkhau_nguyenhoa', 2, N'Nguyễn Hoa', '123456789117', '0911111128', 'nguyenhoa@example.com', '1997-06-01'),
('phuongkhanh', 'matkhau_phuongkhanh', 2, N'Phương Khánh', '123456789118', '0911111129', 'phuongkhanh@example.com', '1998-07-01'),
('tuananh', 'matkhau_tuananh', 2, N'Tuấn Anh', '123456789119', '0911111130', 'tuananh@example.com', '1999-08-01');

INSERT INTO HANGVE VALUES ('HANG1', N'Hạng 1', 1)
INSERT INTO HANGVE VALUES ('HANG2', N'Hạng 2', 1.05)

INSERT INTO THAMSO VALUES (2, '00:30:00', '00:10:00', '00:20:00', 1, 1);

-- Tạo dữ liệu cho bảng CT_HANGVE
INSERT INTO CT_HANGVE (MaHangVe, MaChuyenBay, SoLuong)
SELECT 'HANG1', MaChuyenBay, 80 FROM CHUYENBAY;

INSERT INTO CT_HANGVE (MaHangVe, MaChuyenBay, SoLuong)
SELECT 'HANG2', MaChuyenBay, 40 FROM CHUYENBAY;

-- Kiểm tra dữ liệu sau khi chèn
SELECT * FROM CT_HANGVE;

INSERT INTO CT_DATVE (MaChuyenBay, MaNguoiDat, MaHangVe, NgayLap, TinhTrang)
VALUES
('CB1101', 'nguyenvana', 'HANG1', '2024-11-15 10:00:00', N'Chưa xác nhận'),
('CB1102', 'nguyenvanb', 'HANG2', '2024-11-16 10:00:00', N'Chưa xác nhận'),
('CB1103', 'tranthic', 'HANG1', '2024-11-17 10:00:00', N'Chưa xác nhận'),
('CB1104', 'led', 'HANG2', '2024-11-18 10:00:00', N'Chưa xác nhận'),
('CB1105', 'hoanglong', 'HANG1', '2024-11-19 10:00:00', N'Chưa xác nhận'),
('CB1106', 'phamquyen', 'HANG2', '2024-11-20 10:00:00', N'Chưa xác nhận'),
('CB1107', 'dangbao', 'HANG1', '2024-11-21 10:00:00', N'Chưa xác nhận'),
('CB1108', 'buigiang', 'HANG2', '2024-11-22 10:00:00', N'Chưa xác nhận'),
('CB1109', 'vuminh', 'HANG1', '2024-11-23 10:00:00', N'Chưa xác nhận'),
('CB1110', 'hoduc', 'HANG2', '2024-11-24 10:00:00', N'Chưa xác nhận'),
('CB1111', 'tranhieu', 'HANG1', '2024-11-25 10:00:00', N'Chưa xác nhận'),
('CB1112', 'lenhat', 'HANG2', '2024-11-26 10:00:00', N'Chưa xác nhận'),
('CB1113', 'nguyenbao', 'HANG1', '2024-11-27 10:00:00', N'Chưa xác nhận'),
('CB1114', 'hoanhan', 'HANG2', '2024-11-28 10:00:00', N'Chưa xác nhận'),
('CB1115', 'doan', 'HANG1', '2024-11-29 10:00:00', N'Chưa xác nhận'),
('CB1116', 'tranghi', 'HANG2', '2024-11-30 10:00:00', N'Chưa xác nhận'),
('CB1117', 'lelan', 'HANG1', '2024-12-01 10:00:00', N'Chưa xác nhận'),
('CB1118', 'nguyenhoa', 'HANG2', '2024-12-02 10:00:00', N'Chưa xác nhận'),
('CB1119', 'phuongkhanh', 'HANG1', '2024-12-03 10:00:00', N'Chưa xác nhận'),
('CB1120', 'tuananh', 'HANG2', '2024-12-04 10:00:00', N'Chưa xác nhận');



select * from NGUOIDUNG
select * from SANBAY
select * from CHUYENBAY
select * from HANGVE

-- Tạo dữ liệu cho bảng BANVE
INSERT INTO BANVE (MaChuyenBay, MaHangVe, NgayLap, TenKhachHang, DinhDanh, SoDienThoai, Email)
VALUES 
('CB1101', 'HANG1', '2024-11-15 10:00:00', N'Nguyễn Văn A', 'CC123456', '0912345678', 'nva@example.com'),
('CB1102', 'HANG2', '2024-11-16 10:00:00', N'Trần Thị B', 'CC123457', '0912345679', 'ttb@example.com'),
('CB1103', 'HANG1', '2024-11-17 10:00:00', N'Lê C', 'CC123458', '0912345680', 'lc@example.com'),
('CB1104', 'HANG2', '2024-11-18 10:00:00', N'Phạm D', 'CC123459', '0912345681', 'pd@example.com'),
('CB1105', 'HANG1', '2024-11-19 10:00:00', N'Hoàng E', 'CC123460', '0912345682', 'he@example.com'),
('CB1106', 'HANG2', '2024-11-20 10:00:00', N'Vũ F', 'CC123461', '0912345683', 'vf@example.com'),
('CB1107', 'HANG1', '2024-11-21 10:00:00', N'Hồ G', 'CC123462', '0912345684', 'hg@example.com'),
('CB1108', 'HANG2', '2024-11-22 10:00:00', N'Nguyễn H', 'CC123463', '0912345685', 'nh@example.com'),
('CB1109', 'HANG1', '2024-11-23 10:00:00', N'Lê I', 'CC123464', '0912345686', 'li@example.com'),
('CB1110', 'HANG2', '2024-11-24 10:00:00', N'Phan K', 'CC123465', '0912345687', 'pk@example.com'),
('CB1111', 'HANG1', '2024-11-25 10:00:00', N'Bùi L', 'CC123466', '0912345688', 'bl@example.com'),
('CB1112', 'HANG2', '2024-11-26 10:00:00', N'Trần M', 'CC123467', '0912345689', 'tm@example.com'),
('CB1113', 'HANG1', '2024-11-27 10:00:00', N'Vũ N', 'CC123468', '0912345690', 'vn@example.com'),
('CB1114', 'HANG2', '2024-11-28 10:00:00', N'Hồ O', 'CC123469', '0912345691', 'ho@example.com'),
('CB1115', 'HANG1', '2024-11-29 10:00:00', N'Lê P', 'CC123470', '0912345692', 'lp@example.com'),
('CB1116', 'HANG2', '2024-11-30 10:00:00', N'Nguyễn Q', 'CC123471', '0912345693', 'nq@example.com'),
('CB1117', 'HANG1', '2024-12-01 10:00:00', N'Phạm R', 'CC123472', '0912345694', 'pr@example.com'),
('CB1118', 'HANG2', '2024-12-02 10:00:00', N'Trần S', 'CC123473', '0912345695', 'ts@example.com'),
('CB1119', 'HANG1', '2024-12-03 10:00:00', N'Lê T', 'CC123474', '0912345696', 'lt@example.com'),
('CB1120', 'HANG2', '2024-12-04 10:00:00', N'Hoàng U', 'CC123475', '0912345697', 'hu@example.com');

INSERT INTO CT_DATVE (MaChuyenBay, MaNguoiDat, MaHangVe, NgayLap, TinhTrang)
VALUES
('CB1201', 'nguyenvana', 'HANG1', '2024-12-25 09:00:00', N'Chưa xác nhận'),
('CB1202', 'nguyenvanb', 'HANG2', '2024-12-25 10:30:00', N'Chưa xác nhận'),
('CB1203', 'tranthic', 'HANG1', '2024-12-25 14:00:00', N'Chưa xác nhận'),
('CB1204', 'led', 'HANG2', '2024-12-26 08:00:00', N'Chưa xác nhận'),
('CB1205', 'hoanglong', 'HANG1', '2024-12-26 11:15:00', N'Chưa xác nhận'),
('CB1206', 'phamquyen', 'HANG2', '2024-12-26 15:45:00', N'Chưa xác nhận'),
('CB1207', 'dangbao', 'HANG1', '2024-12-27 07:30:00', N'Chưa xác nhận'),
('CB1208', 'buigiang', 'HANG2', '2024-12-27 10:00:00', N'Chưa xác nhận'),
('CB1209', 'vuminh', 'HANG1', '2024-12-27 13:20:00', N'Chưa xác nhận'),
('CB1210', 'hoduc', 'HANG2', '2024-12-27 16:40:00', N'Chưa xác nhận');

INSERT INTO CHUYENBAY (MaChuyenBay, MaSanBayDi, MaSanBayDen, NgayGioBay, ThoiGianBay, GiaCoBan)
VALUES
('CB1301', 'CXR', 'HAN', '2025-01-01 08:00:00', '02:30:00', 1500000),
('CB1302', 'HAN', 'SGN', '2025-01-02 10:00:00', '02:00:00', 1450000),
('CB1303', 'SGN', 'DAD', '2025-01-03 14:30:00', '01:45:00', 1400000),
('CB1304', 'DAD', 'CXR', '2025-01-04 12:00:00', '02:15:00', 1500000),
('CB1305', 'HAN', 'PQC', '2025-01-05 09:30:00', '03:00:00', 1700000),
('CB1306', 'PQC', 'SGN', '2025-01-06 07:45:00', '02:10:00', 1450000),
('CB1307', 'SGN', 'HUI', '2025-01-07 16:20:00', '01:50:00', 1350000),
('CB1308', 'HUI', 'CXR', '2025-01-08 11:15:00', '01:40:00', 1250000),
('CB1309', 'CXR', 'SGN', '2025-01-09 13:45:00', '02:00:00', 1400000),
('CB1310', 'HAN', 'DAD', '2025-01-10 15:30:00', '01:55:00', 1300000),
('CB1311', 'DAD', 'PQC', '2025-01-11 10:50:00', '02:25:00', 1450000),
('CB1312', 'PQC', 'HAN', '2025-01-12 09:00:00', '02:55:00', 1650000),
('CB1313', 'SGN', 'HAN', '2025-01-13 17:00:00', '02:15:00', 1500000),
('CB1314', 'HUI', 'SGN', '2025-01-14 19:00:00', '01:45:00', 1350000),
('CB1315', 'CXR', 'PQC', '2025-01-15 08:30:00', '01:10:00', 1200000),
('CB1316', 'HAN', 'HUI', '2025-01-16 07:00:00', '02:35:00', 1600000),
('CB1317', 'DAD', 'SGN', '2025-02-01 09:15:00', '02:00:00', 1400000),
('CB1318', 'PQC', 'CXR', '2025-02-02 10:30:00', '01:20:00', 1200000),
('CB1319', 'HUI', 'HAN', '2025-02-03 11:45:00', '02:20:00', 1550000),
('CB1320', 'SGN', 'CXR', '2025-02-04 14:10:00', '01:50:00', 1250000),
('CB1321', 'HAN', 'DAD', '2025-02-05 16:40:00', '01:55:00', 1350000),
('CB1322', 'DAD', 'HUI', '2025-02-06 09:30:00', '01:10:00', 1150000),
('CB1323', 'HUI', 'PQC', '2025-02-07 08:50:00', '01:45:00', 1450000),
('CB1324', 'PQC', 'SGN', '2025-02-08 17:25:00', '02:05:00', 1400000),
('CB1325', 'SGN', 'HAN', '2025-02-09 19:35:00', '02:15:00', 1500000),
('CB1326', 'HAN', 'CXR', '2025-02-10 08:20:00', '03:00:00', 1500000),
('CB1327', 'CXR', 'HUI', '2025-02-11 10:40:00', '01:40:00', 1250000),
('CB1328', 'HUI', 'DAD', '2025-02-12 12:30:00', '01:20:00', 1200000),
('CB1329', 'DAD', 'SGN', '2025-02-13 15:00:00', '02:00:00', 1400000),
('CB1330', 'SGN', 'PQC', '2025-02-14 16:50:00', '02:25:00', 1450000);

INSERT INTO HANGVE (MaHangVe, TenHangVe, TiLeGiaVe)
VALUES
('HANG1', N'Hạng 1', 1.0),
('HANG2', N'Hạng 2', 1.05),
('HANG3', N'Hạng 3', 0.9);

-- Thêm hạng vé 1 với số lượng 80 ghế cho mỗi chuyến bay
INSERT INTO CT_HANGVE (MaHangVe, MaChuyenBay, SoLuong)
SELECT 'HANG1', MaChuyenBay, 80
FROM CHUYENBAY
WHERE MaChuyenBay LIKE 'CB13%';

-- Thêm hạng vé 2 với số lượng 40 ghế cho mỗi chuyến bay
INSERT INTO CT_HANGVE (MaHangVe, MaChuyenBay, SoLuong)
SELECT 'HANG2', MaChuyenBay, 40
FROM CHUYENBAY
WHERE MaChuyenBay LIKE 'CB13%';

