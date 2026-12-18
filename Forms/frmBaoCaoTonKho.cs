using QuanLyVanPhongPham.Class;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;

namespace QuanLyVanPhongPham.Forms
{
    public partial class frmBaoCaoTonKho : Form
    {
        private TabControl tabTonKho;
        private DataGridView dgvHangTonThap;

        public frmBaoCaoTonKho()
        {
            InitializeComponent();
            TaoTabTonKho();
            Load += frmBaoCaoTonKho_Load;
        }

        private void TaoTabTonKho()
        {
            tabTonKho = new TabControl { Name="tabTonKho", Location=dgvTonKho.Location,
                Size=dgvTonKho.Size, Anchor=dgvTonKho.Anchor };
            Controls.Remove(dgvTonKho);
            TabPage tabTatCa = new TabPage("Tất cả hàng hóa");
            TabPage tabCanNhap = new TabPage("Hàng tồn thấp");
            dgvTonKho.Dock=DockStyle.Fill;
            dgvHangTonThap = new DataGridView { Dock=DockStyle.Fill, ReadOnly=true,
                AllowUserToAddRows=false, AllowUserToDeleteRows=false,
                AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor=Color.White, RowHeadersVisible=false,
                SelectionMode=DataGridViewSelectionMode.FullRowSelect };
            tabTatCa.Controls.Add(dgvTonKho);
            tabCanNhap.Controls.Add(dgvHangTonThap);
            tabTonKho.TabPages.Add(tabTatCa);
            tabTonKho.TabPages.Add(tabCanNhap);
            Controls.Add(tabTonKho);
            tabTonKho.BringToFront();
        }

        private void frmBaoCaoTonKho_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value=DateTime.Today.AddDays(-30);
            dtpDenNgay.Value=DateTime.Today;
            ThongKeTonKho();
        }
        private void btnThongKe_Click(object sender, EventArgs e) { ThongKeTonKho(); }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value=DateTime.Today.AddDays(-30); dtpDenNgay.Value=DateTime.Today;
            txtTuKhoa.Clear(); ThongKeTonKho();
        }
        private void txtTuKhoa_KeyDown(object sender, KeyEventArgs e)
        { if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;ThongKeTonKho();} }

        private void ThongKeTonKho()
        {
            DateTime tuNgay=dtpTuNgay.Value.Date, denNgay=dtpDenNgay.Value.Date.AddDays(1);
            if(tuNgay>=denNgay)
            {
                MessageBox.Show("Từ ngày không được lớn hơn Đến ngày.","Thông báo",
                    MessageBoxButtons.OK,MessageBoxIcon.Warning); return;
            }
            try
            {
                string tuKhoa=txtTuKhoa.Text.Trim();
                SqlParameter[] p={new SqlParameter("@TuNgay",tuNgay),new SqlParameter("@DenNgay",denNgay),
                    new SqlParameter("@TuKhoa",tuKhoa),new SqlParameter("@TimKiem","%"+tuKhoa+"%")};
                DataTable dt=Functions.GetDataToTable(@"
                    SELECT hh.MaHang,hh.TenHang,lh.TenLoai,dvt.TenDVT,hh.SoLuongTon,hh.MucTonToiThieu,
                           ISNULL(nhap.SoLuongNhap,0) AS SoLuongNhap,
                           ISNULL(ban.SoLuongBan,0) AS SoLuongBan,
                           ISNULL(tra.SoLuongTra,0) AS SoLuongTra,
                           CASE WHEN hh.TrangThai=0 THEN N'Ngừng kinh doanh'
                                WHEN hh.SoLuongTon<=hh.MucTonToiThieu THEN N'Tồn thấp'
                                ELSE N'Bình thường' END AS TinhTrang,hh.TrangThai
                    FROM HangHoa hh INNER JOIN LoaiHang lh ON lh.MaLoai=hh.MaLoai
                    INNER JOIN DonViTinh dvt ON dvt.MaDVT=hh.MaDVT
                    LEFT JOIN (SELECT ct.MaHang,SUM(ct.SoLuong) SoLuongNhap FROM ChiTietNhap ct
                        INNER JOIN PhieuNhap pn ON pn.MaPhieuNhap=ct.MaPhieuNhap
                        WHERE pn.TrangThai=N'Đã xác nhận' AND pn.NgayXacNhan>=@TuNgay AND pn.NgayXacNhan<@DenNgay
                        GROUP BY ct.MaHang) nhap ON nhap.MaHang=hh.MaHang
                    LEFT JOIN (SELECT ct.MaHang,SUM(ct.SoLuong) SoLuongBan FROM ChiTietBan ct
                        INNER JOIN DonBan db ON db.MaDonBan=ct.MaDonBan
                        WHERE db.TrangThai=N'Đã xác nhận' AND db.NgayXacNhan>=@TuNgay AND db.NgayXacNhan<@DenNgay
                        GROUP BY ct.MaHang) ban ON ban.MaHang=hh.MaHang
                    LEFT JOIN (SELECT ctb.MaHang,SUM(ctt.SoLuongTra) SoLuongTra FROM ChiTietTra ctt
                        INNER JOIN ChiTietBan ctb ON ctb.MaChiTietBan=ctt.MaChiTietBan
                        INNER JOIN PhieuTra pt ON pt.MaPhieuTra=ctt.MaPhieuTra
                        WHERE pt.TrangThai=N'Đã xác nhận' AND pt.NgayXacNhan>=@TuNgay AND pt.NgayXacNhan<@DenNgay
                        GROUP BY ctb.MaHang) tra ON tra.MaHang=hh.MaHang
                    WHERE (@TuKhoa=N'' OR hh.MaHang LIKE @TimKiem OR hh.TenHang LIKE @TimKiem)
                    ORDER BY CASE WHEN hh.TrangThai=1 AND hh.SoLuongTon<=hh.MucTonToiThieu THEN 0 ELSE 1 END,hh.TenHang",p);
                dgvTonKho.DataSource=dt;
                DinhDangGridTonKho(dgvTonKho);
                DataTable thap=dt.Clone();
                foreach(DataRow r in dt.Rows)
                    if(Convert.ToBoolean(r["TrangThai"]) && Convert.ToInt32(r["SoLuongTon"])<=Convert.ToInt32(r["MucTonToiThieu"])) thap.ImportRow(r);
                dgvHangTonThap.DataSource=thap;
                DinhDangGridTonKho(dgvHangTonThap);

                lblTongMatHang.Text=dt.Rows.Count.ToString("N0");
                int soThap=thap.Rows.Count; long tongNhap=0,tongBan=0,tongTra=0;
                foreach(DataRow r in dt.Rows){tongNhap+=Convert.ToInt64(r["SoLuongNhap"]);tongBan+=Convert.ToInt64(r["SoLuongBan"]);tongTra+=Convert.ToInt64(r["SoLuongTra"]);}
                lblTonThap.Text=soThap.ToString("N0"); lblTongNhap.Text=tongNhap.ToString("N0");
                lblTongBan.Text=tongBan.ToString("N0"); lblTongTra.Text=tongTra.ToString("N0");
            }
            catch(Exception ex)
            { MessageBox.Show("Không thể tải báo cáo tồn kho:\n"+ex.Message,"Lỗi dữ liệu",MessageBoxButtons.OK,MessageBoxIcon.Error); }
        }

        private void DinhDangGridTonKho(DataGridView grid)
        {
            if(grid.Columns.Count==0)return;
            grid.Columns["MaHang"].HeaderText="Mã hàng"; grid.Columns["TenHang"].HeaderText="Tên hàng";
            grid.Columns["TenLoai"].HeaderText="Loại hàng"; grid.Columns["TenDVT"].HeaderText="Đơn vị tính";
            grid.Columns["SoLuongTon"].HeaderText="Tồn hiện tại"; grid.Columns["MucTonToiThieu"].HeaderText="Mức tồn tối thiểu";
            grid.Columns["SoLuongNhap"].HeaderText="SL nhập trong kỳ"; grid.Columns["SoLuongBan"].HeaderText="SL bán trong kỳ";
            grid.Columns["SoLuongTra"].HeaderText="SL nhận trả trong kỳ"; grid.Columns["TinhTrang"].HeaderText="Tình trạng";
            grid.Columns["TrangThai"].Visible=false;
        }
    }
}
