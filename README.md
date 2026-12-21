# Hệ thống Quản lý Phòng Gym (QLGYM)

## Thông tin sinh viên
- **Họ và tên:** Thái Trần Minh Hưng
- **MSSV:** 6551071038

## Mô tả ngắn gọn
**Hệ thống Quản lý Phòng Gym (QLGYM)** là ứng dụng desktop xây dựng trên nền tảng **C# / .NET 10 (Windows Forms)** nhằm hỗ trợ quản lý toàn diện hoạt động vận hành của phòng tập gym, từ quản lý hội viên, gói tập, điểm danh (check-in), huấn luyện viên, nhân viên, trang thiết bị cho đến hóa đơn thanh toán và báo cáo thống kê.

## Danh sách các chức năng dự kiến
1. **Đăng nhập & Phân quyền:** Xác thực tài khoản người dùng (Quản trị viên, Nhân viên) trước khi truy cập hệ thống.
2. **Tổng quan (Dashboard):** Hiển thị các chỉ số hoạt động chính của phòng gym (số hội viên, lượt check-in, doanh thu, tình trạng gói tập).
3. **Điểm danh (Check-in):** Ghi nhận và kiểm tra lượt ra/vào của hội viên theo thời gian thực, kiểm tra trạng thái hiệu lực gói tập.
4. **Quản lý hội viên:** Thêm, sửa, xóa, tìm kiếm thông tin hội viên và xem hồ sơ chi tiết hội viên.
5. **Quản lý gói tập:** Thiết lập và quản lý các gói tập (thời hạn, giá gói, quyền lợi đi kèm).
6. **Quản lý huấn luyện viên (PT):** Quản lý danh sách huấn luyện viên, thông tin liên hệ và lịch phân công hướng dẫn.
7. **Quản lý nhân viên:** Quản lý hồ sơ, vai trò và thông tin làm việc của nhân viên phòng tập.
8. **Quản lý thiết bị:** Theo dõi danh mục máy móc, thiết bị tập luyện và tình trạng bảo trì.
9. **Quản lý hóa đơn:** Lập hóa đơn đăng ký/gia hạn gói tập, theo dõi lịch sử thanh toán và doanh thu.
10. **Báo cáo & Thống kê:** Tổng hợp báo cáo doanh thu, lượng hội viên mới, tần suất check-in theo khoảng thời gian.
11. **Cài đặt hệ thống:** Cấu hình thông tin phòng gym và các thiết lập vận hành chung của ứng dụng.

## Hướng dẫn chạy dự án

### Cách 1: Chạy trực tiếp file đã đóng gói (`.exe`)
1. Mở thư mục `QLGYM\QLGYM\bin\Release\net10.0-windows\publish\`
2. Nhấp đúp vào file **`QLGYM.exe`** để khởi chạy ứng dụng (yêu cầu máy có cài sẵn [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0)).
3. Ứng dụng sử dụng file **`gym_data.json`** (tự động tạo cùng thư mục với `QLGYM.exe` khi chạy lần đầu) để lưu trữ toàn bộ dữ liệu, **không cần cài đặt SQL Server**.

### Cách 2: Chạy từ mã nguồn
1. Mở file `QLGYM\QLGYM.slnx` bằng **Visual Studio 2022/2026** (hoặc chạy lệnh `dotnet run --project QLGYM\QLGYM\QLGYM.csproj`).
2. Nhấn **F5** để biên dịch và chạy ứng dụng.

### Tài khoản đăng nhập mặc định
- **Tên đăng nhập:** `admin`
- **Mật khẩu:** `123456`
