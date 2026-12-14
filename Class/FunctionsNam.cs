using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyVanPhongPham.Class
{
    public static class FunctionsNam
    {
        // 1. Lưu phiên đăng nhập & phân quyền (nhận từ frmDangNhap qua FunctionsLy)
        public static int MaTaiKhoanHienTai { get; private set; }
        public static string TenDangNhapHienTai { get; private set; } = "";
        public static string HoTenHienTai { get; private set; } = "";
        public static string MaVaiTroHienTai { get; private set; } = "";

        public static void SetPhienDangNhap(int maTaiKhoan, string tenDangNhap, string hoTen, string maVaiTro)
        {
            MaTaiKhoanHienTai = maTaiKhoan;
            TenDangNhapHienTai = tenDangNhap;
            HoTenHienTai = hoTen;
            MaVaiTroHienTai = maVaiTro;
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

        // 2. Lấy mã người lập dạng số nguyên
        public static int LayMaNguoiLap()
        {
            if (MaTaiKhoanHienTai > 0)
                return MaTaiKhoanHienTai;
            return 1;
        }

        // 5. Tự sinh mã chứng từ nối tiếp (BG001, DB001...)
        public static string TaoMaTuDong(string tienTo, string tenBang, string tenCotMa)
        {
            string sql = $"SELECT TOP 1 {tenCotMa} FROM {tenBang} WHERE {tenCotMa} LIKE @Prefix ORDER BY {tenCotMa} DESC";
            string maCuoi = Functions.GetFieldValues(sql, new SqlParameter("@Prefix", tienTo + "%"));

            if (string.IsNullOrWhiteSpace(maCuoi))
                return tienTo + "001";

            if (maCuoi.Length > tienTo.Length && int.TryParse(maCuoi.Substring(tienTo.Length), out int so))
                return tienTo + (so + 1).ToString("D3");

            return tienTo + DateTime.Now.ToString("HHmmss");
        }

        // 6. Tính % chiết khấu theo ngưỡng số lượng: <10 -> 0%, 10..49 -> 5%, >=50 -> 10%
        public static int TinhChietKhau(int soLuong)
        {
            if (soLuong >= 50) return 10;
            if (soLuong >= 10) return 5;
            return 0;
        }

        // 7. Hộp thoại nhỏ nhập lý do hủy dùng chung cho Báo giá & Đơn bán
        public static string NhapLyDoHuy(string tieuDe = "Nhập lý do hủy")
        {
            using (Form prompt = new Form())
            {
                prompt.Width = 420;
                prompt.Height = 165;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.Text = tieuDe;
                prompt.StartPosition = FormStartPosition.CenterParent;
                prompt.MaximizeBox = false;
                prompt.MinimizeBox = false;

                Label lbl = new Label { Left = 14, Top = 14, Width = 380, Text = "Lý do hủy (bắt buộc):" };
                TextBox txt = new TextBox { Left = 14, Top = 40, Width = 376 };
                Button btnOk = new Button { Text = "Xác nhận", Left = 220, Width = 80, Top = 80, DialogResult = DialogResult.OK };
                Button btnCancel = new Button { Text = "Đóng", Left = 310, Width = 80, Top = 80, DialogResult = DialogResult.Cancel };

                prompt.Controls.AddRange(new Control[] { lbl, txt, btnOk, btnCancel });
                prompt.AcceptButton = btnOk;
                prompt.CancelButton = btnCancel;

                return prompt.ShowDialog() == DialogResult.OK ? txt.Text : null;
            }
        }
    }
}
