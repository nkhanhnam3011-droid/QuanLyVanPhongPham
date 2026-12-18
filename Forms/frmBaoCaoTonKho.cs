using QuanLyVanPhongPham.Class;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyVanPhongPham.Forms
{
    public partial class frmBaoCaoTonKho : Form
    {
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

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            ThongKeTonKho();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            txtTuKhoa.Clear();
            ThongKeTonKho();
        }

        private void txtTuKhoa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ThongKeTonKho();
            }
        }

        private void ThongKeTonKho()
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DateTime tuNgay = dtpTuNgay.Value.Date;
                DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1);
                string tuKhoa = txtTuKhoa.Text.Trim();

                // Tồn hiện tại đọc từ HangHoa.SoLuongTon.
                // Số nhập, bán, nhận trả chỉ lấy chứng từ đã xác nhận trong kỳ.
                // Các phần tổng hợp được JOIN riêng để không nhân bản số lượng.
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
                    if (dangKinhDoanh && ton <= mucToiThieu) soMatHangTonThap++;
                    tongNhap += Convert.ToInt64(row["SoLuongNhap"]);
                    tongBan += Convert.ToInt64(row["SoLuongBan"]);
                    tongTra += Convert.ToInt64(row["SoLuongTra"]);
                }

                lblTonThap.Text = soMatHangTonThap.ToString("N0");
                lblTongNhap.Text = tongNhap.ToString("N0");
                lblTongBan.Text = tongBan.ToString("N0");
                lblTongTra.Text = tongTra.ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải báo cáo tồn kho:\n" + ex.Message,
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
