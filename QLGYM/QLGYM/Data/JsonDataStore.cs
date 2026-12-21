using System.Text.Encodings.Web;
using System.Text.Json;

namespace QLGYM.Data
{
    public class TaiKhoan
    {
        public string MaNV { get; set; } = "";
        public string HoTen { get; set; } = "";
        public string Username { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string VaiTro { get; set; } = "";
        public string SDT { get; set; } = "";
        public string CaLam { get; set; } = "";
        public string TrangThai { get; set; } = "Đang hoạt động";
    }

    public class GoiTap
    {
        public string MaGoi { get; set; } = "";
        public string TenGoi { get; set; } = "";
        public int ThoiHanNgay { get; set; }
        public decimal Gia { get; set; }
        public string QuyenLoi { get; set; } = "";
        public string TrangThai { get; set; } = "Đang bán";
    }

    public class HoiVien
    {
        public string MaHV { get; set; } = "";
        public string HoTen { get; set; } = "";
        public string GioiTinh { get; set; } = "Nam";
        public DateTime? NgaySinh { get; set; }
        public string SDT { get; set; } = "";
        public string Email { get; set; } = "";
        public string DiaChi { get; set; } = "";
        public string MaGoi { get; set; } = "";
        public DateTime? NgayBatDau { get; set; }
        public DateTime? NgayHetHan { get; set; }
        public string TrangThai { get; set; } = "Đang tập";
        public string? GhiChu { get; set; }
    }

    public class HuanLuyenVien
    {
        public string MaPT { get; set; } = "";
        public string HoTen { get; set; } = "";
        public string SDT { get; set; } = "";
        public string ChuyenMon { get; set; } = "";
        public string KinhNghiem { get; set; } = "";
        public int SoHocVien { get; set; }
        public string TrangThai { get; set; } = "Đang làm việc";
    }

    public class ThietBi
    {
        public string MaTB { get; set; } = "";
        public string TenTB { get; set; } = "";
        public string Loai { get; set; } = "";
        public string KhuVuc { get; set; } = "";
        public DateTime? NgayNhap { get; set; }
        public DateTime? HanBaoTri { get; set; }
        public string TinhTrang { get; set; } = "Hoạt động tốt";
    }

    public class HoaDon
    {
        public string MaHD { get; set; } = "";
        public string MaHV { get; set; } = "";
        public string NoiDung { get; set; } = "";
        public decimal TongTien { get; set; }
        public string PhuongThuc { get; set; } = "Tiền mặt";
        public DateTime NgayLap { get; set; } = DateTime.Today;
        public string NguoiLap { get; set; } = "";
        public string TrangThai { get; set; } = "Đã thanh toán";
    }

    public class GymDatabase
    {
        public List<TaiKhoan> TaiKhoans { get; set; } = [];
        public List<GoiTap> GoiTaps { get; set; } = [];
        public List<HoiVien> HoiViens { get; set; } = [];
        public List<HuanLuyenVien> HuanLuyenViens { get; set; } = [];
        public List<ThietBi> ThietBis { get; set; } = [];
        public List<HoaDon> HoaDons { get; set; } = [];
    }

    public static class JsonDataStore
    {
        private static readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "gym_data.json");
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private static GymDatabase? _db;
        public static GymDatabase Data => _db ??= Load();

        public static void Save()
        {
            if (_db == null) return;
            string json = JsonSerializer.Serialize(_db, JsonOptions);
            File.WriteAllText(FilePath, json, System.Text.Encoding.UTF8);
        }

        private static GymDatabase Load()
        {
            if (File.Exists(FilePath))
            {
                try
                {
                    string json = File.ReadAllText(FilePath, System.Text.Encoding.UTF8);
                    var loaded = JsonSerializer.Deserialize<GymDatabase>(json, JsonOptions);
                    if (loaded != null) return loaded;
                }
                catch
                {
                    // Fall back to seed if file is corrupted
                }
            }

            var seeded = CreateSeedData();
            _db = seeded;
            Save();
            return seeded;
        }

        public static string NextCode(IEnumerable<string> existingCodes, string prefix, int digits = 2)
        {
            int max = 0;
            foreach (var code in existingCodes)
            {
                if (code.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(code[prefix.Length..], out int num) && num > max)
                {
                    max = num;
                }
            }
            return prefix + (max + 1).ToString($"D{digits}");
        }

        private static GymDatabase CreateSeedData()
        {
            string adminHash = DbHelper.HashPassword("123456");
            return new GymDatabase
            {
                TaiKhoans =
                [
                    new() { MaNV = "NV01", HoTen = "Thái Trần Minh Hùng", Username = "admin", PasswordHash = adminHash, VaiTro = "Admin", SDT = "0901000111", CaLam = "Toàn thời gian", TrangThai = "Đang hoạt động" },
                    new() { MaNV = "NV02", HoTen = "Nguyễn Ngọc Mai", Username = "letan1", PasswordHash = adminHash, VaiTro = "Lễ tân", SDT = "0902000222", CaLam = "Ca sáng (6h - 14h)", TrangThai = "Đang hoạt động" },
                    new() { MaNV = "NV03", HoTen = "Trần Quốc Khánh", Username = "letan2", PasswordHash = adminHash, VaiTro = "Lễ tân", SDT = "0903000333", CaLam = "Ca chiều (14h - 22h)", TrangThai = "Đang hoạt động" },
                    new() { MaNV = "NV04", HoTen = "Lê Thị Hồng Nhung", Username = "ketoan1", PasswordHash = adminHash, VaiTro = "Kế toán", SDT = "0904000444", CaLam = "Hành chính", TrangThai = "Đang hoạt động" },
                    new() { MaNV = "NV05", HoTen = "Phạm Văn Tùng", Username = "baove1", PasswordHash = adminHash, VaiTro = "Bảo vệ", SDT = "0905000555", CaLam = "Ca tối (18h - 22h)", TrangThai = "Tạm khóa" }
                ],
                GoiTaps =
                [
                    new() { MaGoi = "GT01", TenGoi = "Gói 1 Tháng", ThoiHanNgay = 30, Gia = 500000, QuyenLoi = "Tập không giới hạn, tủ đồ miễn phí", TrangThai = "Đang bán" },
                    new() { MaGoi = "GT02", TenGoi = "Gói 3 Tháng", ThoiHanNgay = 90, Gia = 1350000, QuyenLoi = "Tập không giới hạn, xông hơi, đo InBody", TrangThai = "Đang bán" },
                    new() { MaGoi = "GT03", TenGoi = "Gói 6 Tháng", ThoiHanNgay = 180, Gia = 2500000, QuyenLoi = "Full dịch vụ + 2 buổi PT hướng dẫn", TrangThai = "Đang bán" },
                    new() { MaGoi = "GT04", TenGoi = "Gói 12 Tháng VIP", ThoiHanNgay = 365, Gia = 4500000, QuyenLoi = "Full dịch vụ + Khăn + Nước + 5 buổi PT", TrangThai = "Đang bán" },
                    new() { MaGoi = "GT05", TenGoi = "Gói PT 1-1 (12 Buổi)", ThoiHanNgay = 90, Gia = 6000000, QuyenLoi = "Huấn luyện viên kèm riêng 1-1, giáo án dinh dưỡng", TrangThai = "Đang bán" },
                    new() { MaGoi = "GT06", TenGoi = "Gói Yoga & Zumba", ThoiHanNgay = 90, Gia = 650000, QuyenLoi = "Tham gia tất cả lớp GroupX, Yoga, Zumba", TrangThai = "Đang bán" }
                ],
                HoiViens =
                [
                    new() { MaHV = "HV001", HoTen = "Trần Văn An", GioiTinh = "Nam", NgaySinh = new(1998,5,15), SDT = "0901234567", Email = "an.tran@gmail.com", DiaChi = "Quận 5, TP.HCM", MaGoi = "GT04", NgayBatDau = new(2026,3,1), NgayHetHan = new(2027,3,1), TrangThai = "Đang tập", GhiChu = "Hội viên VIP" },
                    new() { MaHV = "HV002", HoTen = "Nguyễn Thị Bích", GioiTinh = "Nữ", NgaySinh = new(2000,8,20), SDT = "0912345678", Email = "bich.nguyen@gmail.com", DiaChi = "Quận 1, TP.HCM", MaGoi = "GT03", NgayBatDau = new(2026,7,15), NgayHetHan = new(2027,1,15), TrangThai = "Đang tập" },
                    new() { MaHV = "HV003", HoTen = "Lê Hoàng Minh", GioiTinh = "Nam", NgaySinh = new(1995,11,2), SDT = "0987654321", Email = "minh.le@gmail.com", DiaChi = "Quận 3, TP.HCM", MaGoi = "GT05", NgayBatDau = new(2026,10,10), NgayHetHan = new(2027,1,10), TrangThai = "Đang tập", GhiChu = "Tập PT 1-1" },
                    new() { MaHV = "HV004", HoTen = "Phạm Minh Đức", GioiTinh = "Nam", NgaySinh = new(1999,2,14), SDT = "0934567890", Email = "duc.pham@gmail.com", DiaChi = "Quận 10, TP.HCM", MaGoi = "GT02", NgayBatDau = new(2026,9,9), NgayHetHan = new(2026,12,18), TrangThai = "Sắp hết hạn" },
                    new() { MaHV = "HV005", HoTen = "Hoàng Thùy Linh", GioiTinh = "Nữ", NgaySinh = new(2001,4,22), SDT = "0978123456", Email = "linh.hoang@gmail.com", DiaChi = "Quận 7, TP.HCM", MaGoi = "GT06", NgayBatDau = new(2026,11,1), NgayHetHan = new(2027,2,1), TrangThai = "Đang tập" },
                    new() { MaHV = "HV006", HoTen = "Đỗ Quốc Việt", GioiTinh = "Nam", NgaySinh = new(1997,9,30), SDT = "0945678123", Email = "viet.do@gmail.com", DiaChi = "Quận 4, TP.HCM", MaGoi = "GT01", NgayBatDau = new(2026,11,1), NgayHetHan = new(2026,12,1), TrangThai = "Đã hết hạn" },
                    new() { MaHV = "HV007", HoTen = "Vũ Ngọc Ánh", GioiTinh = "Nữ", NgaySinh = new(2002,1,10), SDT = "0965432189", Email = "anh.vu@gmail.com", DiaChi = "Quận 8, TP.HCM", MaGoi = "GT03", NgayBatDau = new(2026,8,20), NgayHetHan = new(2027,2,20), TrangThai = "Đang tập" },
                    new() { MaHV = "HV008", HoTen = "Nguyễn Hoàng Phúc", GioiTinh = "Nam", NgaySinh = new(1996,7,18), SDT = "0923456781", Email = "phuc.nguyen@gmail.com", DiaChi = "Bình Thạnh, TP.HCM", MaGoi = "GT03", NgayBatDau = new(2026,9,5), NgayHetHan = new(2027,3,5), TrangThai = "Đang tập" },
                    new() { MaHV = "HV009", HoTen = "Lý Thanh Thảo", GioiTinh = "Nữ", NgaySinh = new(1999,3,12), SDT = "0908111222", Email = "thao.ly@gmail.com", DiaChi = "Quận 2, TP.HCM", MaGoi = "GT04", NgayBatDau = new(2026,1,15), NgayHetHan = new(2027,1,15), TrangThai = "Đang tập", GhiChu = "Hội viên VIP" },
                    new() { MaHV = "HV010", HoTen = "Trương Minh Khôi", GioiTinh = "Nam", NgaySinh = new(1994,6,25), SDT = "0913222333", Email = "khoi.truong@gmail.com", DiaChi = "Tân Bình, TP.HCM", MaGoi = "GT03", NgayBatDau = new(2026,2,10), NgayHetHan = new(2026,8,10), TrangThai = "Đã hết hạn" },
                    new() { MaHV = "HV011", HoTen = "Bùi Thị Kim Ngân", GioiTinh = "Nữ", NgaySinh = new(2001,11,8), SDT = "0938333444", Email = "ngan.bui@gmail.com", DiaChi = "Gò Vấp, TP.HCM", MaGoi = "GT06", NgayBatDau = new(2026,3,20), NgayHetHan = new(2026,6,20), TrangThai = "Đã hết hạn" },
                    new() { MaHV = "HV012", HoTen = "Đặng Quang Huy", GioiTinh = "Nam", NgaySinh = new(1993,12,1), SDT = "0977444555", Email = "huy.dang@gmail.com", DiaChi = "Phú Nhuận, TP.HCM", MaGoi = "GT05", NgayBatDau = new(2026,4,5), NgayHetHan = new(2026,7,5), TrangThai = "Đã hết hạn", GhiChu = "Tập PT 1-1" },
                    new() { MaHV = "HV013", HoTen = "Ngô Bảo Trâm", GioiTinh = "Nữ", NgaySinh = new(2000,9,14), SDT = "0966555666", Email = "tram.ngo@gmail.com", DiaChi = "Quận 1, TP.HCM", MaGoi = "GT04", NgayBatDau = new(2026,5,12), NgayHetHan = new(2027,5,12), TrangThai = "Đang tập", GhiChu = "Hội viên VIP" },
                    new() { MaHV = "HV014", HoTen = "Võ Tấn Phát", GioiTinh = "Nam", NgaySinh = new(1997,4,19), SDT = "0944666777", Email = "phat.vo@gmail.com", DiaChi = "Quận 6, TP.HCM", MaGoi = "GT02", NgayBatDau = new(2026,6,18), NgayHetHan = new(2026,9,18), TrangThai = "Đã hết hạn" },
                    new() { MaHV = "HV015", HoTen = "Phan Thị Thu Hà", GioiTinh = "Nữ", NgaySinh = new(1998,10,27), SDT = "0933777888", Email = "ha.phan@gmail.com", DiaChi = "Quận 11, TP.HCM", MaGoi = "GT03", NgayBatDau = new(2026,7,22), NgayHetHan = new(2027,1,22), TrangThai = "Đang tập" },
                    new() { MaHV = "HV016", HoTen = "Huỳnh Đức Thịnh", GioiTinh = "Nam", NgaySinh = new(1995,1,30), SDT = "0922888999", Email = "thinh.huynh@gmail.com", DiaChi = "Bình Tân, TP.HCM", MaGoi = "GT04", NgayBatDau = new(2026,8,14), NgayHetHan = new(2027,8,14), TrangThai = "Đang tập" },
                    new() { MaHV = "HV017", HoTen = "Dương Ngọc Mai", GioiTinh = "Nữ", NgaySinh = new(2002,5,5), SDT = "0911999000", Email = "mai.duong@gmail.com", DiaChi = "Thủ Đức, TP.HCM", MaGoi = "GT06", NgayBatDau = new(2026,9,10), NgayHetHan = new(2026,12,10), TrangThai = "Đã hết hạn" },
                    new() { MaHV = "HV018", HoTen = "Tạ Hoàng Long", GioiTinh = "Nam", NgaySinh = new(1996,8,11), SDT = "0909101112", Email = "long.ta@gmail.com", DiaChi = "Quận 3, TP.HCM", MaGoi = "GT05", NgayBatDau = new(2026,10,1), NgayHetHan = new(2027,1,1), TrangThai = "Đang tập", GhiChu = "Tập PT 1-1" },
                    new() { MaHV = "HV019", HoTen = "Kiều Minh Tuấn", GioiTinh = "Nam", NgaySinh = new(1992,7,3), SDT = "0989121314", Email = "tuan.kieu@gmail.com", DiaChi = "Quận 5, TP.HCM", MaGoi = "GT03", NgayBatDau = new(2026,10,25), NgayHetHan = new(2027,4,25), TrangThai = "Đang tập" },
                    new() { MaHV = "HV020", HoTen = "Mai Phương Thúy", GioiTinh = "Nữ", NgaySinh = new(1999,12,20), SDT = "0979141516", Email = "thuy.mai@gmail.com", DiaChi = "Quận 7, TP.HCM", MaGoi = "GT04", NgayBatDau = new(2026,11,15), NgayHetHan = new(2027,11,15), TrangThai = "Đang tập", GhiChu = "Hội viên VIP" },
                    new() { MaHV = "HV021", HoTen = "Lâm Chí Khang", GioiTinh = "Nam", NgaySinh = new(2000,2,28), SDT = "0969161718", Email = "khang.lam@gmail.com", DiaChi = "Quận 10, TP.HCM", MaGoi = "GT02", NgayBatDau = new(2026,11,20), NgayHetHan = new(2027,2,20), TrangThai = "Đang tập" },
                    new() { MaHV = "HV022", HoTen = "Châu Tuyết Vân", GioiTinh = "Nữ", NgaySinh = new(2001,6,9), SDT = "0959181920", Email = "van.chau@gmail.com", DiaChi = "Quận 4, TP.HCM", MaGoi = "GT01", NgayBatDau = new(2026,12,1), NgayHetHan = new(2027,1,1), TrangThai = "Đang tập" },
                    new() { MaHV = "HV023", HoTen = "Hà Việt Dũng", GioiTinh = "Nam", NgaySinh = new(1995,9,16), SDT = "0949202122", Email = "dung.ha@gmail.com", DiaChi = "Bình Thạnh, TP.HCM", MaGoi = "GT03", NgayBatDau = new(2026,12,5), NgayHetHan = new(2027,6,5), TrangThai = "Đang tập" },
                    new() { MaHV = "HV024", HoTen = "Trịnh Kim Chi", GioiTinh = "Nữ", NgaySinh = new(1998,4,4), SDT = "0939222324", Email = "chi.trinh@gmail.com", DiaChi = "Tân Phú, TP.HCM", MaGoi = "GT05", NgayBatDau = new(2026,12,8), NgayHetHan = new(2027,3,8), TrangThai = "Đang tập", GhiChu = "Tập PT 1-1" },
                    new() { MaHV = "HV025", HoTen = "Nguyễn Văn Hùng", GioiTinh = "Nam", NgaySinh = new(1997,11,21), SDT = "0929242526", Email = "hung.nguyen@gmail.com", DiaChi = "Quận 8, TP.HCM", MaGoi = "GT02", NgayBatDau = new(2026,12,10), NgayHetHan = new(2027,3,10), TrangThai = "Đang tập" }
                ],
                HuanLuyenViens =
                [
                    new() { MaPT = "PT01", HoTen = "Nguyễn Hoàng Nam", SDT = "0903112233", ChuyenMon = "Gym / Thể hình", KinhNghiem = "5 năm", SoHocVien = 12, TrangThai = "Đang làm việc" },
                    new() { MaPT = "PT02", HoTen = "Trần Minh Tuấn", SDT = "0918445566", ChuyenMon = "Boxing / Kickfit", KinhNghiem = "4 năm", SoHocVien = 9, TrangThai = "Đang làm việc" },
                    new() { MaPT = "PT03", HoTen = "Lê Thảo Vy", SDT = "0937778899", ChuyenMon = "Yoga / Pilates", KinhNghiem = "6 năm", SoHocVien = 15, TrangThai = "Đang làm việc" },
                    new() { MaPT = "PT04", HoTen = "Phạm Gia Huy", SDT = "0972334455", ChuyenMon = "Cardio / Giảm cân", KinhNghiem = "3 năm", SoHocVien = 8, TrangThai = "Đang làm việc" },
                    new() { MaPT = "PT05", HoTen = "Đoàn Khánh Linh", SDT = "0988667788", ChuyenMon = "Zumba / Fitness", KinhNghiem = "2 năm", SoHocVien = 6, TrangThai = "Nghỉ phép" }
                ],
                ThietBis =
                [
                    new() { MaTB = "TB01", TenTB = "Máy chạy bộ Technogym Run", Loai = "Cardio", KhuVuc = "Khu Cardio", NgayNhap = new(2025,1,10), HanBaoTri = new(2027,1,10), TinhTrang = "Hoạt động tốt" },
                    new() { MaTB = "TB02", TenTB = "Máy chạy bộ Impulse PT300", Loai = "Cardio", KhuVuc = "Khu Cardio", NgayNhap = new(2025,3,15), HanBaoTri = new(2026,12,15), TinhTrang = "Cần bảo trì" },
                    new() { MaTB = "TB03", TenTB = "Giàn tạ đa năng Cable Crossover", Loai = "Máy khối", KhuVuc = "Khu Máy khối", NgayNhap = new(2025,5,20), HanBaoTri = new(2026,12,20), TinhTrang = "Cần bảo trì" },
                    new() { MaTB = "TB04", TenTB = "Bộ tạ đơn Dumbbell 2kg - 40kg", Loai = "Tạ tự do", KhuVuc = "Khu Tạ tự do", NgayNhap = new(2025,2,1), HanBaoTri = new(2027,6,1), TinhTrang = "Hoạt động tốt" },
                    new() { MaTB = "TB05", TenTB = "Xe đạp tập Spinning Bike X5", Loai = "Cardio", KhuVuc = "Khu Cardio", NgayNhap = new(2025,6,12), HanBaoTri = new(2026,12,12), TinhTrang = "Đang hư hỏng" },
                    new() { MaTB = "TB06", TenTB = "Khung gánh tạ Squat Rack", Loai = "Tạ tự do", KhuVuc = "Khu Tạ tự do", NgayNhap = new(2025,4,5), HanBaoTri = new(2027,4,5), TinhTrang = "Hoạt động tốt" },
                    new() { MaTB = "TB07", TenTB = "Máy kéo xô Lat Pulldown Impulse", Loai = "Máy khối", KhuVuc = "Khu Máy khối", NgayNhap = new(2025,3,10), HanBaoTri = new(2027,3,10), TinhTrang = "Hoạt động tốt" },
                    new() { MaTB = "TB08", TenTB = "Máy đạp đùi Leg Press 45 độ", Loai = "Máy khối", KhuVuc = "Khu Máy khối", NgayNhap = new(2025,4,15), HanBaoTri = new(2027,4,15), TinhTrang = "Hoạt động tốt" },
                    new() { MaTB = "TB09", TenTB = "Máy ép ngực Pec Deck Fly", Loai = "Máy khối", KhuVuc = "Khu Máy khối", NgayNhap = new(2025,5,1), HanBaoTri = new(2027,5,1), TinhTrang = "Hoạt động tốt" },
                    new() { MaTB = "TB10", TenTB = "Máy chạy bộ Life Fitness T5", Loai = "Cardio", KhuVuc = "Khu Cardio", NgayNhap = new(2025,7,20), HanBaoTri = new(2027,7,20), TinhTrang = "Hoạt động tốt" },
                    new() { MaTB = "TB11", TenTB = "Máy trượt tuyết Elliptical Cross", Loai = "Cardio", KhuVuc = "Khu Cardio", NgayNhap = new(2025,8,12), HanBaoTri = new(2027,8,12), TinhTrang = "Hoạt động tốt" },
                    new() { MaTB = "TB12", TenTB = "Máy chèo thuyền Rowing Concept2", Loai = "Cardio", KhuVuc = "Khu Cardio", NgayNhap = new(2025,9,5), HanBaoTri = new(2027,9,5), TinhTrang = "Cần bảo trì" },
                    new() { MaTB = "TB13", TenTB = "Ghế đẩy ngực phẳng Bench Press", Loai = "Tạ tự do", KhuVuc = "Khu Tạ tự do", NgayNhap = new(2025,1,25), HanBaoTri = new(2027,1,25), TinhTrang = "Hoạt động tốt" },
                    new() { MaTB = "TB14", TenTB = "Ghế đẩy ngực dốc lên Incline Bench", Loai = "Tạ tự do", KhuVuc = "Khu Tạ tự do", NgayNhap = new(2025,2,14), HanBaoTri = new(2027,2,14), TinhTrang = "Hoạt động tốt" },
                    new() { MaTB = "TB15", TenTB = "Bộ tạ đòn Barbell & Bánh tạ 500kg", Loai = "Tạ tự do", KhuVuc = "Khu Tạ tự do", NgayNhap = new(2025,3,30), HanBaoTri = new(2027,3,30), TinhTrang = "Hoạt động tốt" },
                    new() { MaTB = "TB16", TenTB = "Máy tập bắp chân Seated Calf Raise", Loai = "Máy khối", KhuVuc = "Khu Máy khối", NgayNhap = new(2025,6,18), HanBaoTri = new(2027,6,18), TinhTrang = "Hoạt động tốt" },
                    new() { MaTB = "TB17", TenTB = "Máy tập bụng Abdominal Crunch", Loai = "Máy khối", KhuVuc = "Khu Máy khối", NgayNhap = new(2025,7,2), HanBaoTri = new(2027,7,2), TinhTrang = "Cần bảo trì" },
                    new() { MaTB = "TB18", TenTB = "Bao cát đấm bốc Fairtex 1m8", Loai = "Phụ kiện", KhuVuc = "Khu Boxing", NgayNhap = new(2025,8,22), HanBaoTri = new(2027,8,22), TinhTrang = "Hoạt động tốt" },
                    new() { MaTB = "TB19", TenTB = "Bộ thảm tập Yoga & Bóng Pilates", Loai = "Phụ kiện", KhuVuc = "Phòng Yoga", NgayNhap = new(2025,9,15), HanBaoTri = new(2027,9,15), TinhTrang = "Hoạt động tốt" },
                    new() { MaTB = "TB20", TenTB = "Máy phân tích chỉ số cơ thể InBody 270", Loai = "Phụ kiện", KhuVuc = "Quầy lễ tân", NgayNhap = new(2025,10,1), HanBaoTri = new(2027,10,1), TinhTrang = "Hoạt động tốt" }
                ],
                HoaDons =
                [
                    new() { MaHD = "HD20260101", MaHV = "HV009", NoiDung = "Đăng ký Gói 12 Tháng VIP", TongTien = 4500000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,1,5), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260102", MaHV = "HV001", NoiDung = "Gia hạn Gói 6 Tháng", TongTien = 2500000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,1,12), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260103", MaHV = "HV002", NoiDung = "Đăng ký Gói 3 Tháng", TongTien = 1350000, PhuongThuc = "Thẻ", NgayLap = new(2026,1,18), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260104", MaHV = "HV003", NoiDung = "Đăng ký Gói PT 1-1 (12 Buổi)", TongTien = 6000000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,1,25), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260201", MaHV = "HV010", NoiDung = "Đăng ký Gói 6 Tháng", TongTien = 2500000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,2,4), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260202", MaHV = "HV004", NoiDung = "Đăng ký Gói 3 Tháng", TongTien = 1350000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,2,11), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260203", MaHV = "HV005", NoiDung = "Đăng ký Gói Yoga & Zumba", TongTien = 650000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,2,19), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260204", MaHV = "HV006", NoiDung = "Đăng ký Gói 1 Tháng", TongTien = 500000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,2,26), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260301", MaHV = "HV001", NoiDung = "Đăng ký Gói 12 Tháng VIP", TongTien = 4500000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,3,1), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260302", MaHV = "HV011", NoiDung = "Đăng ký Gói Yoga & Zumba", TongTien = 650000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,3,8), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260303", MaHV = "HV007", NoiDung = "Đăng ký Gói 6 Tháng", TongTien = 2500000, PhuongThuc = "Thẻ", NgayLap = new(2026,3,15), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260304", MaHV = "HV008", NoiDung = "Đăng ký Gói PT 1-1 (12 Buổi)", TongTien = 6000000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,3,22), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260401", MaHV = "HV012", NoiDung = "Đăng ký Gói PT 1-1 (12 Buổi)", TongTien = 6000000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,4,5), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260402", MaHV = "HV002", NoiDung = "Gia hạn Gói 3 Tháng", TongTien = 1350000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,4,12), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260403", MaHV = "HV004", NoiDung = "Gia hạn Gói 1 Tháng", TongTien = 500000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,4,20), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260404", MaHV = "HV009", NoiDung = "Đăng ký Gói PT 1-1 (12 Buổi)", TongTien = 6000000, PhuongThuc = "Thẻ", NgayLap = new(2026,4,27), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260501", MaHV = "HV013", NoiDung = "Đăng ký Gói 12 Tháng VIP", TongTien = 4500000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,5,3), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260502", MaHV = "HV005", NoiDung = "Gia hạn Gói Yoga & Zumba", TongTien = 650000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,5,11), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260503", MaHV = "HV010", NoiDung = "Gia hạn Gói 6 Tháng", TongTien = 2500000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,5,18), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260504", MaHV = "HV003", NoiDung = "Gia hạn Gói PT 1-1 (12 Buổi)", TongTien = 6000000, PhuongThuc = "Thẻ", NgayLap = new(2026,5,25), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260601", MaHV = "HV014", NoiDung = "Đăng ký Gói 3 Tháng", TongTien = 1350000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,6,4), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260602", MaHV = "HV011", NoiDung = "Gia hạn Gói Yoga & Zumba", TongTien = 650000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,6,12), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260603", MaHV = "HV006", NoiDung = "Đăng ký Gói 6 Tháng", TongTien = 2500000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,6,19), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260604", MaHV = "HV012", NoiDung = "Gia hạn Gói PT 1-1 (12 Buổi)", TongTien = 6000000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,6,26), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260701", MaHV = "HV002", NoiDung = "Gia hạn Gói 6 Tháng", TongTien = 2500000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,7,5), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260702", MaHV = "HV015", NoiDung = "Đăng ký Gói 6 Tháng", TongTien = 2500000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,7,14), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260703", MaHV = "HV007", NoiDung = "Gia hạn Gói 3 Tháng", TongTien = 1350000, PhuongThuc = "Thẻ", NgayLap = new(2026,7,21), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260704", MaHV = "HV013", NoiDung = "Đăng ký Gói PT 1-1 (12 Buổi)", TongTien = 6000000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,7,28), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260801", MaHV = "HV016", NoiDung = "Đăng ký Gói 12 Tháng VIP", TongTien = 4500000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,8,3), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260802", MaHV = "HV007", NoiDung = "Gia hạn Gói 6 Tháng", TongTien = 2500000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,8,11), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260803", MaHV = "HV014", NoiDung = "Gia hạn Gói 3 Tháng", TongTien = 1350000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,8,19), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260804", MaHV = "HV008", NoiDung = "Gia hạn Gói 6 Tháng", TongTien = 2500000, PhuongThuc = "Thẻ", NgayLap = new(2026,8,26), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260901", MaHV = "HV004", NoiDung = "Đăng ký Gói 3 Tháng", TongTien = 1350000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,9,4), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260902", MaHV = "HV017", NoiDung = "Đăng ký Gói Yoga & Zumba", TongTien = 650000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,9,10), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260903", MaHV = "HV008", NoiDung = "Gia hạn Gói 6 Tháng", TongTien = 2500000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,9,18), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20260904", MaHV = "HV015", NoiDung = "Đăng ký Gói PT 1-1 (12 Buổi)", TongTien = 6000000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,9,25), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20261001", MaHV = "HV018", NoiDung = "Đăng ký Gói PT 1-1 (12 Buổi)", TongTien = 6000000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,10,2), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20261002", MaHV = "HV003", NoiDung = "Gia hạn Gói PT 1-1 (12 Buổi)", TongTien = 6000000, PhuongThuc = "Thẻ", NgayLap = new(2026,10,10), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20261003", MaHV = "HV019", NoiDung = "Đăng ký Gói 6 Tháng", TongTien = 2500000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,10,18), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20261004", MaHV = "HV016", NoiDung = "Gia hạn Gói 3 Tháng", TongTien = 1350000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,10,26), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20261101", MaHV = "HV005", NoiDung = "Gia hạn Gói Yoga & Zumba", TongTien = 650000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,11,1), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20261102", MaHV = "HV020", NoiDung = "Đăng ký Gói 12 Tháng VIP", TongTien = 4500000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,11,10), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20261103", MaHV = "HV021", NoiDung = "Đăng ký Gói 3 Tháng", TongTien = 1350000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,11,20), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20261104", MaHV = "HV018", NoiDung = "Gia hạn Gói PT 1-1 (12 Buổi)", TongTien = 6000000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,11,27), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20261201", MaHV = "HV001", NoiDung = "Đăng ký Gói 12 Tháng VIP", TongTien = 4500000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,12,1), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20261202", MaHV = "HV003", NoiDung = "Đăng ký Gói PT 1-1 (12 Buổi)", TongTien = 6000000, PhuongThuc = "Thẻ", NgayLap = new(2026,12,2), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20261203", MaHV = "HV005", NoiDung = "Gia hạn Gói Yoga & Zumba", TongTien = 650000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,12,4), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20261204", MaHV = "HV004", NoiDung = "Gia hạn Gói 3 Tháng", TongTien = 1350000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,12,6), NguoiLap = "Trần Quốc Khánh", TrangThai = "Chờ xác nhận" },
                    new() { MaHD = "HD20261205", MaHV = "HV008", NoiDung = "Đăng ký Gói 6 Tháng", TongTien = 2500000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,12,7), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20261206", MaHV = "HV022", NoiDung = "Đăng ký Gói 1 Tháng", TongTien = 500000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,12,10), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20261207", MaHV = "HV023", NoiDung = "Đăng ký Gói 6 Tháng", TongTien = 2500000, PhuongThuc = "Chuyển khoản", NgayLap = new(2026,12,12), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20261208", MaHV = "HV024", NoiDung = "Đăng ký Gói PT 1-1 (12 Buổi)", TongTien = 6000000, PhuongThuc = "Thẻ", NgayLap = new(2026,12,14), NguoiLap = "Nguyễn Ngọc Mai", TrangThai = "Đã thanh toán" },
                    new() { MaHD = "HD20261209", MaHV = "HV025", NoiDung = "Đăng ký Gói 3 Tháng", TongTien = 1350000, PhuongThuc = "Tiền mặt", NgayLap = new(2026,12,16), NguoiLap = "Trần Quốc Khánh", TrangThai = "Đã thanh toán" }
                ]
            };
        }
    }
}
