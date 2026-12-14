using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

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
        public static string ConnectionString { get; } =
            @"Server=.\SQLEXPRESS;Database=QLGYM_DB;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection() => new(ConnectionString);

        public static string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }

        public static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
            using var da = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
            return cmd.ExecuteNonQuery();
        }

        public static object? Scalar(string sql, params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
            return cmd.ExecuteScalar();
        }

        public static string NextCode(string table, string column, string prefix, int digits = 2)
        {
            string sql = $"SELECT MAX({column}) FROM {table} WHERE {column} LIKE @p";
            var val = Scalar(sql, new SqlParameter("@p", prefix + "%"))?.ToString();
            int next = 1;
            if (!string.IsNullOrEmpty(val) && val.Length > prefix.Length &&
                int.TryParse(val[prefix.Length..], out int num))
            {
                next = num + 1;
            }
            return prefix + next.ToString($"D{digits}");
        }
    }
}
