using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyVanPhongPham.Forms
{
    public partial class frmKhachHang : Form
    {
        public frmKhachHang()
        {
            InitializeComponent();
<<<<<<< Updated upstream
=======
            Load += frmKhachHang_Load;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnTimKiem.Click += btnTimKiem_Click;
            dgvKhachHang.CellClick += dgvKhachHang_CellClick;
        }

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            lblNguoiDung.Text = FunctionsVietAnh.TenDangNhapHienTai;
            lnkDangXuat.Click += lnkDangXuat_Click;

            if (!FunctionsVietAnh.YeuCauQuyen("mở Quản lý Khách hàng", "ADMIN", "BANHANG", "KETOAN"))
            {
                Close();
                return;
            }

            PhanQuyenMenu();
            CapNhatQuyen();
            LoadDanhSach();
        }

        private void CapNhatQuyen()
        {
            bool coQuyenSua = FunctionsVietAnh.CoQuyen("ADMIN", "BANHANG");
            txtMaKH.ReadOnly = !coQuyenSua;
            txtTenKH.ReadOnly = !coQuyenSua;
            txtDiaChi.ReadOnly = !coQuyenSua;
            txtDienThoai.ReadOnly = !coQuyenSua;
            chkTrangThai.Enabled = coQuyenSua;

            btnThem.Enabled = coQuyenSua;
            btnSua.Enabled = coQuyenSua;
            btnXoa.Enabled = coQuyenSua;
        }

        private void LoadDanhSach(string tuKhoa = "")
        {
            const string sql = @"SELECT MaKH AS [Mã KH], TenKH AS [Tên khách hàng],
                DiaChi AS [Địa chỉ], DienThoai AS [Điện thoại],
                CASE WHEN TrangThai = 1 THEN N'Đang hoạt động' ELSE N'Ngừng hoạt động' END AS [Trạng thái]
                FROM KhachHang
                WHERE MaKH LIKE @q OR TenKH LIKE @q OR ISNULL(DienThoai, '') LIKE @q
                ORDER BY MaKH";
            try
            {
                dgvKhachHang.DataSource = Functions.GetDataToTable(
                    sql, new SqlParameter("@q", "%" + tuKhoa.Trim() + "%"));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách khách hàng: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private SqlParameter[] TaoThamSo()
        {
            return new[]
            {
                new SqlParameter("@ma", txtMaKH.Text.Trim()),
                new SqlParameter("@ten", txtTenKH.Text.Trim()),
                new SqlParameter("@dc", string.IsNullOrWhiteSpace(txtDiaChi.Text) ? (object)DBNull.Value : txtDiaChi.Text.Trim()),
                new SqlParameter("@dt", string.IsNullOrWhiteSpace(txtDienThoai.Text) ? (object)DBNull.Value : txtDienThoai.Text.Trim()),
                new SqlParameter("@tt", chkTrangThai.Checked)
            };
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!FunctionsVietAnh.YeuCauQuyen("thêm khách hàng", "ADMIN", "BANHANG"))
                return;

            if (string.IsNullOrWhiteSpace(txtMaKH.Text) || string.IsNullOrWhiteSpace(txtTenKH.Text))
            {
                MessageBox.Show("Vui lòng nhập mã và tên khách hàng.");
                return;
            }
            try
            {
                Functions.RunSql("INSERT INTO KhachHang(MaKH, TenKH, DiaChi, DienThoai, TrangThai) VALUES(@ma, @ten, @dc, @dt, @tt)", TaoThamSo());
                MessageBox.Show("Thêm khách hàng thành công.");
                LoadDanhSach();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể thêm khách hàng: " + ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!FunctionsVietAnh.YeuCauQuyen("sửa khách hàng", "ADMIN", "BANHANG"))
                return;

            if (string.IsNullOrWhiteSpace(txtMaKH.Text))
            {
                MessageBox.Show("Chọn khách hàng cần sửa.");
                return;
            }
            if (txtMaKH.Text.Trim().ToUpper() == "KHLE" && !chkTrangThai.Checked)
            {
                MessageBox.Show("Không thể ngừng hoạt động tài khoản khách mặc định 'Khách lẻ' (KHLE)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                Functions.RunSql("UPDATE KhachHang SET TenKH=@ten, DiaChi=@dc, DienThoai=@dt, TrangThai=@tt WHERE MaKH=@ma", TaoThamSo());
                MessageBox.Show("Cập nhật khách hàng thành công.");
                LoadDanhSach();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể cập nhật khách hàng: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!FunctionsVietAnh.YeuCauQuyen("xóa khách hàng", "ADMIN", "BANHANG"))
                return;

            if (string.IsNullOrWhiteSpace(txtMaKH.Text))
            {
                MessageBox.Show("Chọn khách hàng cần xóa.");
                return;
            }
            if (txtMaKH.Text.Trim().ToUpper() == "KHLE")
            {
                MessageBox.Show("Không thể xóa khách hàng mặc định 'Khách lẻ' (KHLE)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa khách hàng này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                Functions.RunSql("DELETE FROM KhachHang WHERE MaKH=@ma", new SqlParameter("@ma", txtMaKH.Text.Trim()));
                MessageBox.Show("Đã xóa khách hàng.");
                LoadDanhSach();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa khách hàng (có thể đã phát sinh báo giá hoặc đơn bán): " + ex.Message);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDanhSach(txtTimKiem.Text);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoi();
            LoadDanhSach();
        }

        private void LamMoi()
        {
            txtMaKH.Enabled = true;
            txtMaKH.Clear();
            txtTenKH.Clear();
            txtDiaChi.Clear();
            txtDienThoai.Clear();
            txtTimKiem.Clear();
            chkTrangThai.Checked = true;
            txtMaKH.Focus();
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
            txtMaKH.Text = Convert.ToString(row.Cells["Mã KH"].Value);
            txtTenKH.Text = Convert.ToString(row.Cells["Tên khách hàng"].Value);
            txtDiaChi.Text = Convert.ToString(row.Cells["Địa chỉ"].Value);
            txtDienThoai.Text = Convert.ToString(row.Cells["Điện thoại"].Value);
            chkTrangThai.Checked = Convert.ToString(row.Cells["Trạng thái"].Value) == "Đang hoạt động";
            txtMaKH.Enabled = false;
        }

        // Phân quyền thanh menu và đăng xuất (giống Đ Tùng)
        private void PhanQuyenMenu()
        {
            mnuTaiKhoan.Visible = FunctionsVietAnh.CoQuyen("ADMIN");
            mnuKhachHang.Visible = FunctionsVietAnh.CoQuyen("ADMIN", "BANHANG", "KETOAN");
            mnuNhaCungCap.Visible = FunctionsVietAnh.CoQuyen("ADMIN", "KHO", "KETOAN");
            mnuBaoGia.Visible = FunctionsVietAnh.CoQuyen("ADMIN", "BANHANG", "KETOAN");
            mnuPhieuNhap.Visible = FunctionsVietAnh.CoQuyen("ADMIN", "KHO", "KETOAN");
            mnuBCDoanhThu.Visible = FunctionsVietAnh.CoQuyen("ADMIN", "KETOAN");
        }

        private void lnkDangXuat_Click(object sender, EventArgs e)
        {
            if (this.Owner is frmTrangChu)
            {
                mnuDangXuat.PerformClick();
                return;
            }

            if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                FunctionsLy.DangXuat();
                Close();
            }
>>>>>>> Stashed changes
        }
    }
}
