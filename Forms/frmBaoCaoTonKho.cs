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
        private void frmBaoCaoTonKho_Load(object sender, EventArgs e) { ThongKe(); }
        private void btnThongKe_Click(object sender, EventArgs e) { ThongKe(); }
        private void btnLamMoi_Click(object sender, EventArgs e) { dtpTuNgay.Value=DateTime.Today.AddDays(-30); dtpDenNgay.Value=DateTime.Today; ThongKe(); }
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
    }
}
