-- =============================================
-- Database: QLGYM_DB (IRONFIT GYM)
-- =============================================
IF DB_ID('QLGYM_DB') IS NULL
BEGIN
    CREATE DATABASE QLGYM_DB;
END
GO

USE QLGYM_DB;
GO

-- 1. Bảng Tài khoản & Nhân viên
IF OBJECT_ID('dbo.TaiKhoan', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaiKhoan (
        MaNV NVARCHAR(20) PRIMARY KEY,
        HoTen NVARCHAR(100) NOT NULL,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(255) NOT NULL,
        VaiTro NVARCHAR(50) NOT NULL,
        SDT NVARCHAR(20) NULL,
        CaLam NVARCHAR(100) NULL,
        TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Đang hoạt động'
    );
END
GO

-- 2. Bảng Gói tập
IF OBJECT_ID('dbo.GoiTap', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.GoiTap (
        MaGoi NVARCHAR(20) PRIMARY KEY,
        TenGoi NVARCHAR(100) NOT NULL,
        ThoiHanNgay INT NOT NULL,
        Gia DECIMAL(18,0) NOT NULL,
        QuyenLoi NVARCHAR(300) NULL,
        TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Đang mở bán'
    );
END
GO

-- 3. Bảng Hội viên
IF OBJECT_ID('dbo.HoiVien', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.HoiVien (
        MaHV NVARCHAR(20) PRIMARY KEY,
        HoTen NVARCHAR(100) NOT NULL,
        GioiTinh NVARCHAR(10) NOT NULL,
        NgaySinh DATE NULL,
        SDT NVARCHAR(20) NOT NULL,
        Email NVARCHAR(100) NULL,
        DiaChi NVARCHAR(200) NULL,
        MaGoi NVARCHAR(20) NULL FOREIGN KEY REFERENCES dbo.GoiTap(MaGoi),
        NgayBatDau DATE NULL,
        NgayHetHan DATE NULL,
        TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Đang tập',
        GhiChu NVARCHAR(300) NULL
    );
END
GO

-- 4. Bảng Huấn luyện viên (PT)
IF OBJECT_ID('dbo.HuanLuyenVien', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.HuanLuyenVien (
        MaPT NVARCHAR(20) PRIMARY KEY,
        HoTen NVARCHAR(100) NOT NULL,
        SDT NVARCHAR(20) NOT NULL,
        ChuyenMon NVARCHAR(100) NOT NULL,
        KinhNghiem NVARCHAR(50) NULL,
        SoHocVien INT NOT NULL DEFAULT 0,
        TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Đang làm việc'
    );
END
GO

-- 5. Bảng Thiết bị & Cơ sở vật chất
IF OBJECT_ID('dbo.ThietBi', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ThietBi (
        MaTB NVARCHAR(20) PRIMARY KEY,
        TenTB NVARCHAR(150) NOT NULL,
        Loai NVARCHAR(50) NOT NULL,
        KhuVuc NVARCHAR(100) NOT NULL,
        NgayNhap DATE NOT NULL,
        HanBaoTri DATE NOT NULL,
        TinhTrang NVARCHAR(50) NOT NULL DEFAULT N'Hoạt động tốt'
    );
END
GO

-- 6. Bảng Hóa đơn & Thanh toán
IF OBJECT_ID('dbo.HoaDon', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.HoaDon (
        MaHD NVARCHAR(30) PRIMARY KEY,
        MaHV NVARCHAR(20) NOT NULL FOREIGN KEY REFERENCES dbo.HoiVien(MaHV),
        NoiDung NVARCHAR(200) NOT NULL,
        TongTien DECIMAL(18,0) NOT NULL,
        PhuongThuc NVARCHAR(50) NOT NULL,
        NgayLap DATE NOT NULL,
        NguoiLap NVARCHAR(100) NOT NULL,
        TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Đã thanh toán'
    );
END
GO

-- 7. Bảng Điểm danh / Check-in
IF OBJECT_ID('dbo.DiemDanh', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DiemDanh (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        MaHV NVARCHAR(20) NOT NULL FOREIGN KEY REFERENCES dbo.HoiVien(MaHV),
        ThoiGian DATETIME NOT NULL DEFAULT GETDATE(),
        TrangThai NVARCHAR(50) NOT NULL DEFAULT N'Hợp lệ'
    );
END
GO

-- =============================================
-- SEED DATA (Mật khẩu mặc định: 123456 -> SHA256)
-- =============================================
IF NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan)
BEGIN
    INSERT INTO dbo.TaiKhoan (MaNV, HoTen, Username, PasswordHash, VaiTro, SDT, CaLam, TrangThai) VALUES
    ('NV01', N'Thái Trần Minh Hùng', 'admin', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Admin', '0909000111', N'Toàn thời gian', N'Đang hoạt động'),
    ('NV02', N'Nguyễn Ngọc Mai', 'letan_mai', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Lễ tân', '0912000222', N'Ca sáng (06:00 - 14:00)', N'Đang hoạt động'),
    ('NV03', N'Trần Quốc Khánh', 'letan_khanh', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Lễ tân', '0934000333', N'Ca chiều (14:00 - 22:00)', N'Đang hoạt động'),
    ('NV04', N'Lê Thu Hà', 'ketoan_ha', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Kế toán', '0988000444', N'Hành chính', N'Đang hoạt động'),
    ('NV05', N'Phạm Văn Hùng', 'baove_hung', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Bảo vệ', '0977000555', N'Ca tối', N'Tạm khóa');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.GoiTap)
BEGIN
    INSERT INTO dbo.GoiTap (MaGoi, TenGoi, ThoiHanNgay, Gia, QuyenLoi, TrangThai) VALUES
    ('GT01', N'Gói 1 Tháng Cơ bản', 30, 500000, N'Tập tự do tất cả khung giờ, tủ đồ cá nhân', N'Đang mở bán'),
    ('GT02', N'Gói 3 Tháng Tiết kiệm', 90, 1350000, N'Tập tự do + 1 buổi đo InBody miễn phí', N'Đang mở bán'),
    ('GT03', N'Gói 6 Tháng Nâng cao', 180, 2500000, N'Tập tự do + Xông hơi + 2 buổi PT hướng dẫn', N'Đang mở bán'),
    ('GT04', N'Gói 12 Tháng VIP', 365, 4500000, N'Full dịch vụ + Khăn tắm + Bảo lưu tối đa 30 ngày', N'Đang mở bán'),
    ('GT05', N'Gói PT 1-1 (12 Buổi)', 60, 6000000, N'Huấn luyện viên kèm riêng, giáo án & dinh dưỡng', N'Đang mở bán'),
    ('GT06', N'Gói Yoga & Zumba', 30, 650000, N'Tham gia không giới hạn các lớp Yoga & Zumba', N'Đang mở bán'),
    ('GT07', N'Gói Sinh viên (Cũ)', 30, 350000, N'Tập khung giờ 08:00 - 15:00', N'Ngừng kinh doanh');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.HoiVien)
BEGIN
    INSERT INTO dbo.HoiVien (MaHV, HoTen, GioiTinh, NgaySinh, SDT, Email, DiaChi, MaGoi, NgayBatDau, NgayHetHan, TrangThai, GhiChu) VALUES
    ('HV001', N'Trần Văn An', N'Nam', '1998-05-15', '0901234567', 'an.tran@gmail.com', N'Quận 5, TP.HCM', 'GT04', '2026-03-01', '2027-03-01', N'Đang tập', N'Hội viên VIP'),
    ('HV002', N'Nguyễn Thị Bích', N'Nữ', '2000-08-20', '0912345678', 'bich.nguyen@gmail.com', N'Quận 1, TP.HCM', 'GT03', '2026-07-15', '2027-01-15', N'Đang tập', NULL),
    ('HV003', N'Lê Hoàng Minh', N'Nam', '1995-11-02', '0987654321', 'minh.le@gmail.com', N'Quận 3, TP.HCM', 'GT05', '2026-10-10', '2027-01-10', N'Đang tập', N'Tập PT 1-1'),
    ('HV004', N'Phạm Minh Đức', N'Nam', '1999-02-14', '0934567890', 'duc.pham@gmail.com', N'Quận 10, TP.HCM', 'GT02', '2026-09-09', '2026-12-18', N'Sắp hết hạn', NULL),
    ('HV005', N'Hoàng Thùy Linh', N'Nữ', '2001-04-22', '0978123456', 'linh.hoang@gmail.com', N'Quận 7, TP.HCM', 'GT06', '2026-11-01', '2027-02-01', N'Đang tập', NULL),
    ('HV006', N'Đỗ Quốc Việt', N'Nam', '1997-09-30', '0945678123', 'viet.do@gmail.com', N'Quận 4, TP.HCM', 'GT01', '2026-11-01', '2026-12-01', N'Đã hết hạn', NULL),
    ('HV007', N'Vũ Ngọc Ánh', N'Nữ', '2002-01-10', '0965432189', 'anh.vu@gmail.com', N'Quận 8, TP.HCM', 'GT03', '2026-08-20', '2027-02-20', N'Đang tập', NULL),
    ('HV008', N'Nguyễn Hoàng Phúc', N'Nam', '1996-07-18', '0923456781', 'phuc.nguyen@gmail.com', N'Bình Thạnh, TP.HCM', 'GT03', '2026-09-05', '2027-03-05', N'Đang tập', NULL),
    ('HV009', N'Lý Thanh Thảo', N'Nữ', '1999-03-12', '0908111222', 'thao.ly@gmail.com', N'Quận 2, TP.HCM', 'GT04', '2026-01-15', '2027-01-15', N'Đang tập', N'Hội viên VIP'),
    ('HV010', N'Trương Minh Khôi', N'Nam', '1994-06-25', '0913222333', 'khoi.truong@gmail.com', N'Tân Bình, TP.HCM', 'GT03', '2026-02-10', '2026-08-10', N'Đã hết hạn', NULL),
    ('HV011', N'Bùi Thị Kim Ngân', N'Nữ', '2001-11-08', '0938333444', 'ngan.bui@gmail.com', N'Gò Vấp, TP.HCM', 'GT06', '2026-03-20', '2026-06-20', N'Đã hết hạn', NULL),
    ('HV012', N'Đặng Quang Huy', N'Nam', '1993-12-01', '0977444555', 'huy.dang@gmail.com', N'Phú Nhuận, TP.HCM', 'GT05', '2026-04-05', '2026-07-05', N'Đã hết hạn', N'Tập PT 1-1'),
    ('HV013', N'Ngô Bảo Trâm', N'Nữ', '2000-09-14', '0966555666', 'tram.ngo@gmail.com', N'Quận 1, TP.HCM', 'GT04', '2026-05-12', '2027-05-12', N'Đang tập', N'Hội viên VIP'),
    ('HV014', N'Võ Tấn Phát', N'Nam', '1997-04-19', '0944666777', 'phat.vo@gmail.com', N'Quận 6, TP.HCM', 'GT02', '2026-06-18', '2026-09-18', N'Đã hết hạn', NULL),
    ('HV015', N'Phan Thị Thu Hà', N'Nữ', '1998-10-27', '0933777888', 'ha.phan@gmail.com', N'Quận 11, TP.HCM', 'GT03', '2026-07-22', '2027-01-22', N'Đang tập', NULL),
    ('HV016', N'Huỳnh Đức Thịnh', N'Nam', '1995-01-30', '0922888999', 'thinh.huynh@gmail.com', N'Bình Tân, TP.HCM', 'GT04', '2026-08-14', '2027-08-14', N'Đang tập', NULL),
    ('HV017', N'Dương Ngọc Mai', N'Nữ', '2002-05-05', '0911999000', 'mai.duong@gmail.com', N'Thủ Đức, TP.HCM', 'GT06', '2026-09-10', '2026-12-10', N'Đã hết hạn', NULL),
    ('HV018', N'Tạ Hoàng Long', N'Nam', '1996-08-11', '0909101112', 'long.ta@gmail.com', N'Quận 3, TP.HCM', 'GT05', '2026-10-01', '2027-01-01', N'Đang tập', N'Tập PT 1-1'),
    ('HV019', N'Kiều Minh Tuấn', N'Nam', '1992-07-03', '0989121314', 'tuan.kieu@gmail.com', N'Quận 5, TP.HCM', 'GT03', '2026-10-25', '2027-04-25', N'Đang tập', NULL),
    ('HV020', N'Mai Phương Thúy', N'Nữ', '1999-12-20', '0979141516', 'thuy.mai@gmail.com', N'Quận 7, TP.HCM', 'GT04', '2026-11-15', '2027-11-15', N'Đang tập', N'Hội viên VIP'),
    ('HV021', N'Lâm Chí Khang', N'Nam', '2000-02-28', '0969161718', 'khang.lam@gmail.com', N'Quận 10, TP.HCM', 'GT02', '2026-11-20', '2027-02-20', N'Đang tập', NULL),
    ('HV022', N'Châu Tuyết Vân', N'Nữ', '2001-06-09', '0959181920', 'van.chau@gmail.com', N'Quận 4, TP.HCM', 'GT01', '2026-12-01', '2027-01-01', N'Đang tập', NULL),
    ('HV023', N'Hà Việt Dũng', N'Nam', '1995-09-16', '0949202122', 'dung.ha@gmail.com', N'Bình Thạnh, TP.HCM', 'GT03', '2026-12-05', '2027-06-05', N'Đang tập', NULL),
    ('HV024', N'Trịnh Kim Chi', N'Nữ', '1998-04-04', '0939222324', 'chi.trinh@gmail.com', N'Tân Phú, TP.HCM', 'GT05', '2026-12-08', '2027-03-08', N'Đang tập', N'Tập PT 1-1'),
    ('HV025', N'Nguyễn Văn Hùng', N'Nam', '1997-11-21', '0929242526', 'hung.nguyen@gmail.com', N'Quận 8, TP.HCM', 'GT02', '2026-12-10', '2027-03-10', N'Đang tập', NULL);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.HuanLuyenVien)
BEGIN
    INSERT INTO dbo.HuanLuyenVien (MaPT, HoTen, SDT, ChuyenMon, KinhNghiem, SoHocVien, TrangThai) VALUES
    ('PT01', N'Nguyễn Hoàng Nam', '0903112233', N'Gym / Thể hình', N'5 năm', 12, N'Đang làm việc'),
    ('PT02', N'Trần Minh Tuấn', '0918445566', N'Boxing / Kickfit', N'4 năm', 9, N'Đang làm việc'),
    ('PT03', N'Lê Thảo Vy', '0937778899', N'Yoga / Pilates', N'6 năm', 15, N'Đang làm việc'),
    ('PT04', N'Phạm Gia Huy', '0972334455', N'Cardio / Giảm cân', N'3 năm', 8, N'Đang làm việc'),
    ('PT05', N'Đoàn Khánh Linh', '0988667788', N'Zumba / Fitness', N'2 năm', 6, N'Nghỉ phép');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.ThietBi)
BEGIN
    INSERT INTO dbo.ThietBi (MaTB, TenTB, Loai, KhuVuc, NgayNhap, HanBaoTri, TinhTrang) VALUES
    ('TB01', N'Máy chạy bộ Technogym Run', N'Cardio', N'Khu Cardio', '2025-01-10', '2027-01-10', N'Hoạt động tốt'),
    ('TB02', N'Máy chạy bộ Impulse PT300', N'Cardio', N'Khu Cardio', '2025-03-15', '2026-12-15', N'Cần bảo trì'),
    ('TB03', N'Giàn tạ đa năng Cable Crossover', N'Máy khối', N'Khu Máy khối', '2025-05-20', '2026-12-20', N'Cần bảo trì'),
    ('TB04', N'Bộ tạ đơn Dumbbell 2kg - 40kg', N'Tạ tự do', N'Khu Tạ tự do', '2025-02-01', '2027-06-01', N'Hoạt động tốt'),
    ('TB05', N'Xe đạp tập Spinning Bike X5', N'Cardio', N'Khu Cardio', '2025-06-12', '2026-12-12', N'Đang hư hỏng'),
    ('TB06', N'Khung gánh tạ Squat Rack', N'Tạ tự do', N'Khu Tạ tự do', '2025-04-05', '2027-04-05', N'Hoạt động tốt'),
    ('TB07', N'Máy kéo xô Lat Pulldown Impulse', N'Máy khối', N'Khu Máy khối', '2025-03-10', '2027-03-10', N'Hoạt động tốt'),
    ('TB08', N'Máy đạp đùi Leg Press 45 độ', N'Máy khối', N'Khu Máy khối', '2025-04-15', '2027-04-15', N'Hoạt động tốt'),
    ('TB09', N'Máy ép ngực Pec Deck Fly', N'Máy khối', N'Khu Máy khối', '2025-05-01', '2027-05-01', N'Hoạt động tốt'),
    ('TB10', N'Máy chạy bộ Life Fitness T5', N'Cardio', N'Khu Cardio', '2025-07-20', '2027-07-20', N'Hoạt động tốt'),
    ('TB11', N'Máy trượt tuyết Elliptical Cross', N'Cardio', N'Khu Cardio', '2025-08-12', '2027-08-12', N'Hoạt động tốt'),
    ('TB12', N'Máy chèo thuyền Rowing Concept2', N'Cardio', N'Khu Cardio', '2025-09-05', '2027-09-05', N'Cần bảo trì'),
    ('TB13', N'Ghế đẩy ngực phẳng Bench Press', N'Tạ tự do', N'Khu Tạ tự do', '2025-01-25', '2027-01-25', N'Hoạt động tốt'),
    ('TB14', N'Ghế đẩy ngực dốc lên Incline Bench', N'Tạ tự do', N'Khu Tạ tự do', '2025-02-14', '2027-02-14', N'Hoạt động tốt'),
    ('TB15', N'Bộ tạ đòn Barbell & Bánh tạ 500kg', N'Tạ tự do', N'Khu Tạ tự do', '2025-03-30', '2027-03-30', N'Hoạt động tốt'),
    ('TB16', N'Máy tập bắp chân Seated Calf Raise', N'Máy khối', N'Khu Máy khối', '2025-06-18', '2027-06-18', N'Hoạt động tốt'),
    ('TB17', N'Máy tập bụng Abdominal Crunch', N'Máy khối', N'Khu Máy khối', '2025-07-02', '2027-07-02', N'Cần bảo trì'),
    ('TB18', N'Bao cát đấm bốc Fairtex 1m8', N'Phụ kiện', N'Khu Boxing', '2025-08-22', '2027-08-22', N'Hoạt động tốt'),
    ('TB19', N'Bộ thảm tập Yoga & Bóng Pilates', N'Phụ kiện', N'Phòng Yoga', '2025-09-15', '2027-09-15', N'Hoạt động tốt'),
    ('TB20', N'Máy phân tích chỉ số cơ thể InBody 270', N'Phụ kiện', N'Quầy lễ tân', '2025-10-01', '2027-10-01', N'Hoạt động tốt');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.HoaDon)
BEGIN
    INSERT INTO dbo.HoaDon (MaHD, MaHV, NoiDung, TongTien, PhuongThuc, NgayLap, NguoiLap, TrangThai) VALUES
    ('HD20260101', 'HV009', N'Đăng ký Gói 12 Tháng VIP', 4500000, N'Chuyển khoản', '2026-01-05', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260102', 'HV001', N'Gia hạn Gói 6 Tháng', 2500000, N'Tiền mặt', '2026-01-12', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20260103', 'HV002', N'Đăng ký Gói 3 Tháng', 1350000, N'Thẻ', '2026-01-18', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260104', 'HV003', N'Đăng ký Gói PT 1-1 (12 Buổi)', 6000000, N'Chuyển khoản', '2026-01-25', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260201', 'HV010', N'Đăng ký Gói 6 Tháng', 2500000, N'Tiền mặt', '2026-02-04', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20260202', 'HV004', N'Đăng ký Gói 3 Tháng', 1350000, N'Chuyển khoản', '2026-02-11', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260203', 'HV005', N'Đăng ký Gói Yoga & Zumba', 650000, N'Tiền mặt', '2026-02-19', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20260204', 'HV006', N'Đăng ký Gói 1 Tháng', 500000, N'Tiền mặt', '2026-02-26', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260301', 'HV001', N'Đăng ký Gói 12 Tháng VIP', 4500000, N'Chuyển khoản', '2026-03-01', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260302', 'HV011', N'Đăng ký Gói Yoga & Zumba', 650000, N'Tiền mặt', '2026-03-08', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20260303', 'HV007', N'Đăng ký Gói 6 Tháng', 2500000, N'Thẻ', '2026-03-15', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260304', 'HV008', N'Đăng ký Gói PT 1-1 (12 Buổi)', 6000000, N'Chuyển khoản', '2026-03-22', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260401', 'HV012', N'Đăng ký Gói PT 1-1 (12 Buổi)', 6000000, N'Chuyển khoản', '2026-04-05', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260402', 'HV002', N'Gia hạn Gói 3 Tháng', 1350000, N'Tiền mặt', '2026-04-12', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20260403', 'HV004', N'Gia hạn Gói 1 Tháng', 500000, N'Tiền mặt', '2026-04-20', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20260404', 'HV009', N'Đăng ký Gói PT 1-1 (12 Buổi)', 6000000, N'Thẻ', '2026-04-27', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260501', 'HV013', N'Đăng ký Gói 12 Tháng VIP', 4500000, N'Chuyển khoản', '2026-05-03', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260502', 'HV005', N'Gia hạn Gói Yoga & Zumba', 650000, N'Tiền mặt', '2026-05-11', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20260503', 'HV010', N'Gia hạn Gói 6 Tháng', 2500000, N'Chuyển khoản', '2026-05-18', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260504', 'HV003', N'Gia hạn Gói PT 1-1 (12 Buổi)', 6000000, N'Thẻ', '2026-05-25', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260601', 'HV014', N'Đăng ký Gói 3 Tháng', 1350000, N'Tiền mặt', '2026-06-04', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20260602', 'HV011', N'Gia hạn Gói Yoga & Zumba', 650000, N'Tiền mặt', '2026-06-12', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20260603', 'HV006', N'Đăng ký Gói 6 Tháng', 2500000, N'Chuyển khoản', '2026-06-19', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260604', 'HV012', N'Gia hạn Gói PT 1-1 (12 Buổi)', 6000000, N'Chuyển khoản', '2026-06-26', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260701', 'HV002', N'Gia hạn Gói 6 Tháng', 2500000, N'Chuyển khoản', '2026-07-05', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260702', 'HV015', N'Đăng ký Gói 6 Tháng', 2500000, N'Tiền mặt', '2026-07-14', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20260703', 'HV007', N'Gia hạn Gói 3 Tháng', 1350000, N'Thẻ', '2026-07-21', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260704', 'HV013', N'Đăng ký Gói PT 1-1 (12 Buổi)', 6000000, N'Chuyển khoản', '2026-07-28', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260801', 'HV016', N'Đăng ký Gói 12 Tháng VIP', 4500000, N'Chuyển khoản', '2026-08-03', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260802', 'HV007', N'Gia hạn Gói 6 Tháng', 2500000, N'Tiền mặt', '2026-08-11', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20260803', 'HV014', N'Gia hạn Gói 3 Tháng', 1350000, N'Tiền mặt', '2026-08-19', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20260804', 'HV008', N'Gia hạn Gói 6 Tháng', 2500000, N'Thẻ', '2026-08-26', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260901', 'HV004', N'Đăng ký Gói 3 Tháng', 1350000, N'Tiền mặt', '2026-09-04', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20260902', 'HV017', N'Đăng ký Gói Yoga & Zumba', 650000, N'Tiền mặt', '2026-09-10', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20260903', 'HV008', N'Gia hạn Gói 6 Tháng', 2500000, N'Chuyển khoản', '2026-09-18', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20260904', 'HV015', N'Đăng ký Gói PT 1-1 (12 Buổi)', 6000000, N'Chuyển khoản', '2026-09-25', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20261001', 'HV018', N'Đăng ký Gói PT 1-1 (12 Buổi)', 6000000, N'Chuyển khoản', '2026-10-02', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20261002', 'HV003', N'Gia hạn Gói PT 1-1 (12 Buổi)', 6000000, N'Thẻ', '2026-10-10', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20261003', 'HV019', N'Đăng ký Gói 6 Tháng', 2500000, N'Tiền mặt', '2026-10-18', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20261004', 'HV016', N'Gia hạn Gói 3 Tháng', 1350000, N'Tiền mặt', '2026-10-26', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20261101', 'HV005', N'Gia hạn Gói Yoga & Zumba', 650000, N'Tiền mặt', '2026-11-01', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20261102', 'HV020', N'Đăng ký Gói 12 Tháng VIP', 4500000, N'Chuyển khoản', '2026-11-10', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20261103', 'HV021', N'Đăng ký Gói 3 Tháng', 1350000, N'Tiền mặt', '2026-11-20', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20261104', 'HV018', N'Gia hạn Gói PT 1-1 (12 Buổi)', 6000000, N'Chuyển khoản', '2026-11-27', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20261201', 'HV001', N'Đăng ký Gói 12 Tháng VIP', 4500000, N'Chuyển khoản', '2026-12-01', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20261202', 'HV003', N'Đăng ký Gói PT 1-1 (12 Buổi)', 6000000, N'Thẻ', '2026-12-02', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20261203', 'HV005', N'Gia hạn Gói Yoga & Zumba', 650000, N'Tiền mặt', '2026-12-04', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20261204', 'HV004', N'Gia hạn Gói 3 Tháng', 1350000, N'Chuyển khoản', '2026-12-06', N'Trần Quốc Khánh', N'Chờ xác nhận'),
    ('HD20261205', 'HV008', N'Đăng ký Gói 6 Tháng', 2500000, N'Tiền mặt', '2026-12-07', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20261206', 'HV022', N'Đăng ký Gói 1 Tháng', 500000, N'Tiền mặt', '2026-12-10', N'Trần Quốc Khánh', N'Đã thanh toán'),
    ('HD20261207', 'HV023', N'Đăng ký Gói 6 Tháng', 2500000, N'Chuyển khoản', '2026-12-12', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20261208', 'HV024', N'Đăng ký Gói PT 1-1 (12 Buổi)', 6000000, N'Thẻ', '2026-12-14', N'Nguyễn Ngọc Mai', N'Đã thanh toán'),
    ('HD20261209', 'HV025', N'Đăng ký Gói 3 Tháng', 1350000, N'Tiền mặt', '2026-12-16', N'Trần Quốc Khánh', N'Đã thanh toán');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.DiemDanh)
BEGIN
    INSERT INTO dbo.DiemDanh (MaHV, ThoiGian, TrangThai) VALUES
    ('HV001', '2026-12-14 06:30:00', N'Hợp lệ'),
    ('HV002', '2026-12-14 07:15:00', N'Hợp lệ'),
    ('HV003', '2026-12-14 08:05:00', N'Hợp lệ'),
    ('HV006', '2026-12-14 08:20:00', N'Hết hạn');
END
GO
