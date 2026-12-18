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
        private DateTimePicker dtpTuNgay;
        private DateTimePicker dtpDenNgay;
        private Button btnThongKe;
        private Button btnHomNay;
        private Label lblTongBan;
        private Label lblTongHoan;
        private Label lblDoanhThuThuan;
        private Label lblSoDon;
        private DataGridView dgvBaoCao;

        public frmBaoCaoDoanhThu()
        {
            InitializeComponent();
            KhoiTaoGiaoDienBaoCao();
            Load += frmBaoCaoDoanhThu_Load;
        }

        private void frmBaoCaoDoanhThu_Load(object sender, EventArgs e)
        {
            try
            {
                dtpTuNgay.Value = DateTime.Today.AddDays(-30);
                dtpDenNgay.Value = DateTime.Today;
                ThongKeDoanhThu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải báo cáo doanh thu:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KhoiTaoGiaoDienBaoCao()
        {
            Text = "Báo cáo doanh thu";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(900, 600);
            Size = new Size(1100, 700);

            Label lblTieuDe = new Label
            {
                Text = "BÁO CÁO DOANH THU",
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 75, 125),
                AutoSize = true,
                Location = new Point(24, 42)
            };
            Controls.Add(lblTieuDe);
            lblTieuDe.BringToFront();

            Label lblTuNgay = new Label { Text = "Từ ngày:", AutoSize = true, Location = new Point(28, 91) };
            dtpTuNgay = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 130, Location = new Point(90, 86) };
            Label lblDenNgay = new Label { Text = "Đến ngày:", AutoSize = true, Location = new Point(245, 91) };
            dtpDenNgay = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 130, Location = new Point(315, 86) };
            btnThongKe = new Button { Text = "Thống kê", Width = 105, Height = 30, Location = new Point(465, 84) };
            btnHomNay = new Button { Text = "30 ngày gần nhất", Width = 130, Height = 30, Location = new Point(580, 84) };
            btnThongKe.Click += (s, e) => ThongKeDoanhThu();
            btnHomNay.Click += (s, e) =>
            {
                dtpTuNgay.Value = DateTime.Today.AddDays(-30);
                dtpDenNgay.Value = DateTime.Today;
                ThongKeDoanhThu();
            };
            Controls.AddRange(new Control[] { lblTuNgay, dtpTuNgay, lblDenNgay, dtpDenNgay, btnThongKe, btnHomNay });

            lblTongBan = TaoTheThongKe("TỔNG TIỀN BÁN", new Point(28, 135), Color.FromArgb(226, 240, 255));
            lblTongHoan = TaoTheThongKe("TIỀN ĐÃ HOÀN", new Point(285, 135), Color.FromArgb(255, 239, 230));
            lblDoanhThuThuan = TaoTheThongKe("DOANH THU THUẦN", new Point(542, 135), Color.FromArgb(225, 245, 232));
            lblSoDon = TaoTheThongKe("SỐ ĐƠN ĐÃ XÁC NHẬN", new Point(799, 135), Color.FromArgb(240, 235, 255));

            dgvBaoCao = new DataGridView
            {
                Location = new Point(28, 245),
                Size = new Size(1025, 380),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White
            };
            Controls.Add(dgvBaoCao);
            dgvBaoCao.BringToFront();
            lblTieuDe.BringToFront();
        }

        private Label TaoTheThongKe(string tieuDe, Point viTri, Color mauNen)
        {
            Panel pnl = new Panel
            {
                Location = viTri,
                Size = new Size(235, 88),
                BackColor = mauNen,
                BorderStyle = BorderStyle.FixedSingle
            };
            Label lblTen = new Label
            {
                Text = tieuDe,
                Location = new Point(12, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.DimGray
            };
            Label lblGiaTri = new Label
            {
                Text = "0",
                Location = new Point(12, 37),
                AutoSize = true,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 75, 125)
            };
            pnl.Controls.Add(lblTen);
            pnl.Controls.Add(lblGiaTri);
            Controls.Add(pnl);
            pnl.BringToFront();
            return lblGiaTri;
        }

        private void ThongKeDoanhThu()
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1);

            // Chỉ tính đơn bán đã xác nhận; báo giá chưa chuyển thành đơn không được tính doanh thu.
            DataTable dtBan = Functions.GetDataToTable(@"
                SELECT COUNT(*) AS SoDon, ISNULL(SUM(TongTien), 0) AS TongTienBan
                FROM DonBan
                WHERE TrangThai = N'Đã xác nhận'
                  AND NgayXacNhan >= @TuNgay AND NgayXacNhan < @DenNgay",
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay));

            // Tiền hoàn được tính riêng theo phiếu trả đã xác nhận, không JOIN trực tiếp với đơn/chi tiết bán
            // để tránh nhân đôi doanh thu khi một đơn có nhiều dòng chi tiết hoặc nhiều phiếu trả.
            DataTable dtTra = Functions.GetDataToTable(@"
                SELECT ISNULL(SUM(TongTienHoan), 0) AS TongTienHoan
                FROM PhieuTra
                WHERE TrangThai = N'Đã xác nhận'
                  AND NgayXacNhan >= @TuNgay AND NgayXacNhan < @DenNgay",
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay));

            decimal tongBan = Convert.ToDecimal(dtBan.Rows[0]["TongTienBan"]);
            decimal tongHoan = Convert.ToDecimal(dtTra.Rows[0]["TongTienHoan"]);
            int soDon = Convert.ToInt32(dtBan.Rows[0]["SoDon"]);

            lblTongBan.Text = tongBan.ToString("#,##0") + " đ";
            lblTongHoan.Text = tongHoan.ToString("#,##0") + " đ";
            lblDoanhThuThuan.Text = (tongBan - tongHoan).ToString("#,##0") + " đ";
            lblSoDon.Text = soDon.ToString("N0");

            DataTable dtChiTiet = Functions.GetDataToTable(@"
                SELECT Ngay, LoaiGiaoDich, MaPhieu, MaDonBan, DoiTac, SoTien, TrangThai
                FROM
                (
                    SELECT db.NgayXacNhan AS Ngay,
                           N'Bán hàng' AS LoaiGiaoDich,
                           db.MaDonBan AS MaPhieu,
                           db.MaDonBan,
                           ISNULL(kh.TenKH, N'') AS DoiTac,
                           db.TongTien AS SoTien,
                           db.TrangThai
                    FROM DonBan db
                    LEFT JOIN KhachHang kh ON kh.MaKH = db.MaKH
                    WHERE db.TrangThai = N'Đã xác nhận'
                      AND db.NgayXacNhan >= @TuNgay AND db.NgayXacNhan < @DenNgay

                    UNION ALL

                    SELECT pt.NgayXacNhan AS Ngay,
                           N'Trả hàng - hoàn tiền' AS LoaiGiaoDich,
                           pt.MaPhieuTra AS MaPhieu,
                           pt.MaDonBan,
                           ISNULL(kh.TenKH, N'') AS DoiTac,
                           -pt.TongTienHoan AS SoTien,
                           pt.TrangThai
                    FROM PhieuTra pt
                    INNER JOIN DonBan db ON db.MaDonBan = pt.MaDonBan
                    LEFT JOIN KhachHang kh ON kh.MaKH = db.MaKH
                    WHERE pt.TrangThai = N'Đã xác nhận'
                      AND pt.NgayXacNhan >= @TuNgay AND pt.NgayXacNhan < @DenNgay
                ) AS GiaoDich
                ORDER BY Ngay DESC, MaPhieu DESC",
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay));

            dgvBaoCao.DataSource = dtChiTiet;
            if (dgvBaoCao.Columns.Count > 0)
            {
                dgvBaoCao.Columns["Ngay"].HeaderText = "Ngày xác nhận";
                dgvBaoCao.Columns["Ngay"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                dgvBaoCao.Columns["LoaiGiaoDich"].HeaderText = "Loại giao dịch";
                dgvBaoCao.Columns["MaPhieu"].HeaderText = "Mã phiếu";
                dgvBaoCao.Columns["MaDonBan"].HeaderText = "Mã đơn bán";
                dgvBaoCao.Columns["DoiTac"].HeaderText = "Khách hàng";
                dgvBaoCao.Columns["SoTien"].HeaderText = "Số tiền (+ bán / - hoàn)";
                dgvBaoCao.Columns["SoTien"].DefaultCellStyle.Format = "#,##0 đ";
                dgvBaoCao.Columns["SoTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvBaoCao.Columns["TrangThai"].HeaderText = "Trạng thái";
            }
        }
    }
}
