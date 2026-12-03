using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyVanPhongPham.Class
{
    public static class functionNam
    {
        public static string CurrentUserId = "";
        public static string CurrentUsername = "banhang";
        public static string CurrentRole = "Nhân viên bán hàng";

        public static bool CoQuyen(params string[] roles)
        {
            if (string.IsNullOrWhiteSpace(CurrentRole) || roles == null || roles.Length == 0)
                return false;

            foreach (string r in roles)
            {
                if (string.Equals(CurrentRole.Trim(), r.Trim(), StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        public static string TaoMaTuDong(string tienTo, string tenBang, string tenCotMa)
        {
            if (Functions.Conn == null || Functions.Conn.State != ConnectionState.Open)
                Functions.Connect();

            string sql = $"SELECT TOP 1 {tenCotMa} FROM {tenBang} WHERE {tenCotMa} LIKE @Prefix ORDER BY {tenCotMa} DESC";
            using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn))
            {
                cmd.Parameters.AddWithValue("@Prefix", tienTo + "%");
                object val = cmd.ExecuteScalar();

                if (val == null || val == DBNull.Value)
                    return tienTo + "001";

                string maCuoi = val.ToString();
                if (maCuoi.Length > tienTo.Length && int.TryParse(maCuoi.Substring(tienTo.Length), out int so))
                    return tienTo + (so + 1).ToString("D3");

                return tienTo + DateTime.Now.ToString("HHmmss");
            }
        }

        public static int TinhChietKhau(int soLuong)
        {
            if (soLuong >= 50) return 10;
            if (soLuong >= 10) return 5;
            return 0;
        }
    }
}