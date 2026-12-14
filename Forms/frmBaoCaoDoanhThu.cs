using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyVanPhongPham.Class;
namespace QuanLyVanPhongPham.Forms
{
    public partial class frmBaoCaoDoanhThu : Form
    {
        public frmBaoCaoDoanhThu() { InitializeComponent(); dtpTuNgay.Value = DateTime.Today.AddDays(-30); dtpDenNgay.Value = DateTime.Today; Load += frmBaoCaoDoanhThu_Load; btnThongKe.Click += btnThongKe_Click; btnHomNay.Click += btnHomNay_Click; }
        private void frmBaoCaoDoanhThu_Load(object sender, EventArgs e)
        {
            lblNguoiDung.Text = FunctionsVietAnh.TenDangNhapHienTai;
            lnkDangXuat.Click += lnkDangXuat_Click;

            if (!FunctionsVietAnh.YeuCauQuyen("xem Báo cáo doanh thu và mặt hàng bán chạy", "ADMIN", "KETOAN"))
            {
                Close();
                return;
            }

            PhanQuyenMenu();
            ThongKe();
        }
        private void btnThongKe_Click(object sender, EventArgs e)
        {
            if (!FunctionsVietAnh.YeuCauQuyen("thống kê doanh thu", "ADMIN", "KETOAN")) return;
            ThongKe();
        }
        private void btnHomNay_Click(object sender, EventArgs e)
        {
            if (!FunctionsVietAnh.YeuCauQuyen("thống kê doanh thu", "ADMIN", "KETOAN")) return;
            dtpTuNgay.Value = DateTime.Today; dtpDenNgay.Value = DateTime.Today; ThongKe();
        }
        private void ThongKe()
        {
            DateTime tu = dtpTuNgay.Value.Date, den = dtpDenNgay.Value.Date;
            if (tu > den) { MessageBox.Show("Từ ngày không được lớn hơn đến ngày."); return; }
            try
            {
                DataTable dt = Functions.GetDataToTable(@"SELECT ISNULL(SUM(TongTien),0) AS TongBan, COUNT(*) AS SoDon FROM DonBan WHERE TrangThai=N'Đã xác nhận' AND NgayXacNhan>=@tu AND NgayXacNhan<DATEADD(DAY,1,@den)", new SqlParameter("@tu",tu), new SqlParameter("@den",den));
                decimal tongBan = Convert.ToDecimal(dt.Rows[0]["TongBan"]); int soDon = Convert.ToInt32(dt.Rows[0]["SoDon"]);
                DataTable tra = Functions.GetDataToTable(@"SELECT ISNULL(SUM(TongTienHoan),0) FROM PhieuTra WHERE TrangThai=N'Đã xác nhận' AND NgayXacNhan>=@tu AND NgayXacNhan<DATEADD(DAY,1,@den)", new SqlParameter("@tu",tu), new SqlParameter("@den",den));
                decimal tienHoan = Convert.ToDecimal(tra.Rows[0][0]); lblDoanhThu.Text = "Doanh thu thực thu: " + (tongBan-tienHoan).ToString("N0") + " đ"; lblTienHoan.Text = "Tiền hoàn trả: " + tienHoan.ToString("N0") + " đ"; lblSoDon.Text = "Số đơn bán xác nhận: " + soDon;
                dgvMatHang.DataSource = Functions.GetDataToTable(@"WITH Ban AS (SELECT ct.MaHang,SUM(ct.SoLuong) AS SLBan,SUM(ct.ThanhTien) AS TienBan FROM ChiTietBan ct INNER JOIN DonBan db ON db.MaDonBan=ct.MaDonBan WHERE db.TrangThai=N'Đã xác nhận' AND db.NgayXacNhan>=@tu AND db.NgayXacNhan<DATEADD(DAY,1,@den) GROUP BY ct.MaHang), Tra AS (SELECT ct.MaHang,SUM(ctt.SoLuongTra) AS SLTra,SUM(ctt.TienHoan) AS TienHoan FROM ChiTietTra ctt INNER JOIN PhieuTra pt ON pt.MaPhieuTra=ctt.MaPhieuTra INNER JOIN ChiTietBan ct ON ct.MaChiTietBan=ctt.MaChiTietBan WHERE pt.TrangThai=N'Đã xác nhận' AND pt.NgayXacNhan>=@tu AND pt.NgayXacNhan<DATEADD(DAY,1,@den) GROUP BY ct.MaHang) SELECT TOP 20 h.MaHang AS [Mã hàng],h.TenHang AS [Tên hàng],b.SLBan AS [SL bán],ISNULL(t.SLTra,0) AS [SL trả],b.SLBan-ISNULL(t.SLTra,0) AS [SL bán ròng],b.TienBan-ISNULL(t.TienHoan,0) AS [Doanh thu ròng] FROM Ban b INNER JOIN HangHoa h ON h.MaHang=b.MaHang LEFT JOIN Tra t ON t.MaHang=b.MaHang ORDER BY [SL bán ròng] DESC", new SqlParameter("@tu",tu), new SqlParameter("@den",den));
            }
            catch (Exception ex) { MessageBox.Show("Không thể lập báo cáo: " + ex.Message); }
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
        }
    }
}
