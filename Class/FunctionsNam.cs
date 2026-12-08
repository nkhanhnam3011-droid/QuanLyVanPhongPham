using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyVanPhongPham.Class
{
    public static class FunctionsNam
    {
        // Lưu thông tin phiên đăng nhập hiện tại (mặc định khi chạy test lẻ)
        public static string CurrentUserId = "1";
        public static string CurrentUsername = "banhang";
        public static string CurrentRole = "BANHANG";

        // 1. Đồng bộ thông tin phiên đăng nhập từ form Đăng nhập
        public static void SetPhienDangNhap(int maTaiKhoan, string tenDangNhap, string hoTen, string maVaiTro)
        {
            CurrentUserId = maTaiKhoan.ToString();
            CurrentUsername = tenDangNhap;
            CurrentRole = maVaiTro;
        }

        // 2. Lấy mã người lập dạng số nguyên (an toàn khi test lẻ chưa qua frmDangNhap)
        public static int LayMaNguoiLap()
        {
            if (int.TryParse(CurrentUserId, out int uid) && uid > 0)
                return uid;
            return 1;
        }

        // 3. Kiểm tra quyền theo vai trò (kiểu DTung - hỗ trợ cả mã DB lẫn tên tiếng Việt)
        public static bool CoQuyen(params string[] danhSachVaiTro)
        {
            if (danhSachVaiTro == null || string.IsNullOrWhiteSpace(CurrentRole))
                return false;

            string role = CurrentRole.Trim();
            foreach (string vaiTro in danhSachVaiTro)
            {
                if (string.IsNullOrWhiteSpace(vaiTro)) continue;
                string vt = vaiTro.Trim();

                if (string.Equals(role, vt, StringComparison.OrdinalIgnoreCase))
                    return true;

                if ((role.Equals("ADMIN", StringComparison.OrdinalIgnoreCase) && vt.Equals("Admin", StringComparison.OrdinalIgnoreCase)) ||
                    (role.Equals("Admin", StringComparison.OrdinalIgnoreCase) && vt.Equals("ADMIN", StringComparison.OrdinalIgnoreCase)) ||
                    (role.Equals("BANHANG", StringComparison.OrdinalIgnoreCase) && vt.Equals("Nhân viên bán hàng", StringComparison.OrdinalIgnoreCase)) ||
                    (role.Equals("Nhân viên bán hàng", StringComparison.OrdinalIgnoreCase) && vt.Equals("BANHANG", StringComparison.OrdinalIgnoreCase)))
                    return true;
            }
            return false;
        }

        // 4. Kiểm tra quyền ngay tại tầng xử lý và hiện thông báo chặn nếu không hợp lệ
        public static bool YeuCauQuyen(string tenThaoTac, params string[] danhSachVaiTro)
        {
            if (CoQuyen(danhSachVaiTro))
                return true;

            MessageBox.Show("Bạn không có quyền thực hiện thao tác: " + tenThaoTac + "!",
                "Chặn quyền", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return false;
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