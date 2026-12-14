using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyVanPhongPham.Class;
namespace QuanLyVanPhongPham.Forms
{
    public partial class frmBaoCaoTonKho : Form
    {
        public frmBaoCaoTonKho() { InitializeComponent(); dtpTuNgay.Value=DateTime.Today.AddDays(-30); dtpDenNgay.Value=DateTime.Today; Load += frmBaoCaoTonKho_Load; btnThongKe.Click += btnThongKe_Click; btnLamMoi.Click += btnLamMoi_Click; }
        private void frmBaoCaoTonKho_Load(object sender, EventArgs e)
        {
            lblNguoiDung.Text = FunctionsVietAnh.TenDangNhapHienTai;
            lnkDangXuat.Click += lnkDangXuat_Click;

            if (!FunctionsVietAnh.YeuCauQuyen("xem Báo cáo trạng thái đơn và hàng tồn", "ADMIN", "KHO", "BANHANG", "KETOAN"))
            {
                Close();
                return;
            }

            PhanQuyenMenu();
            ThongKe();
        }
        private void btnThongKe_Click(object sender, EventArgs e)
        {
            if (!FunctionsVietAnh.YeuCauQuyen("thống kê hàng tồn", "ADMIN", "KHO", "BANHANG", "KETOAN")) return;
            ThongKe();
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (!FunctionsVietAnh.YeuCauQuyen("làm mới báo cáo hàng tồn", "ADMIN", "KHO", "BANHANG", "KETOAN")) return;
            dtpTuNgay.Value=DateTime.Today.AddDays(-30); dtpDenNgay.Value=DateTime.Today; ThongKe();
        }
        private void ThongKe()
        {
            DateTime tu=dtpTuNgay.Value.Date, den=dtpDenNgay.Value.Date;
            if(tu>den){MessageBox.Show("Từ ngày không được lớn hơn đến ngày.");return;}
            try
            {
                dgvTrangThaiDon.DataSource=Functions.GetDataToTable(@"SELECT TrangThai AS [Trạng thái],COUNT(*) AS [Số đơn],ISNULL(SUM(TongTien),0) AS [Tổng giá trị] FROM DonBan WHERE NgayLap>=@tu AND NgayLap<DATEADD(DAY,1,@den) GROUP BY TrangThai ORDER BY TrangThai",new SqlParameter("@tu",tu),new SqlParameter("@den",den));
                dgvTonThap.DataSource=Functions.GetDataToTable(@"SELECT MaHang AS [Mã hàng],TenHang AS [Tên hàng],SoLuongTon AS [Số lượng tồn],MucTonToiThieu AS [Mức tồn tối thiểu],(MucTonToiThieu-SoLuongTon) AS [Số lượng cần nhập] FROM HangHoa WHERE TrangThai=1 AND SoLuongTon<=MucTonToiThieu ORDER BY (MucTonToiThieu-SoLuongTon) DESC,TenHang");
            }
            catch(Exception ex){MessageBox.Show("Không thể lập báo cáo tồn kho: "+ex.Message);}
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
