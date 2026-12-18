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
        private DataTable duLieuBanChay;

        public frmBaoCaoDoanhThu()
        {
            InitializeComponent();
            Load += frmBaoCaoDoanhThu_Load;
        }

        private void frmBaoCaoDoanhThu_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            cboLoaiDon.SelectedIndex = 0;
            ThongKeDoanhThu();
        }

        private void btnThongKe_Click(object sender, EventArgs e) { ThongKeDoanhThu(); }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            cboLoaiDon.SelectedIndex = 0;
            ThongKeDoanhThu();
        }
        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV UTF-8 (*.csv)|*.csv";
                sfd.FileName = "BaoCaoDoanhThu.csv";
                if (sfd.ShowDialog() != DialogResult.OK) return;
                try
                {
                    using (var writer = new System.IO.StreamWriter(sfd.FileName, false, new System.Text.UTF8Encoding(true)))
                    {
                        writer.WriteLine("Loại đơn,Số đơn bán,Tiền bán,Tiền hoàn,Doanh thu thực tế");
                        foreach (DataGridViewRow row in dgvDoanhThu.Rows)
                        {
                            if (row.IsNewRow) continue;
                            var cells = new string[row.Cells.Count];
                            for (int i = 0; i < row.Cells.Count; i++)
                                cells[i] = "\"" + Convert.ToString(row.Cells[i].Value).Replace("\"", "\"\"") + "\"";
                            writer.WriteLine(string.Join(",", cells));
                        }
                        writer.WriteLine();
                        writer.WriteLine("STT,Mã hàng,Tên hàng,Đã bán,Đã trả,Bán ròng");
                        foreach (DataGridViewRow row in dgvBanChay.Rows)
                        {
                            if (row.IsNewRow) continue;
                            var cells = new string[row.Cells.Count];
                            for (int i = 0; i < row.Cells.Count; i++)
                                cells[i] = "\"" + Convert.ToString(row.Cells[i].Value).Replace("\"", "\"\"") + "\"";
                            writer.WriteLine(string.Join(",", cells));
                        }
                    }
                    MessageBox.Show("Đã xuất báo cáo CSV.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Không thể xuất CSV: " + ex.Message); }
            }
        }

        private void ThongKeDoanhThu()
        {
            DateTime tu = dtpTuNgay.Value.Date;
            DateTime den = dtpDenNgay.Value.Date.AddDays(1);
            if (tu >= den) { MessageBox.Show("Từ ngày không được lớn hơn Đến ngày."); return; }
            string loaiDon = cboLoaiDon.SelectedIndex <= 0 ? "" : cboLoaiDon.Text;

            try
            {
                // Tổng hợp bán và hoàn riêng biệt để không nhân bản tiền khi JOIN nhiều phiếu trả.
                DataTable dt = Functions.GetDataToTable(@"
                    WITH Ban AS
                    (
                        SELECT LoaiDon, COUNT(*) AS SoDon, SUM(TongTien) AS TienBan
                        FROM DonBan
                        WHERE TrangThai=N'Đã xác nhận'
                          AND NgayXacNhan>=@TuNgay AND NgayXacNhan<@DenNgay
                          AND (@LoaiDon=N'' OR LoaiDon=@LoaiDon)
                        GROUP BY LoaiDon
                    ),
                    Hoan AS
                    (
                        SELECT db.LoaiDon, SUM(pt.TongTienHoan) AS TienHoan
                        FROM PhieuTra pt
                        INNER JOIN DonBan db ON db.MaDonBan=pt.MaDonBan
                        WHERE pt.TrangThai=N'Đã xác nhận'
                          AND pt.NgayXacNhan>=@TuNgay AND pt.NgayXacNhan<@DenNgay
                          AND (@LoaiDon=N'' OR db.LoaiDon=@LoaiDon)
                        GROUP BY db.LoaiDon
                    )
                    SELECT b.LoaiDon, b.SoDon, b.TienBan,
                           ISNULL(h.TienHoan,0) AS TienHoan,
                           b.TienBan-ISNULL(h.TienHoan,0) AS DoanhThuThucTe
                    FROM Ban b LEFT JOIN Hoan h ON h.LoaiDon=b.LoaiDon
                    ORDER BY CASE b.LoaiDon WHEN N'Bán lẻ' THEN 1 ELSE 2 END",
                    ThamSo(tu, den, loaiDon));

                dgvDoanhThu.DataSource = dt;
                decimal tongBan = 0, tongHoan = 0, tongThuc = 0;
                int tongDon = 0;
                foreach (DataRow r in dt.Rows)
                {
                    tongDon += Convert.ToInt32(r["SoDon"]);
                    tongBan += Convert.ToDecimal(r["TienBan"]);
                    tongHoan += Convert.ToDecimal(r["TienHoan"]);
                    tongThuc += Convert.ToDecimal(r["DoanhThuThucTe"]);
                }
                lblTongDon.Text = tongDon.ToString("N0");
                lblTienBan.Text = tongBan.ToString("N0") + " đ";
                lblTienHoan.Text = tongHoan.ToString("N0") + " đ";
                lblDoanhThuThuan.Text = tongThuc.ToString("N0") + " đ";
                DinhDangDoanhThu();

                // Chỉ tính mặt hàng thuộc đơn bán đã xác nhận; trừ số lượng trả đã xác nhận trong kỳ.
                duLieuBanChay = Functions.GetDataToTable(@"
                    WITH Ban AS
                    (
                        SELECT ct.MaHang, SUM(ct.SoLuong) AS DaBan
                        FROM ChiTietBan ct INNER JOIN DonBan db ON db.MaDonBan=ct.MaDonBan
                        WHERE db.TrangThai=N'Đã xác nhận'
                          AND db.NgayXacNhan>=@TuNgay AND db.NgayXacNhan<@DenNgay
                          AND (@LoaiDon=N'' OR db.LoaiDon=@LoaiDon)
                        GROUP BY ct.MaHang
                    ),
                    Tra AS
                    (
                        SELECT cb.MaHang, SUM(ct.SoLuongTra) AS DaTra
                        FROM ChiTietTra ct
                        INNER JOIN PhieuTra pt ON pt.MaPhieuTra=ct.MaPhieuTra
                        INNER JOIN DonBan db ON db.MaDonBan=pt.MaDonBan
                        INNER JOIN ChiTietBan cb ON cb.MaChiTietBan=ct.MaChiTietBan
                        WHERE pt.TrangThai=N'Đã xác nhận'
                          AND pt.NgayXacNhan>=@TuNgay AND pt.NgayXacNhan<@DenNgay
                          AND db.TrangThai=N'Đã xác nhận'
                          AND (@LoaiDon=N'' OR db.LoaiDon=@LoaiDon)
                        GROUP BY cb.MaHang
                    )
                    SELECT TOP 10 h.MaHang, h.TenHang, b.DaBan,
                           ISNULL(t.DaTra,0) AS DaTra,
                           b.DaBan-ISNULL(t.DaTra,0) AS BanRong
                    FROM Ban b INNER JOIN HangHoa h ON h.MaHang=b.MaHang
                    LEFT JOIN Tra t ON t.MaHang=b.MaHang
                    WHERE b.DaBan-ISNULL(t.DaTra,0)>0
                    ORDER BY BanRong DESC, h.TenHang",
                    ThamSo(tu, den, loaiDon));

                dgvBanChay.DataSource = duLieuBanChay;
                DinhDangBanChay();
                pnlBieuDo.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể thống kê doanh thu:\n" + ex.Message,
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private SqlParameter[] ThamSo(DateTime tu, DateTime den, string loai)
        {
            return new SqlParameter[] {
                new SqlParameter("@TuNgay", SqlDbType.DateTime) { Value=tu },
                new SqlParameter("@DenNgay", SqlDbType.DateTime) { Value=den },
                new SqlParameter("@LoaiDon", SqlDbType.NVarChar,20) { Value=loai ?? "" }
            };
        }

        private void DinhDangDoanhThu()
        {
            if (dgvDoanhThu.Columns.Count == 0) return;
            dgvDoanhThu.Columns["LoaiDon"].HeaderText = "Loại đơn";
            dgvDoanhThu.Columns["SoDon"].HeaderText = "Số đơn bán";
            dgvDoanhThu.Columns["TienBan"].HeaderText = "Tiền bán";
            dgvDoanhThu.Columns["TienHoan"].HeaderText = "Tiền hoàn";
            dgvDoanhThu.Columns["DoanhThuThucTe"].HeaderText = "Doanh thu thực tế";
            foreach (string c in new[] { "TienBan", "TienHoan", "DoanhThuThucTe" })
                dgvDoanhThu.Columns[c].DefaultCellStyle.Format = "#,##0 đ";
            dgvDoanhThu.Columns["DoanhThuThucTe"].DefaultCellStyle.ForeColor = Color.DarkGreen;
            dgvDoanhThu.Columns["DoanhThuThucTe"].DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void DinhDangBanChay()
        {
            if (dgvBanChay.Columns.Count == 0) return;
            dgvBanChay.Columns["MaHang"].HeaderText = "Mã hàng";
            dgvBanChay.Columns["TenHang"].HeaderText = "Tên hàng";
            dgvBanChay.Columns["DaBan"].HeaderText = "Đã bán";
            dgvBanChay.Columns["DaTra"].HeaderText = "Đã trả";
            dgvBanChay.Columns["BanRong"].HeaderText = "Bán ròng";
            dgvBanChay.Columns["BanRong"].DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvBanChay.Columns["BanRong"].DefaultCellStyle.ForeColor = Color.DarkBlue;
        }

        private void pnlBieuDo_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);
            g.DrawLine(Pens.Silver, 12, pnlBieuDo.Height - 28, pnlBieuDo.Width - 12, pnlBieuDo.Height - 28);
            if (duLieuBanChay == null || duLieuBanChay.Rows.Count == 0) return;
            int n = Math.Min(duLieuBanChay.Rows.Count, 8);
            decimal max = 1;
            for (int i = 0; i < n; i++) max = Math.Max(max, Convert.ToDecimal(duLieuBanChay.Rows[i]["BanRong"]));
            int slot = (pnlBieuDo.Width - 30) / n;
            for (int i = 0; i < n; i++)
            {
                decimal value = Convert.ToDecimal(duLieuBanChay.Rows[i]["BanRong"]);
                int barH = (int)((pnlBieuDo.Height - 78) * (double)(value / max));
                int x = 15 + i * slot + slot / 4, y = pnlBieuDo.Height - 30 - barH;
                g.FillRectangle(new SolidBrush(Color.FromArgb(0, 120, 215)), x, y, Math.Max(12, slot / 2), barH);
                string number = value.ToString("N0");
                SizeF sz = g.MeasureString(number, Font);
                g.DrawString(number, Font, Brushes.Black, x + (slot / 2 - sz.Width) / 2, y - 20);
                string name = Convert.ToString(duLieuBanChay.Rows[i]["TenHang"]);
                if (name.Length > 16) name = name.Substring(0, 14) + "…";
                sz = g.MeasureString(name, Font);
                g.DrawString(name, Font, Brushes.DimGray, x + (slot / 2 - sz.Width) / 2, pnlBieuDo.Height - 24);
            }
        }

        private void grpBanChay_Enter(object sender, EventArgs e)
        {

        }
    }
}
