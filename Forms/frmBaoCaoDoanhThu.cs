using QuanLyVanPhongPham.Class;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyVanPhongPham.Forms
{
    public partial class frmBaoCaoDoanhThu : Form
    {
        public frmBaoCaoDoanhThu()
        {
            InitializeComponent();
            Load += frmBaoCaoDoanhThu_Load;
        }

        private void frmBaoCaoDoanhThu_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            ThongKeDoanhThu();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            ThongKeDoanhThu();
        }

        private void btnHomNay_Click(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            ThongKeDoanhThu();
        }

        private void ThongKeDoanhThu()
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

                // Chỉ tính đơn bán đã xác nhận. Báo giá chưa chuyển thành đơn bán không được tính.
                DataTable dtBan = Functions.GetDataToTable(@"
                    SELECT COUNT(*) AS SoDon, ISNULL(SUM(TongTien), 0) AS TongTienBan
                    FROM DonBan
                    WHERE TrangThai = N'Đã xác nhận'
                      AND NgayXacNhan >= @TuNgay AND NgayXacNhan < @DenNgay",
                    new SqlParameter("@TuNgay", tuNgay),
                    new SqlParameter("@DenNgay", denNgay));

                // Phiếu trả được tính riêng để không nhân đôi tiền bán khi JOIN nhiều bảng chi tiết.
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

                DataTable chiTiet = Functions.GetDataToTable(@"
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

                dgvBaoCao.DataSource = chiTiet;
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
            catch (Exception ex)
            {
                MessageBox.Show("Không thể thống kê doanh thu:\n" + ex.Message,
                    "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
