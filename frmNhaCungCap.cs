using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyVanPhongPham.Class;

namespace QuanLyVanPhongPham.Forms
{
    public partial class frmNhaCungCap : Form
    {
        public frmNhaCungCap() { InitializeComponent(); Load += frmNhaCungCap_Load; btnThem.Click += btnThem_Click; btnSua.Click += btnSua_Click; btnXoa.Click += btnXoa_Click; btnLamMoi.Click += btnLamMoi_Click; btnTimKiem.Click += btnTimKiem_Click; dgvNhaCungCap.CellClick += dgvNhaCungCap_CellClick; }
        private void frmNhaCungCap_Load(object sender, EventArgs e) { LoadDanhSach(); }
        private void LoadDanhSach(string tuKhoa = "")
        {
            string sql = "SELECT MaNCC AS [Mã NCC], TenNCC AS [Tên nhà cung cấp], DiaChi AS [Địa chỉ], DienThoai AS [Điện thoại], CASE WHEN TrangThai=1 THEN N'Đang hoạt động' ELSE N'Ngừng hoạt động' END AS [Trạng thái] FROM NhaCungCap WHERE MaNCC LIKE @q OR TenNCC LIKE @q OR ISNULL(DienThoai,'') LIKE @q ORDER BY MaNCC";
            dgvNhaCungCap.DataSource = Functions.GetDataToTable(sql, new SqlParameter("@q", "%" + tuKhoa.Trim() + "%"));
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNCC.Text) || string.IsNullOrWhiteSpace(txtTenNCC.Text)) { MessageBox.Show("Vui lòng nhập mã và tên nhà cung cấp."); return; }
            try { Functions.RunSql("INSERT INTO NhaCungCap(MaNCC,TenNCC,DiaChi,DienThoai,TrangThai) VALUES(@ma,@ten,@dc,@dt,@tt)", P()); MessageBox.Show("Thêm nhà cung cấp thành công."); LoadDanhSach(); LamMoi(); }
            catch (Exception ex) { MessageBox.Show("Không thể thêm nhà cung cấp: " + ex.Message); }
        }
        private SqlParameter[] P() { return new[] { new SqlParameter("@ma", txtMaNCC.Text.Trim()), new SqlParameter("@ten", txtTenNCC.Text.Trim()), new SqlParameter("@dc", string.IsNullOrWhiteSpace(txtDiaChi.Text) ? (object)DBNull.Value : txtDiaChi.Text.Trim()), new SqlParameter("@dt", string.IsNullOrWhiteSpace(txtDienThoai.Text) ? (object)DBNull.Value : txtDienThoai.Text.Trim()), new SqlParameter("@tt", chkTrangThai.Checked) }; }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNCC.Text)) { MessageBox.Show("Chọn nhà cung cấp cần sửa."); return; }
            try { Functions.RunSql("UPDATE NhaCungCap SET TenNCC=@ten,DiaChi=@dc,DienThoai=@dt,TrangThai=@tt WHERE MaNCC=@ma", P()); MessageBox.Show("Cập nhật thành công."); LoadDanhSach(); LamMoi(); }
            catch (Exception ex) { MessageBox.Show("Không thể cập nhật: " + ex.Message); }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNCC.Text)) { MessageBox.Show("Chọn nhà cung cấp cần xóa."); return; }
            if (MessageBox.Show("Bạn có chắc muốn xóa nhà cung cấp này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try { Functions.RunSql("DELETE FROM NhaCungCap WHERE MaNCC=@ma", new SqlParameter("@ma", txtMaNCC.Text.Trim())); MessageBox.Show("Đã xóa nhà cung cấp."); LoadDanhSach(); LamMoi(); }
            catch (Exception ex) { MessageBox.Show("Không thể xóa (có thể nhà cung cấp đã phát sinh phiếu nhập): " + ex.Message); }
        }
        private void btnTimKiem_Click(object sender, EventArgs e) { LoadDanhSach(txtTimKiem.Text); }
        private void btnLamMoi_Click(object sender, EventArgs e) { LamMoi(); LoadDanhSach(); }
        private void LamMoi() { txtMaNCC.Enabled = true; txtMaNCC.Clear(); txtTenNCC.Clear(); txtDiaChi.Clear(); txtDienThoai.Clear(); txtTimKiem.Clear(); chkTrangThai.Checked = true; txtMaNCC.Focus(); }
        private void dgvNhaCungCap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; DataGridViewRow r = dgvNhaCungCap.Rows[e.RowIndex]; txtMaNCC.Text = Convert.ToString(r.Cells["Mã NCC"].Value); txtTenNCC.Text = Convert.ToString(r.Cells["Tên nhà cung cấp"].Value); txtDiaChi.Text = Convert.ToString(r.Cells["Địa chỉ"].Value); txtDienThoai.Text = Convert.ToString(r.Cells["Điện thoại"].Value); chkTrangThai.Checked = Convert.ToString(r.Cells["Trạng thái"].Value) == "Đang hoạt động"; txtMaNCC.Enabled = false;
        }
    }
}
