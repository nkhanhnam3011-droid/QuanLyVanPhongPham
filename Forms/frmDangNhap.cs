using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using QuanLyVanPhongPham.Class;

namespace QuanLyVanPhongPham.Forms
{
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            txtTenDN.Clear();   
            txtMatKhau.Clear();
            txtTenDN.Focus();
            txtMatKhau.PasswordChar = '*';
            this.AcceptButton = btnDangNhap;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu nhập vào
            if (txtTenDN.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDN.Focus();
                return;
            }

            if (txtMatKhau.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập mật khẩu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return;
            }

            // Lấy thông tin tài khoản từ cơ sở dữ liệu
            string TenDN = txtTenDN.Text.Trim();
            string MatKhau = txtMatKhau.Text;

            DataTable dt;
            try
            {
                // Tự cập nhật hash mật khẩu mẫu "123" nếu DB vẫn đang giữ chuỗi placeholder
                Class.FunctionsLy.DamBaoMatKhauMau();
                dt = Class.FunctionsLy.Laytaikhoan(TenDN);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kiểm tra nếu không tìm thấy tài khoản
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Tài khoản không tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDN.Clear();
                txtTenDN.Focus();
                return;
            }

            DataRow tk = dt.Rows[0];

            //Lấy thông tin mật khẩu, trạng thái & vai trò từ cơ sở dữ liệu
            string hashMatKhau = tk["MatKhauHash"].ToString();
            int TrangThai = Convert.ToInt32(tk["TrangThai"]);
            string tenHienThi = tk["TenDangNhap"].ToString();

            // Kiểm tra mật khẩu
            if (!Class.FunctionsLy.KiemTraMatKhau(MatKhau, hashMatKhau))
            {
                MessageBox.Show("Mật khẩu không đúng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Clear();
                txtMatKhau.Focus();
                return;
            }

            //Kiểm tra trạng thái
            if (TrangThai == 0)
            {
                MessageBox.Show("Tài khoản đã bị khóa! Vui lòng liên hệ quản trị viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Đăng nhập thành công
            MessageBox.Show("Đăng nhập thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Lưu thông tin phiên đăng nhập
            Class.FunctionsLy.LuuPhienDangNhap(
                Convert.ToInt32(tk["MaTaiKhoan"]),
                tk["TenDangNhap"].ToString(),
                tk["HoTen"].ToString(),
                tk["MaVaiTro"].ToString()
            );

            // Ẩn Form đăng nhập
            this.Hide();

            // Mở Form trang chủ
            using (frmTrangChu mainForm = new frmTrangChu(tenHienThi))
            {
                mainForm.ShowDialog();
            }

            // Xóa phiên đăng nhập
            Class.FunctionsLy.DangXuat();
            if (this.IsDisposed || this.Disposing)
                return;

            // Xóa thông tin đã nhập
            txtTenDN.Clear();
            txtMatKhau.Clear();

            // Hiển thị lại Form đăng nhập
            this.Show();
            txtTenDN.Focus();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
