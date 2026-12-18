using QuanLyVanPhongPham.Class;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyVanPhongPham.Forms
{
    public partial class frmBaoCaoDoanhThu : Form
    {
        private TabControl tabBaoCao;
        private DataGridView dgvMatHangBanChay, dgvTrangThaiDon;

        public frmBaoCaoDoanhThu()
        {
            InitializeComponent();
            TaoTabBaoCao();
            Load += frmBaoCaoDoanhThu_Load;
        }

        private void TaoTabBaoCao()
        {
            tabBaoCao = new TabControl();
            tabBaoCao.Name = "tabBaoCao";
            tabBaoCao.Location = dgvBaoCao.Location;
            tabBaoCao.Size = dgvBaoCao.Size;
            tabBaoCao.Anchor = dgvBaoCao.Anchor;
            Controls.Remove(dgvBaoCao);
            TabPage tabGiaoDich = new TabPage("Giao dịch doanh thu");
            TabPage tabBanChay = new TabPage("Mặt hàng bán chạy");
            TabPage tabTrangThai = new TabPage("Thống kê trạng thái đơn");
            dgvBaoCao.Dock = DockStyle.Fill;
            tabGiaoDich.Controls.Add(dgvBaoCao);
            dgvMatHangBanChay = TaoGrid();
            dgvTrangThaiDon = TaoGrid();
            tabBanChay.Controls.Add(dgvMatHangBanChay);
            tabTrangThai.Controls.Add(dgvTrangThaiDon);
            tabBaoCao.TabPages.Add(tabGiaoDich);
            tabBaoCao.TabPages.Add(tabBanChay);
            tabBaoCao.TabPages.Add(tabTrangThai);
            Controls.Add(tabBaoCao);
            tabBaoCao.BringToFront();
        }

        private DataGridView TaoGrid()
        {
            return new DataGridView { Dock = DockStyle.Fill, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false };
        }

        private void frmBaoCaoDoanhThu_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            cboLoaiDon.Items.Clear();
            cboLoaiDon.Items.AddRange(new object[] { "Tất cả", "Bán lẻ", "Bán sỉ" });
            cboLoaiDon.SelectedIndex = 0;
            ThongKeDoanhThu();
        }

        private void btnThongKe_Click(object sender, EventArgs e) { ThongKeDoanhThu(); }
        private void btnHomNay_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            ThongKeDoanhThu();
        }
        private void cboLoaiDon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated && cboLoaiDon.SelectedIndex >= 0) ThongKeDoanhThu();
        }

        private bool LayKhoangNgay(out DateTime tuNgay, out DateTime denNgay)
        {
            tuNgay = dtpTuNgay.Value.Date;
            denNgay = dtpDenNgay.Value.Date.AddDays(1);
            if (tuNgay >= denNgay)
            {
                MessageBox.Show("Từ ngày không được lớn hơn Đến ngày.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ThongKeDoanhThu()
        {
            DateTime tuNgay, denNgay;
            if (!LayKhoangNgay(out tuNgay, out denNgay)) return;
            string loaiDon = cboLoaiDon.SelectedIndex <= 0 ? "" : cboLoaiDon.Text;
            // Mỗi truy vấn phải có bộ SqlParameter mới; không dùng lại cùng một
            // SqlParameter[] cho nhiều SqlCommand vì parameter chỉ thuộc một collection.
            try
            {
                // Doanh thu ròng theo kỳ xác nhận giao dịch: tiền bán trừ tiền hoàn xác nhận trong cùng kỳ.
                DataTable giaoDich = Functions.GetDataToTable(@"
                    SELECT Ngay, LoaiGiaoDich, LoaiDon, MaPhieu, MaDonBan, DoiTac, SoTien, TrangThai
                    FROM (
                        SELECT db.NgayXacNhan AS Ngay, N'Bán hàng' AS LoaiGiaoDich,
                               db.LoaiDon, db.MaDonBan AS MaPhieu, db.MaDonBan,
                               ISNULL(kh.TenKH,N'') AS DoiTac, db.TongTien AS SoTien, db.TrangThai
                        FROM DonBan db LEFT JOIN KhachHang kh ON kh.MaKH=db.MaKH
                        WHERE db.TrangThai=N'Đã xác nhận' AND db.NgayXacNhan>=@TuNgay
                          AND db.NgayXacNhan<@DenNgay AND (@LoaiDon=N'' OR db.LoaiDon=@LoaiDon)
                        UNION ALL
                        SELECT pt.NgayXacNhan, N'Trả hàng - hoàn tiền', db.LoaiDon,
                               pt.MaPhieuTra, pt.MaDonBan, ISNULL(kh.TenKH,N''),
                               -pt.TongTienHoan, pt.TrangThai
                        FROM PhieuTra pt INNER JOIN DonBan db ON db.MaDonBan=pt.MaDonBan
                        LEFT JOIN KhachHang kh ON kh.MaKH=db.MaKH
                        WHERE pt.TrangThai=N'Đã xác nhận' AND pt.NgayXacNhan>=@TuNgay
                          AND pt.NgayXacNhan<@DenNgay AND (@LoaiDon=N'' OR db.LoaiDon=@LoaiDon)
                    ) G ORDER BY Ngay DESC, MaPhieu DESC", TaoThamSoBaoCao(tuNgay, denNgay, loaiDon));
                dgvBaoCao.DataSource = giaoDich;
                DinhDangGridDoanhThu();

                // Mặt hàng bán chạy = số lượng bán đã xác nhận trừ số lượng trả đã xác nhận trong kỳ.
                DataTable banChay = Functions.GetDataToTable(@"
                    SELECT TOP 10 hh.MaHang, hh.TenHang,
                           SUM(ctb.SoLuong) AS SoLuongBan,
                           ISNULL(MAX(tra.SoLuongTra),0) AS SoLuongTra,
                           SUM(ctb.SoLuong)-ISNULL(MAX(tra.SoLuongTra),0) AS SoLuongThucBan
                    FROM ChiTietBan ctb
                    INNER JOIN DonBan db ON db.MaDonBan=ctb.MaDonBan
                    INNER JOIN HangHoa hh ON hh.MaHang=ctb.MaHang
                    LEFT JOIN (
                        SELECT ctb2.MaHang, SUM(ctt.SoLuongTra) AS SoLuongTra
                        FROM ChiTietTra ctt INNER JOIN PhieuTra pt ON pt.MaPhieuTra=ctt.MaPhieuTra
                        INNER JOIN ChiTietBan ctb2 ON ctb2.MaChiTietBan=ctt.MaChiTietBan
                        INNER JOIN DonBan db2 ON db2.MaDonBan=pt.MaDonBan
                        WHERE pt.TrangThai=N'Đã xác nhận' AND pt.NgayXacNhan>=@TuNgay
                          AND pt.NgayXacNhan<@DenNgay AND db2.TrangThai=N'Đã xác nhận'
                          AND (@LoaiDon=N'' OR db2.LoaiDon=@LoaiDon)
                        GROUP BY ctb2.MaHang
                    ) tra ON tra.MaHang=hh.MaHang
                    WHERE db.TrangThai=N'Đã xác nhận' AND db.NgayXacNhan>=@TuNgay
                      AND db.NgayXacNhan<@DenNgay AND (@LoaiDon=N'' OR db.LoaiDon=@LoaiDon)
                    GROUP BY hh.MaHang,hh.TenHang,tra.SoLuongTra
                    HAVING SUM(ctb.SoLuong)-ISNULL(MAX(tra.SoLuongTra),0)>0
                    ORDER BY SoLuongThucBan DESC,hh.TenHang", TaoThamSoBaoCao(tuNgay, denNgay, loaiDon));
                dgvMatHangBanChay.DataSource = banChay;
                if (dgvMatHangBanChay.Columns.Count > 0)
                {
                    dgvMatHangBanChay.Columns["MaHang"].HeaderText="Mã hàng";
                    dgvMatHangBanChay.Columns["TenHang"].HeaderText="Tên hàng";
                    dgvMatHangBanChay.Columns["SoLuongBan"].HeaderText="SL bán";
                    dgvMatHangBanChay.Columns["SoLuongTra"].HeaderText="SL trả";
                    dgvMatHangBanChay.Columns["SoLuongThucBan"].HeaderText="SL thực bán";
                }

                // Thống kê trạng thái theo ngày lập: nháp, đã xác nhận, đã hủy; không cộng vào doanh thu.
                DataTable trangThai = Functions.GetDataToTable(@"
                    SELECT TrangThai, COUNT(*) AS SoDon, SUM(TongTien) AS TongGiaTriDon
                    FROM DonBan WHERE NgayLap>=@TuNgay AND NgayLap<@DenNgay
                      AND (@LoaiDon=N'' OR LoaiDon=@LoaiDon)
                    GROUP BY TrangThai
                    ORDER BY CASE TrangThai WHEN N'Nháp' THEN 1 WHEN N'Đã xác nhận' THEN 2 ELSE 3 END", TaoThamSoBaoCao(tuNgay, denNgay, loaiDon));
                dgvTrangThaiDon.DataSource = trangThai;
                if (dgvTrangThaiDon.Columns.Count > 0)
                {
                    dgvTrangThaiDon.Columns["TrangThai"].HeaderText="Trạng thái đơn";
                    dgvTrangThaiDon.Columns["SoDon"].HeaderText="Số đơn";
                    dgvTrangThaiDon.Columns["TongGiaTriDon"].HeaderText="Tổng giá trị đơn";
                    dgvTrangThaiDon.Columns["TongGiaTriDon"].DefaultCellStyle.Format="#,##0 đ";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể thống kê doanh thu:\n" + ex.Message,
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private SqlParameter[] TaoThamSoBaoCao(DateTime tuNgay, DateTime denNgay, string loaiDon)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@TuNgay", SqlDbType.DateTime) { Value = tuNgay },
                new SqlParameter("@DenNgay", SqlDbType.DateTime) { Value = denNgay },
                new SqlParameter("@LoaiDon", SqlDbType.NVarChar, 20) { Value = loaiDon ?? "" }
            };
        }

        private void DinhDangGridDoanhThu()
        {
            if (dgvBaoCao.Columns.Count == 0) return;
            dgvBaoCao.Columns["Ngay"].HeaderText="Ngày xác nhận";
            dgvBaoCao.Columns["Ngay"].DefaultCellStyle.Format="dd/MM/yyyy HH:mm";
            dgvBaoCao.Columns["LoaiGiaoDich"].HeaderText="Loại giao dịch";
            dgvBaoCao.Columns["LoaiDon"].HeaderText="Loại đơn";
            dgvBaoCao.Columns["MaPhieu"].HeaderText="Mã phiếu";
            dgvBaoCao.Columns["MaDonBan"].HeaderText="Mã đơn bán";
            dgvBaoCao.Columns["DoiTac"].HeaderText="Khách hàng";
            dgvBaoCao.Columns["SoTien"].HeaderText="Số tiền (+ bán / - hoàn)";
            dgvBaoCao.Columns["SoTien"].DefaultCellStyle.Format="#,##0 đ";
            dgvBaoCao.Columns["TrangThai"].HeaderText="Trạng thái";
        }
    }
}
