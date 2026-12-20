using QuanLyVanPhongPham.Class;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyVanPhongPham.Forms
{
    public partial class frmBaoCaoTonKho : Form
    {
        private DataTable duLieuTrangThai;

        public frmBaoCaoTonKho()
        {
            InitializeComponent();
            Load += frmBaoCaoTonKho_Load;
        }

        private void frmBaoCaoTonKho_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            ThongKeTonKho();
        }

        private void btnThongKe_Click(object sender, EventArgs e) { ThongKeTonKho(); }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            ThongKeTonKho();
        }

        private void ThongKeTonKho()
        {
            DateTime tu = dtpTuNgay.Value.Date;
            DateTime den = dtpDenNgay.Value.Date.AddDays(1);
            if (tu >= den)
            {
                MessageBox.Show("Từ ngày không được lớn hơn Đến ngày.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Thống kê trạng thái theo ngày lập đơn; đơn nháp/hủy chỉ xuất hiện ở bảng này.
                duLieuTrangThai = Functions.GetDataToTable(@"
                    SELECT TrangThai, COUNT(*) AS SoLuong
                    FROM DonBan
                    WHERE NgayLap>=@TuNgay AND NgayLap<@DenNgay
                    GROUP BY TrangThai
                    ORDER BY CASE TrangThai WHEN N'Nháp' THEN 1
                                             WHEN N'Đã xác nhận' THEN 2 ELSE 3 END",
                    new SqlParameter("@TuNgay", SqlDbType.DateTime) { Value = tu },
                    new SqlParameter("@DenNgay", SqlDbType.DateTime) { Value = den });

                int tong = 0;
                foreach (DataRow r in duLieuTrangThai.Rows) tong += Convert.ToInt32(r["SoLuong"]);
                lblTongDon.Text = tong.ToString("N0");
                grpTrangThai.Text = "Đơn bán theo trạng thái (Tổng số trong kỳ: " + tong.ToString("N0") + " đơn)";
                dgvTrangThaiDon.DataSource = duLieuTrangThai;
                DinhDangTrangThai();
                pnlBieuDo.Paint -= pnlBieuDo_Paint;
                pnlBieuDo.Paint += pnlBieuDo_Paint;
                pnlBieuDo.Invalidate();

                // Cảnh báo tồn kho là ảnh chụp tồn hiện tại, không bị thay đổi bởi bộ lọc ngày.
                DataTable thap = Functions.GetDataToTable(@"
                    SELECT hh.MaHang, hh.TenHang, lh.TenLoai, dvt.TenDVT,
                           hh.SoLuongTon, hh.MucTonToiThieu,
                           CASE WHEN hh.SoLuongTon=0 THEN N'Hết hàng' ELSE N'Tồn thấp' END AS CanhBao
                    FROM HangHoa hh
                    INNER JOIN LoaiHang lh ON lh.MaLoai=hh.MaLoai
                    INNER JOIN DonViTinh dvt ON dvt.MaDVT=hh.MaDVT
                    WHERE hh.TrangThai=1 AND hh.SoLuongTon<=hh.MucTonToiThieu
                    ORDER BY CASE WHEN hh.SoLuongTon=0 THEN 0 ELSE 1 END,
                             (hh.MucTonToiThieu-hh.SoLuongTon) DESC, hh.TenHang");
                dgvTonThap.DataSource = thap;
                DinhDangTonThap();
                lblSoMatHangTonThap.Text = thap.Rows.Count.ToString("N0");
                grpTonThap.Text = "Cảnh báo hàng tồn thấp hiện tại (" + thap.Rows.Count.ToString("N0") + " mặt hàng có Tồn ≤ Mức tồn tối thiểu)";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể lập báo cáo tồn kho:\n" + ex.Message,
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangTrangThai()
        {
            if (dgvTrangThaiDon.Columns.Count == 0) return;
            dgvTrangThaiDon.Columns["TrangThai"].HeaderText = "Trạng thái";
            dgvTrangThaiDon.Columns["SoLuong"].HeaderText = "Số lượng đơn";
            dgvTrangThaiDon.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvTrangThaiDon.Columns["SoLuong"].DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void DinhDangTonThap()
        {
            if (dgvTonThap.Columns.Count == 0) return;
            dgvTonThap.Columns["MaHang"].HeaderText = "Mã hàng";
            dgvTonThap.Columns["TenHang"].HeaderText = "Tên hàng";
            dgvTonThap.Columns["TenLoai"].HeaderText = "Loại hàng";
            dgvTonThap.Columns["TenDVT"].HeaderText = "ĐVT";
            dgvTonThap.Columns["SoLuongTon"].HeaderText = "Tồn hiện tại";
            dgvTonThap.Columns["MucTonToiThieu"].HeaderText = "Mức tồn tối thiểu";
            dgvTonThap.Columns["CanhBao"].HeaderText = "Cảnh báo";
            dgvTonThap.Columns["SoLuongTon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvTonThap.Columns["MucTonToiThieu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvTonThap.CellFormatting += (s, e) =>
            {
                if (dgvTonThap.Columns[e.ColumnIndex].Name == "CanhBao" && e.Value != null)
                {
                    string v = e.Value.ToString();
                    e.CellStyle.ForeColor = v == "Hết hàng" ? Color.Firebrick : Color.DarkGoldenrod;
                    e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                }
            };
        }

        private void pnlBieuDo_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);
            g.DrawLine(Pens.Silver, 15, pnlBieuDo.Height - 28, pnlBieuDo.Width - 15, pnlBieuDo.Height - 28);
            if (duLieuTrangThai == null || duLieuTrangThai.Rows.Count == 0) return;
            Color[] colors = { Color.SlateGray, Color.SeaGreen, Color.Firebrick };
            int n = duLieuTrangThai.Rows.Count;
            int max = 1;
            foreach (DataRow r in duLieuTrangThai.Rows) max = Math.Max(max, Convert.ToInt32(r["SoLuong"]));
            int slot = (pnlBieuDo.Width - 30) / Math.Max(n, 1);
            for (int i = 0; i < n; i++)
            {
                string status = Convert.ToString(duLieuTrangThai.Rows[i]["TrangThai"]);
                int value = Convert.ToInt32(duLieuTrangThai.Rows[i]["SoLuong"]);
                int barH = (int)((pnlBieuDo.Height - 90) * (double)value / max);
                int x = 15 + i * slot + slot / 3;
                int y = pnlBieuDo.Height - 30 - barH;
                using (Brush b = new SolidBrush(colors[Math.Min(i, colors.Length - 1)]))
                    g.FillRectangle(b, x, y, Math.Max(22, slot / 3), barH);
                string number = value.ToString("N0");
                SizeF size = g.MeasureString(number, Font);
                g.DrawString(number, new Font("Segoe UI", 9F, FontStyle.Bold), Brushes.Black,
                    x + (slot / 3 - size.Width) / 2, y - 22);
                if (status.Length > 14) status = status.Substring(0, 12) + "…";
                size = g.MeasureString(status, Font);
                g.DrawString(status, Font, Brushes.DimGray, x + (slot / 3 - size.Width) / 2,
                    pnlBieuDo.Height - 24);
            }
        }
    }
}
