using System.Data;
using System.Data.SqlClient;
using QuanLyVanPhongPham.Class;

namespace QuanLyVanPhongPham
{
    /// <summary>
    /// Lớp cầu nối CSDL và phân quyền cho 3 form danh mục của Quốc Tùng (frmSanPham, frmLoaiHang, frmDonViTinh).
    /// Dùng chung kết nối SQL của lớp Functions và phiên đăng nhập từ FunctionsQTung.
    /// </summary>
    internal static class DanhMucDb
    {
        public static void KhoiTaoPhien()
        {
            // Phiên đăng nhập được lấy trực tiếp từ frmDangNhap / FunctionsQTung
        }

        public static bool CoQuyenHienThi(params string[] cacVaiTro)
        {
            return FunctionsQTung.CoQuyen(cacVaiTro);
        }

        public static bool YeuCauQuyen(string tenChucNang, params string[] cacVaiTro)
        {
            return FunctionsQTung.YeuCauQuyen(tenChucNang, cacVaiTro);
        }

        public static DataTable GetDataToTable(string sql, SqlParameter[] prms)
        {
            return Functions.GetDataToTable(sql, prms);
        }

        public static void RunSql(string sql, SqlParameter[] prms)
        {
            Functions.RunSql(sql, prms);
        }
    }
}
