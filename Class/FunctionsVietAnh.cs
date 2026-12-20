using System;
using System.Windows.Forms;

namespace QuanLyVanPhongPham.Class
{
    public static class FunctionsVietAnh
    {
        public static int MaTaiKhoanHienTai
        {
            get { return FunctionsLy.MaTaiKhoan; }
        }

        public static string TenDangNhapHienTai
        {
            get { return FunctionsLy.TenDangNhap ?? ""; }
        }

        public static string HoTenHienTai
        {
            get { return FunctionsLy.HoTen ?? ""; }
        }

        public static string MaVaiTroHienTai
        {
            get { return FunctionsLy.MaVaiTro ?? ""; }
        }

        public static bool CoQuyen(params string[] danhSachVaiTro)
        {
            if (danhSachVaiTro == null || string.IsNullOrWhiteSpace(MaVaiTroHienTai))
                return false;

            foreach (string vaiTro in danhSachVaiTro)
            {
                if (!string.IsNullOrWhiteSpace(vaiTro) &&
                    string.Equals(MaVaiTroHienTai.Trim(), vaiTro.Trim(), StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        // Kiểm tra quyền ngay trong mã lệnh xử lý
        public static bool YeuCauQuyen(string tenThaoTac, params string[] danhSachVaiTro)
        {
            if (CoQuyen(danhSachVaiTro))
                return true;

            MessageBox.Show("Bạn không có quyền thực hiện thao tác: " + tenThaoTac + "!", "Chặn quyền", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return false;
        }
    }
}
