using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using QuanLyVanPhongPham.Class;

namespace QuanLyVanPhongPham.Forms
{
    public partial class frmQuanLyTaiKhoan : Form
    {
        private DataTable dtTaiKhoan;
        private bool DangThem = false;
        private int MaTK = 0;
        public frmQuanLyTaiKhoan()
        {
            InitializeComponent();
            chkHoatDong.Enabled = false;

        }

        //Hàm ResetValues
        private void ResetValues()
        {
            txtTenDN.Clear();
            txtHoTen.Clear();
            txtMatKhau.Clear();
            cboVaiTro.SelectedIndex = -1;
            chkHoatDong.Checked = false;
            MaTK = 0;
        }
        

        //Hàm LoadDataGridView
        private void LoadDataGridView()
        {
            string sql = @"SELECT tk.MaTaiKhoan,
                          tk.TenDangNhap,
                          tk.HoTen,
                          tk.MaVaiTro,
                          vt.TenVaiTro,
                          tk.TrangThai
                   FROM TaiKhoan tk
                   INNER JOIN VaiTro vt
                   ON tk.MaVaiTro = vt.MaVaiTro";

            dtTaiKhoan = Functions.GetDataToTable(sql);

            dgvTaiKhoan.AutoGenerateColumns = false;
            dgvTaiKhoan.DataSource = dtTaiKhoan;
            dgvTaiKhoan.ClearSelection();
        }

        //Hàm NhapMatKhauMoi
        private string NhapMatKhauMoi()
        {
            using (Form frm = new Form())
            {
                frm.Text = "Đặt lại mật khẩu";
                frm.ClientSize = new Size(350, 155);
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.FormBorderStyle = FormBorderStyle.FixedDialog;
                frm.MaximizeBox = false;
                frm.MinimizeBox = false;

                Label lbl = new Label();
                lbl.Text = "Nhập mật khẩu mới:";
                lbl.Location = new Point(20, 20);
                lbl.AutoSize = true;

                TextBox txtMK = new TextBox();
                txtMK.Location = new Point(20, 50);
                txtMK.Width = 310;
                txtMK.PasswordChar = '*';

                Button btnOK = new Button();
                btnOK.Text = "Xác nhận";
                btnOK.Location = new Point(140, 100);
                btnOK.Size = new Size(90, 30);

                Button btnHuy = new Button();
                btnHuy.Text = "Hủy";
                btnHuy.Location = new Point(240, 100);
                btnHuy.Size = new Size(90, 30);
                btnHuy.DialogResult = DialogResult.Cancel;

                btnOK.Click += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(txtMK.Text))
                    {
                        MessageBox.Show("Mật khẩu không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMK.Focus();
                        return;
                    }

                    frm.DialogResult = DialogResult.OK;
                    frm.Close();
                };

                frm.Controls.Add(lbl);
                frm.Controls.Add(txtMK);
                frm.Controls.Add(btnOK);
                frm.Controls.Add(btnHuy);

                frm.AcceptButton = btnOK;
                frm.CancelButton = btnHuy;

                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    return txtMK.Text;
                }

                return null;
            }
        }

        //Kiểm tra quyền
        private bool KiemTraQuyen(string ThaoTac)
        {
            if (!FunctionsLy.CoQuyen("QuanLyTaiKhoan", ThaoTac))
            {
                MessageBox.Show("Bạn không có quyền thực hiện thao tác này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ThietLapTrangThaiBanDau()
        {
            DangThem = false;

            txtTenDN.Enabled = false;
            txtHoTen.Enabled = false;
            txtMatKhau.Enabled = false;
            cboVaiTro.Enabled = false;

            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;
            btnDatLaiMK.Enabled = false;
            btnKhoaMo.Enabled = false;
            btnXoa.Enabled = false;
            btnDong.Enabled = true;

            dgvTaiKhoan.Enabled = true;
            dgvTaiKhoan.ClearSelection();
        }

        private void frmQuanLyTaiKhoan_Load(object sender, EventArgs e)
        {
            if (!KiemTraQuyen("TraCuu"))
            {
                this.Close();
                return;
            }

            try
            {
                lblNguoiDung.Text = FunctionsLy.TenDangNhap;
                lnkDangXuat.Click += mnuDangXuat_Click;

                Functions.FillCombo("SELECT MaVaiTro, TenVaiTro FROM VaiTro", cboVaiTro, "MaVaiTro", "TenVaiTro");
                LoadDataGridView();
                ResetValues();
                ThietLapTrangThaiBanDau();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //1. Nút Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen("Them"))
            {
                return;
            }

            ResetValues();
            DangThem = true;

            txtTenDN.Enabled = true;
            txtHoTen.Enabled = true;
            txtMatKhau.Enabled = true;
            cboVaiTro.Enabled = true;

            chkHoatDong.Checked = true;

            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnDatLaiMK.Enabled = false;
            btnKhoaMo.Enabled = false;
            btnLuu.Enabled = true;
            btnBoQua.Enabled = true;

            dgvTaiKhoan.Enabled = false;

            txtTenDN.Focus();
        }

        //Chọn dòng trong DataGridView
        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!KiemTraQuyen("TraCuu"))
            {
                return;
            }
            if (e.RowIndex < 0 || dgvTaiKhoan.Rows[e.RowIndex].DataBoundItem == null)
            {
                return;
            }

            // Lấy dữ liệu của dòng được chọn
            DataRowView row = (DataRowView)dgvTaiKhoan.Rows[e.RowIndex].DataBoundItem;
            MaTK = Convert.ToInt32(row["MaTaiKhoan"]);
            txtTenDN.Text = row["TenDangNhap"].ToString();
            txtHoTen.Text = row["HoTen"].ToString();
            cboVaiTro.SelectedValue = row["MaVaiTro"].ToString();
            chkHoatDong.Checked = Convert.ToBoolean(row["TrangThai"]);
            txtMatKhau.Clear();

            btnSua.Enabled = true;
            btnDatLaiMK.Enabled = true;
            btnLuu.Enabled = false;
            btnBoQua.Enabled = false;

            btnKhoaMo.Enabled = MaTK != FunctionsLy.MaTaiKhoan;
            btnXoa.Enabled = MaTK != FunctionsLy.MaTaiKhoan;
        }

        //2. Nút Sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen("Sua"))
            {
                return;
            }
            if (MaTK == 0)
            {
                MessageBox.Show("Bạn chưa chọn tài khoản cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DangThem = false;

            txtTenDN.Enabled = false;
            txtMatKhau.Enabled = false;
            txtHoTen.Enabled = true;
            chkHoatDong.Enabled = false;

            if (MaTK == FunctionsLy.MaTaiKhoan)
            {
                cboVaiTro.Enabled = false;
            }
            else
            {
                cboVaiTro.Enabled = true;
            }

            btnThem.Enabled = false;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            btnDatLaiMK.Enabled = false;
            btnKhoaMo.Enabled = false;

            btnLuu.Enabled = true;
            btnBoQua.Enabled = true;

            dgvTaiKhoan.Enabled = false;

            txtHoTen.Focus();
        }

        //3. Nút Lưu
        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (DangThem == true)
            {
                if (!KiemTraQuyen("Them"))
                    return;
            }
            else
            {
                if (!KiemTraQuyen("Sua"))
                    return;
            }
            if (txtTenDN.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDN.Focus();
                return;
            }

            if (txtHoTen.Text.Trim() == "")
            {
                MessageBox.Show("Bạn chưa nhập họ tên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            if (cboVaiTro.SelectedIndex == -1)
            {
                MessageBox.Show("Bạn chưa chọn vai trò!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboVaiTro.Focus();
                return;
            }

            if (DangThem == true &&
                string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                MessageBox.Show("Bạn chưa nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return;
            }
            string TenDN = txtTenDN.Text.Trim();
            string HoTen = txtHoTen.Text.Trim();
            string MatKhau = txtMatKhau.Text;
            string MaVT = cboVaiTro.SelectedValue.ToString();

            string sql;
            try
            {
                if (DangThem == true)
                {
                    // Kiểm tra trùng tên đăng nhập
                    sql = @"SELECT TenDangNhap FROM TaiKhoan WHERE TenDangNhap = @TenDN";

                    if (Functions.CheckKey(sql,
                        new SqlParameter("@TenDN", TenDN)))
                    {
                        MessageBox.Show("Tên đăng nhập đã tồn tại!");
                        txtTenDN.Focus();
                        return;
                    }

                    // Băm mật khẩu
                    string hashMatKhau = FunctionsLy.BamMatKhau(MatKhau);

                    // Thêm tài khoản
                    sql = @"INSERT INTO TaiKhoan (TenDangNhap, HoTen, MatKhauHash, MaVaiTro, TrangThai)
                    VALUES (@TenDN, @HoTen, @MatKhauHash, @MaVT, 1)";

                    Functions.RunSql(sql,
                        new SqlParameter("@TenDN", TenDN),
                        new SqlParameter("@HoTen", HoTen),
                        new SqlParameter("@MatKhauHash", hashMatKhau),
                        new SqlParameter("@MaVT", MaVT));

                    MessageBox.Show("Thêm tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                else
                {
                    // Kiểm tra tài khoản cần sửa
                    if (MaTK == 0)
                    {
                        MessageBox.Show("Bạn chưa chọn tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Chặn Admin tự thay đổi vai trò
                    if (MaTK == FunctionsLy.MaTaiKhoan &&
                        MaVT != FunctionsLy.MaVaiTro)
                    {
                        MessageBox.Show("Bạn không được tự đổi vai trò!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Cập nhật thông tin
                    sql = @"UPDATE TaiKhoan SET HoTen = @HoTen,
                                                MaVaiTro = @MaVT
                                                WHERE MaTaiKhoan = @MaTK";

                    int KetQua = Functions.RunSql(sql,
                        new SqlParameter("@HoTen", HoTen),
                        new SqlParameter("@MaVT", MaVT),
                        new SqlParameter("@MaTK", MaTK));

                    if (KetQua == 0)
                    {
                        MessageBox.Show("Không tìm thấy tài khoản cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Cập nhật họ tên trong phiên nếu sửa chính mình
                    if (MaTK == FunctionsLy.MaTaiKhoan)
                    {
                        FunctionsLy.HoTen = HoTen;
                    }

                    MessageBox.Show("Sửa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadDataGridView();
                ResetValues();
                ThietLapTrangThaiBanDau();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //4. Nút Bỏ qua
        private void btnBoQua_Click(object sender, EventArgs e)
        {
            // Kiểm tra quyền
            if (!KiemTraQuyen("TraCuu"))
            {
                return;
            }

            // Xóa thông tin đang nhập
            ResetValues();
            ThietLapTrangThaiBanDau();
        }

        //5. Nút Đặt lại mật khẩu
        private void btnDatLaiMK_Click(object sender, EventArgs e)
        {
            // Kiểm tra quyền
            if (!KiemTraQuyen("DatLaiMatKhau"))
            {
                return;
            }

            // Kiểm tra đã chọn tài khoản chưa
            if (MaTK == 0)
            {
                MessageBox.Show("Bạn chưa chọn tài khoản!",
                    "Thông báo", MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Nhập mật khẩu mới
            string MatKhauMoi = NhapMatKhauMoi();

            // Kiểm tra người dùng có hủy thao tác không
            if (MatKhauMoi == null)
            {
                return;
            }

            // Xác nhận đặt lại mật khẩu
            if (MessageBox.Show(
                "Bạn có muốn đặt lại mật khẩu cho tài khoản "
                + txtTenDN.Text + " không?",
                "Thông báo", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Băm mật khẩu mới
                string hashMatKhau =
                    FunctionsLy.BamMatKhau(MatKhauMoi);

                // Cập nhật mật khẩu
                string sql = @"UPDATE TaiKhoan
                       SET MatKhauHash = @MatKhauHash
                       WHERE MaTaiKhoan = @MaTK";

                int KetQua = Functions.RunSql(sql,
                    new SqlParameter("@MatKhauHash", hashMatKhau),
                    new SqlParameter("@MaTK", MaTK));

                if (KetQua == 0)
                {
                    MessageBox.Show("Không tìm thấy tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Đặt lại mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //6. Nút Khóa/Mở
        private void btnKhoaMo_Click(object sender, EventArgs e)
        {
            // Kiểm tra quyền
            if (!KiemTraQuyen("KhoaMo"))
            {
                return;
            }

            // Kiểm tra đã chọn tài khoản chưa
            if (MaTK == 0)
            {
                MessageBox.Show("Bạn chưa chọn tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Chặn Admin tự khóa tài khoản
            if (MaTK == FunctionsLy.MaTaiKhoan)
            {
                MessageBox.Show(
                    "Bạn không được tự khóa tài khoản đang đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Xác định trạng thái mới
            int TrangThaiMoi;
            string ThaoTac;

            if (chkHoatDong.Checked == true)
            {
                TrangThaiMoi = 0;
                ThaoTac = "khóa";
            }
            else
            {
                TrangThaiMoi = 1;
                ThaoTac = "mở khóa";
            }

            // Xác nhận thao tác
            DialogResult KetQua = MessageBox.Show("Bạn có muốn " + ThaoTac + " tài khoản " + txtTenDN.Text + " không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (KetQua != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Cập nhật trạng thái tài khoản
                string sql = @"UPDATE TaiKhoan
                       SET TrangThai = @TrangThai
                       WHERE MaTaiKhoan = @MaTK";

                int SoDong = Functions.RunSql(sql,
                    new SqlParameter("@TrangThai", TrangThaiMoi),
                    new SqlParameter("@MaTK", MaTK));

                if (SoDong == 0)
                {
                    MessageBox.Show("Không tìm thấy tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Cập nhật trạng thái thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Tải lại dữ liệu
                LoadDataGridView();
                ResetValues();

                // Khóa các nút cần chọn tài khoản
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                btnKhoaMo.Enabled = false;
                btnDatLaiMK.Enabled = false;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //7. Nút Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen("Xoa"))
            {
                return;
            }

            // Kiểm tra đã chọn tài khoản chưa
            if (MaTK == 0)
            {
                MessageBox.Show("Bạn chưa chọn tài khoản cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Chặn Admin tự xóa tài khoản
            if (MaTK == FunctionsLy.MaTaiKhoan)
            {
                MessageBox.Show(
                    "Bạn không được tự xóa tài khoản đang đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Xác nhận xóa
            DialogResult KetQua = MessageBox.Show("Bạn có muốn xóa tài khoản " + txtTenDN.Text + " không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (KetQua != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Xóa tài khoản
                string sql = @"DELETE FROM TaiKhoan
                       WHERE MaTaiKhoan = @MaTK";

                int SoDong = Functions.RunSqlDel(sql,
                    new SqlParameter("@MaTK", MaTK));

                if (SoDong == 0)
                {
                    MessageBox.Show("Không tìm thấy tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Tải lại dữ liệu
                LoadDataGridView();
                ResetValues();

                // Thiết lập trạng thái các nút
                btnThem.Enabled = true;
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                btnKhoaMo.Enabled = false;
                btnDatLaiMK.Enabled = false;
                btnLuu.Enabled = false;
                btnBoQua.Enabled = false;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không thể xóa tài khoản: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        //8. Nút Đóng
        private void btnDong_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đóng trang không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                FunctionsLy.DangXuat();
                this.Close();
            }
        }
    }
}
