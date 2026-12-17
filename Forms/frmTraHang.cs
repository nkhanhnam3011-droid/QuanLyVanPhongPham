using QLVanPhongPham;
using QuanLyVanPhongPham.Class;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace QuanLyVanPhongPham.Forms
{
    public partial class frmTraHang : Form
    {
        private DataTable tblDanhSach;
        private DataTable tblDonBanGoc;
        private DataTable tblChiTiet;

        private string maPhieuDangChon = "";
        private string trangThaiHienTai = "";
        private bool laPhieuMoi = false;
        private bool daThayDoi = false;
        private bool dangNap = false;

        public frmTraHang()
        {
            InitializeComponent();
        }

        private void frmTraHang_Load(object sender, EventArgs e)
        {
            try
            {
                FunctionsDTung.DongBoPhienDangNhap();
                if (!FunctionsDTung.YeuCauQuyen("mở Quản lý Phiếu trả hàng", "ADMIN", "KHO", "BANHANG", "KETOAN"))
                {
                    Close();
                    return;
                }

                lblNguoiDung.Text = FunctionsDTung.TenDangNhapHienTai;
                lnkDangXuat.Click += lnkDangXuat_Click;

                PhanQuyenMenu();
                cboLocTrangThai.Items.AddRange(new object[] { "-- Tất cả --", "Nháp", "Đã xác nhận", "Đã hủy" });
                cboLocTrangThai.SelectedIndex = 0;

                dtpLocTuNgay.Value = DateTime.Today.AddDays(-30);
                dtpLocDenNgay.Value = DateTime.Today;
                chkLocNgay.Checked = false;
                dtpLocTuNgay.Enabled = false;
                dtpLocDenNgay.Enabled = false;

                Load_ComboDonBan();
                Load_DanhSachPhieuTra();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi mở Phiếu trả hàng:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 1. Nạp dữ liệu lên ComboBox và DataGridView

        private void Load_ComboDonBan()
        {
            string sql = "SELECT db.MaDonBan, (db.MaDonBan + ' - ' + kh.TenKH + ' (' + db.LoaiDon + ')') AS HienThi " +
                         "FROM DonBan db INNER JOIN KhachHang kh ON db.MaKH = kh.MaKH " +
                         "WHERE db.TrangThai = N'Đã xác nhận' ORDER BY db.NgayXacNhan DESC, db.MaDonBan DESC";
            dangNap = true;
            Functions.FillCombo(sql, cboDonBan, "MaDonBan", "HienThi");
            dangNap = false;
        }

        private void Load_DonBanGoc(string maDonBan)
        {
            string sql =
                "SELECT ctb.MaChiTietBan, ctb.MaHang, h.TenHang, ctb.SoLuong AS DaBan, " +
                "       ISNULL(SUM(CASE WHEN pt.TrangThai = N'Đã xác nhận' THEN ctt.SoLuongTra ELSE 0 END), 0) AS DaTra, " +
                "       ctb.SoLuong - ISNULL(SUM(CASE WHEN pt.TrangThai = N'Đã xác nhận' THEN ctt.SoLuongTra ELSE 0 END), 0) AS ConDuocTra, " +
                "       CAST(ROUND(ctb.DonGiaBan * (100.0 - ctb.TyLeChietKhau) / 100.0, 2) AS DECIMAL(18,2)) AS DonGiaSauCK, " +
                "       ctb.ThanhTien AS ThanhTienGoc, " +
                "       ISNULL(SUM(CASE WHEN pt.TrangThai = N'Đã xác nhận' THEN ctt.TienHoan ELSE 0 END), 0) AS DaHoan, " +
                "       (ctb.MaHang + ' - ' + h.TenHang) AS HienThi " +
                "FROM ChiTietBan ctb " +
                "INNER JOIN HangHoa h ON ctb.MaHang = h.MaHang " +
                "LEFT JOIN ChiTietTra ctt ON ctt.MaChiTietBan = ctb.MaChiTietBan " +
                "LEFT JOIN PhieuTra pt ON pt.MaPhieuTra = ctt.MaPhieuTra " +
                "WHERE ctb.MaDonBan = @MaDB " +
                "GROUP BY ctb.MaChiTietBan, ctb.MaHang, h.TenHang, ctb.SoLuong, ctb.DonGiaBan, ctb.TyLeChietKhau, ctb.ThanhTien " +
                "ORDER BY ctb.MaHang";

            tblDonBanGoc = Functions.GetDataToTable(sql, new SqlParameter("@MaDB", maDonBan ?? ""));
            dgvDonBanGoc.DataSource = tblDonBanGoc;

            dgvDonBanGoc.Columns["MaChiTietBan"].Visible = false;
            dgvDonBanGoc.Columns["ThanhTienGoc"].Visible = false;
            dgvDonBanGoc.Columns["DaHoan"].Visible = false;
            dgvDonBanGoc.Columns["HienThi"].Visible = false;

            dgvDonBanGoc.Columns["MaHang"].HeaderText = "Mã hàng";
            dgvDonBanGoc.Columns["TenHang"].HeaderText = "Tên hàng";
            dgvDonBanGoc.Columns["DaBan"].HeaderText = "Đã bán";
            dgvDonBanGoc.Columns["DaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDonBanGoc.Columns["DaTra"].HeaderText = "Đã trả";
            dgvDonBanGoc.Columns["DaTra"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDonBanGoc.Columns["ConDuocTra"].HeaderText = "Còn trả";
            dgvDonBanGoc.Columns["ConDuocTra"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDonBanGoc.Columns["DonGiaSauCK"].HeaderText = "Giá sau CK";
            dgvDonBanGoc.Columns["DonGiaSauCK"].DefaultCellStyle.Format = "#,##0.## đ";
            dgvDonBanGoc.Columns["DonGiaSauCK"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dangNap = true;
            cboHangHoa.ValueMember = "MaChiTietBan";
            cboHangHoa.DisplayMember = "HienThi";
            cboHangHoa.DataSource = tblDonBanGoc;
            cboHangHoa.SelectedIndex = -1;
            dangNap = false;
        }

        private void Load_DanhSachPhieuTra()
        {
            List<SqlParameter> thamSo = new List<SqlParameter>();
            string sql = "SELECT pt.MaPhieuTra, pt.NgayLap, pt.MaDonBan, kh.TenKH, pt.TongTienHoan, pt.TrangThai " +
                         "FROM PhieuTra pt " +
                         "INNER JOIN DonBan db ON pt.MaDonBan = db.MaDonBan " +
                         "INNER JOIN KhachHang kh ON db.MaKH = kh.MaKH WHERE 1 = 1 ";

            string tuKhoa = txtTuKhoa.Text.Trim();
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                sql += "AND (pt.MaPhieuTra LIKE @TuKhoa OR pt.MaDonBan LIKE @TuKhoa OR kh.TenKH LIKE @TuKhoa) ";
                thamSo.Add(new SqlParameter("@TuKhoa", "%" + tuKhoa + "%"));
            }
            if (cboLocTrangThai.SelectedIndex > 0)
            {
                sql += "AND pt.TrangThai = @TrangThai ";
                thamSo.Add(new SqlParameter("@TrangThai", cboLocTrangThai.Text));
            }
            if (chkLocNgay.Checked)
            {
                sql += "AND pt.NgayLap >= @TuNgay AND pt.NgayLap < DATEADD(DAY, 1, @DenNgay) ";
                thamSo.Add(new SqlParameter("@TuNgay", dtpLocTuNgay.Value.Date));
                thamSo.Add(new SqlParameter("@DenNgay", dtpLocDenNgay.Value.Date));
            }
            sql += "ORDER BY pt.NgayLap DESC, pt.MaPhieuTra DESC";

            tblDanhSach = Functions.GetDataToTable(sql, thamSo.ToArray());
            dgvDanhSachPhieuTra.DataSource = tblDanhSach;

            dgvDanhSachPhieuTra.Columns["MaPhieuTra"].HeaderText = "Mã phiếu";
            dgvDanhSachPhieuTra.Columns["NgayLap"].HeaderText = "Ngày lập";
            dgvDanhSachPhieuTra.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvDanhSachPhieuTra.Columns["MaDonBan"].HeaderText = "Đơn bán gốc";
            dgvDanhSachPhieuTra.Columns["TenKH"].HeaderText = "Khách hàng";
            dgvDanhSachPhieuTra.Columns["TongTienHoan"].HeaderText = "Tổng tiền hoàn";
            dgvDanhSachPhieuTra.Columns["TongTienHoan"].DefaultCellStyle.Format = "#,##0 đ";
            dgvDanhSachPhieuTra.Columns["TongTienHoan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDanhSachPhieuTra.Columns["TrangThai"].HeaderText = "Trạng thái";

            if (tblDanhSach.Rows.Count == 0)
            {
                ResetValues();
                return;
            }

            int dongChon = 0;
            for (int i = 0; i < tblDanhSach.Rows.Count; i++)
            {
                if (Convert.ToString(tblDanhSach.Rows[i]["MaPhieuTra"]) == maPhieuDangChon)
                {
                    dongChon = i;
                    break;
                }
            }

            dgvDanhSachPhieuTra.ClearSelection();
            dgvDanhSachPhieuTra.Rows[dongChon].Selected = true;
            dgvDanhSachPhieuTra.CurrentCell = dgvDanhSachPhieuTra.Rows[dongChon].Cells[0];
            HienThiPhieuTra(Convert.ToString(tblDanhSach.Rows[dongChon]["MaPhieuTra"]));
        }

        private void Load_ChiTiet(string maPT)
        {
            string sql = "SELECT ctt.MaChiTietBan, ctb.MaHang, h.TenHang, ctt.SoLuongTra, ctt.DonGiaHoan, ctt.TienHoan " +
                         "FROM ChiTietTra ctt " +
                         "INNER JOIN ChiTietBan ctb ON ctt.MaChiTietBan = ctb.MaChiTietBan " +
                         "INNER JOIN HangHoa h ON ctb.MaHang = h.MaHang " +
                         "WHERE ctt.MaPhieuTra = @MaPT ORDER BY ctb.MaHang";

            tblChiTiet = Functions.GetDataToTable(sql, new SqlParameter("@MaPT", maPT ?? ""));
            dgvChiTietTra.DataSource = tblChiTiet;

            dgvChiTietTra.Columns["MaChiTietBan"].Visible = false;
            dgvChiTietTra.Columns["MaHang"].HeaderText = "Mã hàng";
            dgvChiTietTra.Columns["TenHang"].HeaderText = "Tên hàng";
            dgvChiTietTra.Columns["SoLuongTra"].HeaderText = "SL trả";
            dgvChiTietTra.Columns["SoLuongTra"].DefaultCellStyle.Format = "#,##0";
            dgvChiTietTra.Columns["SoLuongTra"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvChiTietTra.Columns["DonGiaHoan"].HeaderText = "Đơn giá hoàn";
            dgvChiTietTra.Columns["DonGiaHoan"].DefaultCellStyle.Format = "#,##0.## đ";
            dgvChiTietTra.Columns["DonGiaHoan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvChiTietTra.Columns["TienHoan"].HeaderText = "Tiền hoàn";
            dgvChiTietTra.Columns["TienHoan"].DefaultCellStyle.Format = "#,##0 đ";
            dgvChiTietTra.Columns["TienHoan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            TinhTongTienHoan();
        }

        private void HienThiPhieuTra(string maPT)
        {
            string sql = "SELECT pt.MaPhieuTra, pt.NgayLap, pt.MaDonBan, pt.TrangThai, pt.LyDoTra, pt.LyDoHuy, " +
                         "(tkLap.TenDangNhap + ' - ' + tkLap.HoTen) AS TenNguoiLap, " +
                         "ISNULL(tkXN.TenDangNhap + ' - ' + tkXN.HoTen, N'') AS TenNguoiXacNhan " +
                         "FROM PhieuTra pt INNER JOIN TaiKhoan tkLap ON pt.NguoiLap = tkLap.MaTaiKhoan " +
                         "LEFT JOIN TaiKhoan tkXN ON pt.NguoiXacNhan = tkXN.MaTaiKhoan " +
                         "WHERE pt.MaPhieuTra = @MaPT";

            DataTable dt = Functions.GetDataToTable(sql, new SqlParameter("@MaPT", maPT));
            if (dt.Rows.Count == 0)
            {
                ResetValues();
                return;
            }

            DataRow r = dt.Rows[0];
            string maDonBan = Convert.ToString(r["MaDonBan"]);

            dangNap = true;
            maPhieuDangChon = Convert.ToString(r["MaPhieuTra"]);
            trangThaiHienTai = Convert.ToString(r["TrangThai"]);
            laPhieuMoi = false;
            daThayDoi = false;

            txtMaPT.Text = maPhieuDangChon;
            dtpNgayLap.Value = Convert.ToDateTime(r["NgayLap"]);
            cboDonBan.SelectedValue = maDonBan;
            txtTrangThai.Text = trangThaiHienTai;
            txtNguoiLap.Text = Convert.ToString(r["TenNguoiLap"]);
            txtNguoiXacNhan.Text = r["TenNguoiXacNhan"] == DBNull.Value ? "" : Convert.ToString(r["TenNguoiXacNhan"]);
            txtLyDoTra.Text = r["LyDoTra"] == DBNull.Value ? "" : Convert.ToString(r["LyDoTra"]);
            txtLyDoHuy.Text = r["LyDoHuy"] == DBNull.Value ? "" : Convert.ToString(r["LyDoHuy"]);
            dangNap = false;

            Load_DonBanGoc(maDonBan);
            ResetValuesHang();
            Load_ChiTiet(maPT);
            CapNhatNut();
        }

        // 2. Hàm phụ trợ trạng thái, tính tiền và kiểm tra thay đổi

        private bool DuocLapSua()
        {
            return FunctionsDTung.CoQuyen("ADMIN", "BANHANG") && trangThaiHienTai == "Nháp" && maPhieuDangChon != "";
        }

        private void ResetValues()
        {
            dangNap = true;
            maPhieuDangChon = "";
            trangThaiHienTai = "";
            laPhieuMoi = false;
            daThayDoi = false;

            txtMaPT.Text = "";
            dtpNgayLap.Value = DateTime.Now;
            cboDonBan.SelectedIndex = -1;
            txtTrangThai.Text = "";
            txtNguoiLap.Text = "";
            txtNguoiXacNhan.Text = "";
            txtLyDoTra.Text = "";
            txtLyDoHuy.Text = "";
            dangNap = false;

            Load_DonBanGoc("");
            ResetValuesHang();
            Load_ChiTiet("");
            CapNhatNut();
        }

        private void ResetValuesHang()
        {
            dangNap = true;
            cboHangHoa.SelectedIndex = -1;
            txtSoLuongTra.Text = "";
            txtDonGiaHoan.Text = "";
            dangNap = false;
        }

        private void TinhTongTienHoan()
        {
            decimal tong = 0;
            if (tblChiTiet != null)
            {
                foreach (DataRow row in tblChiTiet.Rows)
                    tong += Convert.ToDecimal(row["TienHoan"]);
            }
            txtTongTienHoan.Text = FunctionsDTung.DinhDangTien(tong);
        }

        private void CapNhatNut()
        {
            bool coQuyenLap = FunctionsDTung.CoQuyen("ADMIN", "BANHANG");
            bool coQuyenXacNhan = FunctionsDTung.CoQuyen("ADMIN", "KHO");
            bool coQuyenHuy = FunctionsDTung.CoQuyen("ADMIN", "BANHANG", "KHO");

            bool duocSua = DuocLapSua();
            bool coDong = tblChiTiet != null && tblChiTiet.Rows.Count > 0;
            bool coDonBan = cboDonBan.SelectedIndex != -1 && cboDonBan.SelectedValue != null;
            bool daLuuNhap = !laPhieuMoi && !daThayDoi && trangThaiHienTai == "Nháp" && maPhieuDangChon != "";

            // Ẩn phần 1 (Tìm kiếm & Danh sách) khi lập mới để giao diện gọn hơn
            grpDanhSach.Visible = !laPhieuMoi;
            grpThongTinChung.Top = laPhieuMoi ? 58 : 220;
            grpChiTiet.Top = laPhieuMoi ? 200 : 362;
            grpChiTiet.Height = btnLapMoi.Top - 8 - grpChiTiet.Top;

            cboDonBan.Enabled = duocSua && !coDong;
            txtLyDoTra.ReadOnly = !duocSua;
            cboHangHoa.Enabled = duocSua && coDonBan;
            txtSoLuongTra.ReadOnly = !(duocSua && coDonBan);
            btnThemDong.Enabled = duocSua && coDonBan;
            btnXoaDong.Enabled = duocSua && dgvChiTietTra.CurrentRow != null && coDong;

            btnLapMoi.Enabled = coQuyenLap && !daThayDoi;
            btnLuu.Enabled = duocSua && daThayDoi;
            btnBoQua.Enabled = coQuyenLap && daThayDoi;
            btnXacNhan.Enabled = coQuyenXacNhan && daLuuNhap && coDong;
            btnHuy.Enabled = coQuyenHuy && daLuuNhap;
        }

        private bool KiemTraChuaLuu(string hanhDong)
        {
            if (!daThayDoi)
                return true;

            return MessageBox.Show(
                "Phiếu trả đang có thay đổi chưa lưu. Bạn có muốn bỏ qua để " + hanhDong + "?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;
        }

        // 3. Tìm kiếm, lọc và chọn phiếu trên danh sách

        private void chkLocNgay_CheckedChanged(object sender, EventArgs e)
        {
            dtpLocTuNgay.Enabled = chkLocNgay.Checked;
            dtpLocDenNgay.Enabled = chkLocNgay.Checked;
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            if (!KiemTraChuaLuu("lọc lại danh sách"))
                return;

            if (chkLocNgay.Checked && dtpLocTuNgay.Value.Date > dtpLocDenNgay.Value.Date)
            {
                MessageBox.Show("Từ ngày phải nhỏ hơn hoặc bằng Đến ngày!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                daThayDoi = false;
                Load_DanhSachPhieuTra();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lọc danh sách:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            if (!KiemTraChuaLuu("làm mới danh sách"))
                return;

            txtTuKhoa.Text = "";
            cboLocTrangThai.SelectedIndex = 0;
            chkLocNgay.Checked = false;
            dtpLocTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpLocDenNgay.Value = DateTime.Today;

            try
            {
                daThayDoi = false;
                Load_DanhSachPhieuTra();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi làm mới danh sách:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvDanhSachPhieuTra_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string maDuocChon = Convert.ToString(dgvDanhSachPhieuTra.Rows[e.RowIndex].Cells["MaPhieuTra"].Value);
            if (string.IsNullOrEmpty(maDuocChon) || maDuocChon == maPhieuDangChon)
                return;

            if (!KiemTraChuaLuu("xem phiếu khác"))
                return;

            try
            {
                HienThiPhieuTra(maDuocChon);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đọc phiếu trả:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 4. Nhập thông tin chung và chi tiết hàng trả

        private void cboDonBan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || !DuocLapSua())
                return;

            string maDB = cboDonBan.SelectedValue == null ? "" : Convert.ToString(cboDonBan.SelectedValue);
            Load_DonBanGoc(maDB);
            ResetValuesHang();
            daThayDoi = true;
            CapNhatNut();
        }

        private void txtLyDoTra_TextChanged(object sender, EventArgs e)
        {
            if (dangNap || !DuocLapSua())
                return;

            daThayDoi = true;
            CapNhatNut();
        }

        private void cboHangHoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (dangNap || cboHangHoa.SelectedIndex == -1 || cboHangHoa.SelectedItem == null)
            {
                txtDonGiaHoan.Text = "";
                return;
            }

            DataRowView hang = (DataRowView)cboHangHoa.SelectedItem;
            decimal donGiaSauCK = Convert.ToDecimal(hang["DonGiaSauCK"]);
            txtDonGiaHoan.Text = donGiaSauCK.ToString("#,##0.##") + " đ";
        }

        private void txtSoLuongTra_KeyPress(object sender, KeyPressEventArgs e)
        {
            FunctionsDTung.ChiChoNhapSoNguyen(sender, e);
        }

        private void dgvChiTietTra_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            CapNhatNut();
        }

        private void btnThemDong_Click(object sender, EventArgs e)
        {
            if (!FunctionsDTung.YeuCauQuyen("thêm mặt hàng trả", "ADMIN", "BANHANG"))
                return;

            if (!DuocLapSua())
            {
                MessageBox.Show("Phiếu trả hiện không ở trạng thái Nháp cho phép sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboDonBan.SelectedIndex == -1 || cboDonBan.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Đơn bán gốc đã xác nhận trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboDonBan.Focus();
                return;
            }
            if (cboHangHoa.SelectedIndex == -1 || cboHangHoa.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn mặt hàng cần trả!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboHangHoa.Focus();
                return;
            }

            int soLuongTra;
            if (!int.TryParse(txtSoLuongTra.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out soLuongTra) || soLuongTra <= 0)
            {
                MessageBox.Show("Số lượng trả phải là số nguyên dương lớn hơn 0!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuongTra.Focus();
                return;
            }

            DataRowView hang = (DataRowView)cboHangHoa.SelectedItem;
            int maCTB = Convert.ToInt32(hang["MaChiTietBan"]);
            string maHang = Convert.ToString(hang["MaHang"]);
            string tenHang = Convert.ToString(hang["TenHang"]);
            int conDuocTra = Convert.ToInt32(hang["ConDuocTra"]);
            decimal donGiaHoan = Convert.ToDecimal(hang["DonGiaSauCK"]);
            decimal thanhTienGoc = Convert.ToDecimal(hang["ThanhTienGoc"]);
            decimal daHoan = Convert.ToDecimal(hang["DaHoan"]);

            DataRow dongCu = null;
            foreach (DataRow row in tblChiTiet.Rows)
            {
                if (Convert.ToInt32(row["MaChiTietBan"]) == maCTB)
                {
                    dongCu = row;
                    break;
                }
            }

            int slMoi = (dongCu != null ? Convert.ToInt32(dongCu["SoLuongTra"]) : 0) + soLuongTra;
            if (slMoi > conDuocTra)
            {
                MessageBox.Show(
                    "Số lượng trả (" + slMoi + ") vượt quá số lượng còn được trả (" + conDuocTra + ") của mặt hàng \"" + tenHang + "\"!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuongTra.Focus();
                return;
            }

            decimal tienHoan = FunctionsDTung.TinhTienHoan(slMoi, conDuocTra, donGiaHoan, thanhTienGoc, daHoan);
            if (dongCu != null)
            {
                dongCu["SoLuongTra"] = slMoi;
                dongCu["DonGiaHoan"] = donGiaHoan;
                dongCu["TienHoan"] = tienHoan;
            }
            else
            {
                tblChiTiet.Rows.Add(maCTB, maHang, tenHang, slMoi, donGiaHoan, tienHoan);
            }

            daThayDoi = true;
            ResetValuesHang();
            TinhTongTienHoan();
            CapNhatNut();
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (!FunctionsDTung.YeuCauQuyen("xóa dòng hàng trả", "ADMIN", "BANHANG") || !DuocLapSua())
                return;

            if (dgvChiTietTra.CurrentRow == null || tblChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng mặt hàng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int maCTB = Convert.ToInt32(dgvChiTietTra.CurrentRow.Cells["MaChiTietBan"].Value);
            string maHang = Convert.ToString(dgvChiTietTra.CurrentRow.Cells["MaHang"].Value);
            string tenHang = Convert.ToString(dgvChiTietTra.CurrentRow.Cells["TenHang"].Value);
            if (MessageBox.Show("Xóa mặt hàng \"" + maHang + " - " + tenHang + "\" khỏi phiếu trả?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            for (int i = 0; i < tblChiTiet.Rows.Count; i++)
            {
                if (Convert.ToInt32(tblChiTiet.Rows[i]["MaChiTietBan"]) == maCTB)
                {
                    tblChiTiet.Rows.RemoveAt(i);
                    break;
                }
            }

            daThayDoi = true;
            TinhTongTienHoan();
            CapNhatNut();
        }

        // 5. Các nút nghiệp vụ (Lập mới, Lưu, Bỏ qua, Xác nhận, Hủy, Đóng)

        private void btnLapMoi_Click(object sender, EventArgs e)
        {
            if (!FunctionsDTung.YeuCauQuyen("lập mới phiếu trả hàng", "ADMIN", "BANHANG"))
                return;
            if (daThayDoi)
            {
                MessageBox.Show("Vui lòng Lưu hoặc Bỏ qua phiếu đang sửa trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                dangNap = true;
                maPhieuDangChon = FunctionsDTung.TaoMaChungTu("PhieuTra", "MaPhieuTra", "PT");
                trangThaiHienTai = "Nháp";
                laPhieuMoi = true;
                daThayDoi = true;

                txtMaPT.Text = maPhieuDangChon;
                dtpNgayLap.Value = DateTime.Now;
                cboDonBan.SelectedIndex = -1;
                txtTrangThai.Text = "Nháp";
                txtNguoiLap.Text = FunctionsDTung.TenDangNhapHienTai + " - " + FunctionsDTung.HoTenHienTai;
                txtNguoiXacNhan.Text = "";
                txtLyDoTra.Text = "";
                txtLyDoHuy.Text = "";
                dangNap = false;

                Load_DonBanGoc("");
                ResetValuesHang();
                Load_ChiTiet("");
                CapNhatNut();
                cboDonBan.Focus();
            }
            catch (Exception ex)
            {
                dangNap = false;
                MessageBox.Show("Lỗi khi lập phiếu trả mới:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!FunctionsDTung.YeuCauQuyen("lưu phiếu trả hàng", "ADMIN", "BANHANG"))
                return;

            if (!DuocLapSua())
            {
                MessageBox.Show("Chỉ được lưu phiếu trả đang ở trạng thái Nháp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboDonBan.SelectedIndex == -1 || cboDonBan.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Đơn bán gốc đã xác nhận!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboDonBan.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtLyDoTra.Text))
            {
                MessageBox.Show("Vui lòng nhập Lý do trả hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLyDoTra.Focus();
                return;
            }
            if (tblChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Phiếu trả phải có ít nhất một dòng mặt hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboHangHoa.Focus();
                return;
            }

            try
            {
                string maPT = maPhieuDangChon;
                string maDB = Convert.ToString(cboDonBan.SelectedValue);
                FunctionsDTung.LuuPhieuTra(maPT, dtpNgayLap.Value, maDB, FunctionsDTung.MaTaiKhoanHienTai, txtLyDoTra.Text, tblChiTiet, laPhieuMoi);

                laPhieuMoi = false;
                daThayDoi = false;
                Load_DanhSachPhieuTra();

                MessageBox.Show("Đã lưu phiếu trả " + maPT + " thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu phiếu trả:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            if (!daThayDoi)
                return;

            if (MessageBox.Show("Hủy bỏ các thay đổi chưa lưu của phiếu trả này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (laPhieuMoi)
                {
                    laPhieuMoi = false;
                    daThayDoi = false;
                    maPhieuDangChon = "";
                    Load_DanhSachPhieuTra();
                }
                else
                {
                    HienThiPhieuTra(maPhieuDangChon);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi khôi phục dữ liệu:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (!FunctionsDTung.YeuCauQuyen("xác nhận nhập lại kho", "ADMIN", "KHO"))
                return;

            if (laPhieuMoi || daThayDoi)
            {
                MessageBox.Show("Vui lòng bấm \"Lưu\" trước khi xác nhận nhập lại kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (trangThaiHienTai != "Nháp" || tblChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Chỉ phiếu Nháp có chi tiết mặt hàng mới được xác nhận!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Xác nhận đã kiểm tra hàng trả đạt chuẩn cho phiếu " + maPhieuDangChon + "?\nSố lượng trả sẽ được cộng lại vào tồn kho.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                string maPT = maPhieuDangChon;
                FunctionsDTung.XacNhanPhieuTra(maPT, FunctionsDTung.MaTaiKhoanHienTai);
                Load_DanhSachPhieuTra();
                MessageBox.Show("Đã xác nhận phiếu trả " + maPT + " và cộng lại tồn kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xác nhận phiếu trả:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (!FunctionsDTung.YeuCauQuyen("hủy phiếu trả hàng", "ADMIN", "BANHANG", "KHO"))
                return;

            if (laPhieuMoi || daThayDoi)
            {
                MessageBox.Show("Vui lòng bấm \"Lưu\" trước khi hủy phiếu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (trangThaiHienTai != "Nháp")
            {
                MessageBox.Show("Không thể hủy phiếu đã xác nhận hoặc đã hủy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string lyDoMacDinh = FunctionsDTung.CoQuyen("KHO")
                ? "Hàng trả thực tế bị hỏng, không đủ điều kiện nhập lại kho"
                : "";
            string lyDo = FunctionsDTung.NhapLyDoHuy("Lý do hủy phiếu trả", "Nhập lý do hủy phiếu trả " + maPhieuDangChon + ":", lyDoMacDinh);
            if (string.IsNullOrEmpty(lyDo))
                return;

            try
            {
                string maPT = maPhieuDangChon;
                FunctionsDTung.HuyPhieuTra(maPT, lyDo);
                Load_DanhSachPhieuTra();
                MessageBox.Show("Đã hủy phiếu trả " + maPT + ".", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hủy phiếu trả:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmTraHang_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!KiemTraChuaLuu("đóng màn hình"))
                e.Cancel = true;
        }

        // 6. Điều hướng thanh menu

        private void PhanQuyenMenu()
        {
            mnuTaiKhoan.Visible = FunctionsDTung.CoQuyen("ADMIN");
            mnuKhachHang.Visible = FunctionsDTung.CoQuyen("ADMIN", "BANHANG", "KETOAN");
            mnuNhaCungCap.Visible = FunctionsDTung.CoQuyen("ADMIN", "KHO", "KETOAN");
            mnuBaoGia.Visible = FunctionsDTung.CoQuyen("ADMIN", "BANHANG", "KETOAN");
            mnuPhieuNhap.Visible = FunctionsDTung.CoQuyen("ADMIN", "KHO", "KETOAN");
            mnuBCDoanhThu.Visible = FunctionsDTung.CoQuyen("ADMIN", "KETOAN");
        }

        private void MoForm(Form frm)
        {
            // Nếu mở từ Trang chủ thì để frmTrangChu điều phối chuyển màn hình, tránh mở 2 lần
            if (this.Owner is frmTrangChu)
            {
                frm.Dispose();
                return;
            }

            if (!KiemTraChuaLuu("chuyển màn hình"))
            {
                frm.Dispose();
                return;
            }
            using (frm)
            {
                frm.ShowDialog(this);
            }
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

        private void mnuTrangChu_Click(object sender, EventArgs e) { Close(); }
        private void mnuTaiKhoan_Click(object sender, EventArgs e) { MoForm(new frmQuanLyTaiKhoan()); }
        private void mnuSanPham_Click(object sender, EventArgs e) { MoForm(new frmSanPham()); }
        private void mnuKhachHang_Click(object sender, EventArgs e) { MoForm(new frmKhachHang()); }
        private void mnuNhaCungCap_Click(object sender, EventArgs e) { MoForm(new frmNhaCungCap()); }
        private void mnuBaoGia_Click(object sender, EventArgs e) { MoForm(new frmBaoGia()); }
        private void mnuDonBan_Click(object sender, EventArgs e) { MoForm(new frmDonBan()); }
        private void mnuPhieuNhap_Click(object sender, EventArgs e) { MoForm(new frmPhieuNhap()); }
        private void mnuBCDoanhThu_Click(object sender, EventArgs e) { MoForm(new frmBaoCaoDoanhThu()); }
        private void mnuBCTonKho_Click(object sender, EventArgs e) { MoForm(new frmBaoCaoTonKho()); }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            if (this.Owner is frmTrangChu)
                return;

            if (!KiemTraChuaLuu("thoát phần mềm"))
                return;
            if (MessageBox.Show("Bạn có muốn thoát phần mềm?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                daThayDoi = false;
                Application.Exit();
            }
        }
    }
}
