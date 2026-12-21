using System.Security.Cryptography;
using System.Text;

namespace QLGYM.Data
{
    public static class SessionContext
    {
        public static string MaNV { get; set; } = "NV01";
        public static string Username { get; set; } = "admin";
        public static string HoTen { get; set; } = "Thái Trần Minh Hùng";
        public static string VaiTro { get; set; } = "Admin";
    }

    public static class DbHelper
    {
        public static string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }
    }
}
