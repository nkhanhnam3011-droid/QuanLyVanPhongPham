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
        private DateTimePicker dtpTuNgay;
        private DateTimePicker dtpDenNgay;
        private TextBox txtTuKhoa;
        private Button btnThongKe;
        private Button btnLamMoi;
        private Label lblTongMatHang;
        private Label lblTonThap;
        private Label lblTongNhap;
        private Label lblTongBan;
        private Label lblTongTra;
        private DataGridView dgvTonKho;

        public frmBaoCaoTonKho()
        {
            InitializeComponent();
            KhoiTaoGiaoDienBaoCao();
            Load += frmBaoCaoTonKho_Load;
        }

        private void frmBaoCaoTonKho_Load(object sender, EventArgs e)
        {
            try
            {
                dtpTuNgay.Value = DateTime.Today.AddDays(-30);
                dtpDenNgay.Value = DateTime.Today;
                ThongKeTonKho();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải báo cáo tồn kho:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KhoiTaoGiaoDienBaoCao()
        {
            Text = "Báo cáo tồn kho";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(950, 620);
            Size = new Size(1150, 720);

            Label lblTieuDe = new Label
            {
                Text = "BÁO CÁO TỒN KHO",
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 75, 125),
                AutoSize = true,
                Location = new Point(24, 42)
            };
            Controls.Add(lblTieuDe);

            Label lblTuNgay = new Label { Text = "Từ ngày:", AutoSize = true, Location = new Point(28, 91) };
            dtpTuNgay = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 130, Location = new Point(90, 86) };
            Label lblDenNgay = new Label { Text = "Đến ngày:", AutoSize = true, Location = new Point(245, 91) };
            dtpDenNgay = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 130, Location = new Point(315, 86) };
            Label lblTim = new Label { Text = "Tên/mã hàng:", AutoSize = true, Location = new Point(465, 91) };
            txtTuKhoa = new TextBox { Width = 180, Location = new Point(555, 86) };
            btnThongKe = new Button { Text = "Thống kê", Width = 100, Height = 30, Location = new Point(750, 84) };
            btnLamMoi = new Button { Text = "Làm mới", Width = 90, Height = 30, Location = new Point(860, 84) };
            btnThongKe.Click += (s, e) => ThongKeTonKho();
            btnLamMoi.Click += (s, e) =>
            {
                dtpTuNgay.Value = DateTime.Today.AddDays(-30);
                dtpDenNgay.Value = DateTime.Today;
                txtTuKhoa.Clear();
                ThongKeTonKho();
            };
            txtTuKhoa.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    ThongKeTonKho();
                }
            };
            Controls.AddRange(new Control[] { lblTuNgay, dtpTuNgay, lblDenNgay, dtpDenNgay, lblTim, txtTuKhoa, btnThongKe, btnLamMoi });

            lblTongMatHang = TaoTheThongKe("TỔNG MẶT HÀNG", new Point(28, 135), Color.FromArgb(226, 240, 255));
            lblTonThap = TaoTheThongKe("MẶT HÀNG TỒN THẤP", new Point(245, 135), Color.FromArgb(255, 239, 230));
            lblTongNhap = TaoTheThongKe("SL NHẬP ĐÃ XÁC NHẬN", new Point(462, 135), Color.FromArgb(225, 245, 232));
            lblTongBan = TaoTheThongKe("SL BÁN ĐÃ XÁC NHẬN", new Point(679, 135), Color.FromArgb(240, 235, 255));
            lblTongTra = TaoTheThongKe("SL HÀNG ĐÃ NHẬN TRẢ", new Point(896, 135), Color.FromArgb(245, 242, 225));

            dgvTonKho = new DataGridView
            {
                Location = new Point(28, 245),
                Size = new Size(1075, 400),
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
            Controls.Add(dgvTonKho);
            dgvTonKho.BringToFront();
            lblTieuDe.BringToFront();
        }

        private Label TaoTheThongKe(string tieuDe, Point viTri, Color mauNen)
        {
            Panel pnl = new Panel
            {
                Location = viTri,
                Size = new Size(195, 88),
                BackColor = mauNen,
                BorderStyle = BorderStyle.FixedSingle
            };
            Label lblTen = new Label
            {
                Text = tieuDe,
                Location = new Point(10, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Color.DimGray
            };
            Label lblGiaTri = new Label
            {
                Text = "0",
                Location = new Point(10, 38),
                AutoSize = true,
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.FromArgb(35, 75, 125)
            };
            pnl.Controls.Add(lblTen);
            pnl.Controls.Add(lblGiaTri);
            Controls.Add(pnl);
            pnl.BringToFront();
            return lblGiaTri;
        }

        private void ThongKeTonKho()
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1);
            string tuKhoa = txtTuKhoa.Text.Trim();

            // Tồn hiện tại lấy trực tiếp từ HangHoa.SoLuongTon.
            // Chỉ các phiếu nhập/bán/trả đã xác nhận mới được tính vào số lượng luân chuyển.
            DataTable dt = Functions.GetDataToTable(@"
                SELECT
                    hh.MaHang,
                    hh.TenHang,
                    lh.TenLoai,
                    dvt.TenDVT,
                    hh.SoLuongTon,
                    hh.MucTonToiThieu,
                    ISNULL(nhap.SoLuongNhap, 0) AS SoLuongNhap,
                    ISNULL(ban.SoLuongBan, 0) AS SoLuongBan,
                    ISNULL(tra.SoLuongTra, 0) AS SoLuongTra,
                    CASE
                        WHEN hh.TrangThai = 0 THEN N'Ngừng kinh doanh'
                        WHEN hh.SoLuongTon <= hh.MucTonToiThieu THEN N'Tồn thấp'
                        ELSE N'Bình thường'
                    END AS TinhTrang,
                    hh.TrangThai
                FROM HangHoa hh
                INNER JOIN LoaiHang lh ON lh.MaLoai = hh.MaLoai
                INNER JOIN DonViTinh dvt ON dvt.MaDVT = hh.MaDVT
                LEFT JOIN
                (
                    SELECT ct.MaHang, SUM(ct.SoLuong) AS SoLuongNhap
                    FROM ChiTietNhap ct
                    INNER JOIN PhieuNhap pn ON pn.MaPhieuNhap = ct.MaPhieuNhap
                    WHERE pn.TrangThai = N'Đã xác nhận'
                      AND pn.NgayXacNhan >= @TuNgay AND pn.NgayXacNhan < @DenNgay
                    GROUP BY ct.MaHang
                ) nhap ON nhap.MaHang = hh.MaHang
                LEFT JOIN
                (
                    SELECT ct.MaHang, SUM(ct.SoLuong) AS SoLuongBan
                    FROM ChiTietBan ct
                    INNER JOIN DonBan db ON db.MaDonBan = ct.MaDonBan
                    WHERE db.TrangThai = N'Đã xác nhận'
                      AND db.NgayXacNhan >= @TuNgay AND db.NgayXacNhan < @DenNgay
                    GROUP BY ct.MaHang
                ) ban ON ban.MaHang = hh.MaHang
                LEFT JOIN
                (
                    SELECT ctb.MaHang, SUM(ctt.SoLuongTra) AS SoLuongTra
                    FROM ChiTietTra ctt
                    INNER JOIN ChiTietBan ctb ON ctb.MaChiTietBan = ctt.MaChiTietBan
                    INNER JOIN PhieuTra pt ON pt.MaPhieuTra = ctt.MaPhieuTra
                    WHERE pt.TrangThai = N'Đã xác nhận'
                      AND pt.NgayXacNhan >= @TuNgay AND pt.NgayXacNhan < @DenNgay
                    GROUP BY ctb.MaHang
                ) tra ON tra.MaHang = hh.MaHang
                WHERE (@TuKhoa = N'' OR hh.MaHang LIKE @TimKiem OR hh.TenHang LIKE @TimKiem)
                ORDER BY
                    CASE WHEN hh.TrangThai = 1 AND hh.SoLuongTon <= hh.MucTonToiThieu THEN 0 ELSE 1 END,
                    hh.TenHang",
                new SqlParameter("@TuNgay", tuNgay),
                new SqlParameter("@DenNgay", denNgay),
                new SqlParameter("@TuKhoa", tuKhoa),
                new SqlParameter("@TimKiem", "%" + tuKhoa + "%"));

            dgvTonKho.DataSource = dt;
            if (dgvTonKho.Columns.Count > 0)
            {
                dgvTonKho.Columns["MaHang"].HeaderText = "Mã hàng";
                dgvTonKho.Columns["TenHang"].HeaderText = "Tên hàng";
                dgvTonKho.Columns["TenLoai"].HeaderText = "Loại hàng";
                dgvTonKho.Columns["TenDVT"].HeaderText = "Đơn vị tính";
                dgvTonKho.Columns["SoLuongTon"].HeaderText = "Tồn hiện tại";
                dgvTonKho.Columns["MucTonToiThieu"].HeaderText = "Mức tồn tối thiểu";
                dgvTonKho.Columns["SoLuongNhap"].HeaderText = "SL nhập trong kỳ";
                dgvTonKho.Columns["SoLuongBan"].HeaderText = "SL bán trong kỳ";
                dgvTonKho.Columns["SoLuongTra"].HeaderText = "SL nhận trả trong kỳ";
                dgvTonKho.Columns["TinhTrang"].HeaderText = "Tình trạng";
                dgvTonKho.Columns["TrangThai"].Visible = false;
            }

            lblTongMatHang.Text = dt.Rows.Count.ToString("N0");
            int soMatHangTonThap = 0;
            long tongNhap = 0, tongBan = 0, tongTra = 0;
            foreach (DataRow row in dt.Rows)
            {
                bool dangKinhDoanh = Convert.ToBoolean(row["TrangThai"]);
                int ton = Convert.ToInt32(row["SoLuongTon"]);
                int mucToiThieu = Convert.ToInt32(row["MucTonToiThieu"]);
                if (dangKinhDoanh && ton <= mucToiThieu)
                    soMatHangTonThap++;
                tongNhap += Convert.ToInt64(row["SoLuongNhap"]);
                tongBan += Convert.ToInt64(row["SoLuongBan"]);
                tongTra += Convert.ToInt64(row["SoLuongTra"]);
            }
            lblTonThap.Text = soMatHangTonThap.ToString("N0");
            lblTongNhap.Text = tongNhap.ToString("N0");
            lblTongBan.Text = tongBan.ToString("N0");
            lblTongTra.Text = tongTra.ToString("N0");
        }
    }
}
