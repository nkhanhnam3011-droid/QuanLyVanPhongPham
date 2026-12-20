using QuanLyVanPhongPham.Class;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyVanPhongPham.Forms
{
    public partial class frmDonBan : Form
    {
        private const string MaKhachLe = "KHLE";
        private DataTable tblDonBan;
        private DataTable tblChiTiet;
        private string maDonDangChon = "";
        private bool dangLapMoi = false;
        private bool daSuaChiTiet = false;

        public frmDonBan() : this("")
        {
        }

        public frmDonBan(string maDonBan)
        {
            InitializeComponent();
            maDonDangChon = maDonBan ?? "";
        }

        private void frmDonBan_Load(object sender, EventArgs e)
        {
            try
            {
                if (Functions.Conn == null || Functions.Conn.State != ConnectionState.Open)
                    Functions.Connect();

                lblNguoiDung.Text = FunctionsNam.TenDangNhapHienTai;
                lnkDangXuat.Click += lnkDangXuat_Click;

                if (!FunctionsNam.YeuCauQuyen("mở Quản lý Đơn bán", "ADMIN", "BANHANG", "KHO", "KETOAN"))
                {
                    Close();
                    return;
                }

                PhanQuyenMenu();

                // Khóa các ô chỉ đọc
                txtMaCT.ReadOnly = true;
                txtMaBaoGiaGoc.ReadOnly = true;
                txtNguoiLap.ReadOnly = true;
                txtTrangThai.ReadOnly = true;
                txtLyDoHuy.ReadOnly = true;
                txtDonGia.ReadOnly = true;
                txtChietKhau.ReadOnly = true;
                txtTongTien.ReadOnly = true;
                txtTongTien.TextAlign = HorizontalAlignment.Right;
                dtpNgayLap.Enabled = false;

                // Khởi tạo bộ lọc & ComboBox
                dtpLocTuNgay.Value = DateTime.Today.AddDays(-30);
                dtpLocDenNgay.Value = DateTime.Today;

                cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "Nháp", "Đã xác nhận", "Đã hủy" });
                cboLocTrangThai.SelectedIndex = 0;

                cboLocLoaiDon.Items.AddRange(new object[] { "Tất cả", "Bán lẻ", "Bán sỉ" });
                cboLocLoaiDon.SelectedIndex = 0;

                cboLoaiDon.Items.AddRange(new object[] { "Bán lẻ", "Bán sỉ" });
                cboLoaiDon.SelectedIndex = 0;

                DamBaoKhachLe();
                Functions.FillCombo(
                    "SELECT MaKH, TenKH FROM KhachHang WHERE TrangThai = 1 ORDER BY CASE WHEN MaKH = 'KHLE' THEN 0 ELSE 1 END, TenKH",
                    cboKhachHang, "MaKH", "TenKH");
                cboKhachHang.SelectedIndex = -1;

                Functions.FillCombo("SELECT MaHang, TenHang FROM HangHoa WHERE TrangThai = 1 ORDER BY TenHang",
                    cboMatHang, "MaHang", "TenHang");
                cboMatHang.SelectedIndex = -1;

                Load_DataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo form Đơn bán:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 1. Nạp dữ liệu lên ComboBox và DataGridView

        private void DamBaoKhachLe()
        {
            string sql = @"IF NOT EXISTS (SELECT 1 FROM KhachHang WHERE MaKH = @MaKH)
                           INSERT INTO KhachHang (MaKH, TenKH, TrangThai) VALUES (@MaKH, N'Khách lẻ', 1)
                           ELSE
                           UPDATE KhachHang SET TrangThai = 1 WHERE MaKH = @MaKH AND TrangThai = 0";
            Functions.RunSql(sql, new SqlParameter("@MaKH", MaKhachLe));
        }

        private void Load_DataGridView()
        {
            List<SqlParameter> prms = new List<SqlParameter>();
            string sql = @"
                SELECT db.MaDonBan, db.NgayLap, kh.TenKH, db.LoaiDon, db.MaBaoGia,
                       ISNULL(tk.TenDangNhap, CAST(db.NguoiLap AS NVARCHAR(20))) AS NguoiLap,
                       db.TrangThai, ISNULL(SUM(ct.ThanhTien), 0) AS TongTien
                FROM DonBan db
                LEFT JOIN KhachHang kh ON db.MaKH = kh.MaKH
                LEFT JOIN TaiKhoan tk ON db.NguoiLap = tk.MaTaiKhoan
                LEFT JOIN ChiTietBan ct ON db.MaDonBan = ct.MaDonBan
                WHERE db.NgayLap >= @TuNgay AND db.NgayLap < @DenNgay ";

            prms.Add(new SqlParameter("@TuNgay", dtpLocTuNgay.Value.Date));
            prms.Add(new SqlParameter("@DenNgay", dtpLocDenNgay.Value.Date.AddDays(1)));

            if (txtTuKhoa.Text.Trim() != "")
            {
                sql += "AND (db.MaDonBan LIKE @TuKhoa OR ISNULL(db.MaBaoGia, N'') LIKE @TuKhoa OR kh.TenKH LIKE @TuKhoa) ";
                prms.Add(new SqlParameter("@TuKhoa", "%" + txtTuKhoa.Text.Trim() + "%"));
            }
            if (cboLocLoaiDon.SelectedIndex > 0)
            {
                sql += "AND db.LoaiDon = @LoaiDon ";
                prms.Add(new SqlParameter("@LoaiDon", cboLocLoaiDon.Text));
            }
            if (cboLocTrangThai.SelectedIndex > 0)
            {
                sql += "AND db.TrangThai = @TrangThai ";
                prms.Add(new SqlParameter("@TrangThai", cboLocTrangThai.Text));
            }

            sql += @"GROUP BY db.MaDonBan, db.NgayLap, kh.TenKH, db.LoaiDon, db.MaBaoGia, tk.TenDangNhap, db.NguoiLap, db.TrangThai
                     ORDER BY db.MaDonBan DESC";

            tblDonBan = Functions.GetDataToTable(sql, prms.ToArray());
            dgvDonBan.DataSource = tblDonBan;
            dgvDonBan.AllowUserToAddRows = false;
            dgvDonBan.EditMode = DataGridViewEditMode.EditProgrammatically;

            dgvDonBan.Columns["MaDonBan"].HeaderText = "Mã đơn";
            dgvDonBan.Columns["NgayLap"].HeaderText = "Ngày lập";
            dgvDonBan.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvDonBan.Columns["TenKH"].HeaderText = "Khách hàng";
            dgvDonBan.Columns["LoaiDon"].HeaderText = "Loại đơn";
            dgvDonBan.Columns["MaBaoGia"].HeaderText = "Mã báo giá";
            dgvDonBan.Columns["NguoiLap"].HeaderText = "Người lập";
            dgvDonBan.Columns["TrangThai"].HeaderText = "Trạng thái";
            dgvDonBan.Columns["TongTien"].HeaderText = "Tổng tiền";
            dgvDonBan.Columns["TongTien"].DefaultCellStyle.Format = "N0";
            dgvDonBan.Columns["TongTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            if (tblDonBan.Rows.Count == 0)
            {
                if (!string.IsNullOrEmpty(maDonDangChon))
                    HienThiThongTinDonBan(maDonDangChon);
                else
                    ResetValues();
                return;
            }

            int dongChon = 0;
            for (int i = 0; i < tblDonBan.Rows.Count; i++)
            {
                if (Convert.ToString(tblDonBan.Rows[i]["MaDonBan"]) == maDonDangChon)
                {
                    dongChon = i;
                    break;
                }
            }

            dgvDonBan.ClearSelection();
            dgvDonBan.Rows[dongChon].Selected = true;
            dgvDonBan.CurrentCell = dgvDonBan.Rows[dongChon].Cells[0];
            HienThiThongTinDonBan(Convert.ToString(tblDonBan.Rows[dongChon]["MaDonBan"]));
        }

        private void Load_ChiTiet(string maDB)
        {
            string sql = @"
                SELECT ct.MaHang, hh.TenHang, ct.SoLuong, ct.DonGiaBan, ct.TyLeChietKhau, ct.ThanhTien
                FROM ChiTietBan ct
                INNER JOIN HangHoa hh ON ct.MaHang = hh.MaHang
                WHERE ct.MaDonBan = @MaDonBan";

            tblChiTiet = Functions.GetDataToTable(sql, new SqlParameter("@MaDonBan", maDB ?? ""));
            dgvChiTietDonBan.DataSource = tblChiTiet;
            dgvChiTietDonBan.AllowUserToAddRows = false;
            dgvChiTietDonBan.EditMode = DataGridViewEditMode.EditProgrammatically;

            dgvChiTietDonBan.Columns["MaHang"].HeaderText = "Mã hàng";
            dgvChiTietDonBan.Columns["TenHang"].HeaderText = "Tên mặt hàng";
            dgvChiTietDonBan.Columns["SoLuong"].HeaderText = "Số lượng";
            dgvChiTietDonBan.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvChiTietDonBan.Columns["DonGiaBan"].HeaderText = "Đơn giá bán";
            dgvChiTietDonBan.Columns["DonGiaBan"].DefaultCellStyle.Format = "N0";
            dgvChiTietDonBan.Columns["DonGiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvChiTietDonBan.Columns["TyLeChietKhau"].HeaderText = "Chiết khấu (%)";
            dgvChiTietDonBan.Columns["TyLeChietKhau"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvChiTietDonBan.Columns["ThanhTien"].HeaderText = "Thành tiền";
            dgvChiTietDonBan.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            dgvChiTietDonBan.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            CapNhatTongTien();
        }

        private void HienThiThongTinDonBan(string maDB)
        {
            string sql = @"
                SELECT db.MaDonBan, db.NgayLap, db.MaKH, db.LoaiDon, db.MaBaoGia,
                       ISNULL(tk.TenDangNhap, CAST(db.NguoiLap AS NVARCHAR(20))) AS NguoiLap,
                       db.TrangThai, db.LyDoHuy
                FROM DonBan db
                LEFT JOIN TaiKhoan tk ON db.NguoiLap = tk.MaTaiKhoan
                WHERE db.MaDonBan = @MaDonBan";

            DataTable dt = Functions.GetDataToTable(sql, new SqlParameter("@MaDonBan", maDB));
            if (dt.Rows.Count == 0)
            {
                ResetValues();
                return;
            }

            DataRow r = dt.Rows[0];
            maDonDangChon = Convert.ToString(r["MaDonBan"]);
            dangLapMoi = false;
            daSuaChiTiet = false;

            txtMaCT.Text = maDonDangChon;
            dtpNgayLap.Value = Convert.ToDateTime(r["NgayLap"]);
            txtMaBaoGiaGoc.Text = Convert.ToString(r["MaBaoGia"]);
            txtNguoiLap.Text = Convert.ToString(r["NguoiLap"]);
            txtTrangThai.Text = Convert.ToString(r["TrangThai"]);
            txtLyDoHuy.Text = Convert.ToString(r["LyDoHuy"]);

            string maKH = Convert.ToString(r["MaKH"]);
            cboKhachHang.SelectedValue = string.IsNullOrEmpty(maKH) ? (object)DBNull.Value : maKH;
            if (string.IsNullOrEmpty(maKH)) cboKhachHang.SelectedIndex = -1;

            cboLoaiDon.SelectedItem = (Convert.ToString(r["LoaiDon"]) == "Bán sỉ") ? "Bán sỉ" : "Bán lẻ";

            ResetValuesHang();
            Load_ChiTiet(maDB);
            CapNhatNut();
        }

        // 2. Hàm phụ trợ trạng thái, tính tiền & làm sạch ô nhập

        private bool DuocSuaDon()
        {
            return FunctionsNam.CoQuyen("ADMIN", "BANHANG")
                && (dangLapMoi || txtTrangThai.Text == "Nháp")
                && txtMaCT.Text.Trim() != "";
        }

        private void CapNhatNut()
        {
            bool coQuyenSua = FunctionsNam.CoQuyen("ADMIN", "BANHANG");
            bool duocSua = DuocSuaDon();
            bool coDong = tblChiTiet != null && tblChiTiet.Rows.Count > 0;
            bool duocChot = coQuyenSua && !dangLapMoi && txtTrangThai.Text == "Nháp" && maDonDangChon != "";

            cboKhachHang.Enabled = duocSua;
            cboLoaiDon.Enabled = duocSua;
            cboMatHang.Enabled = duocSua;
            txtSoLuong.Enabled = duocSua;
            btnThemDong.Enabled = duocSua;
            btnXoaDong.Enabled = duocSua && coDong;
            btnLuu.Enabled = duocSua;
            btnBoQua.Enabled = duocSua;

            btnLapMoi.Enabled = coQuyenSua && !dangLapMoi;
            btnXacNhanXuatKho.Enabled = duocChot && coDong;
            btnHuy.Enabled = duocChot;
        }

        private void CapNhatTongTien()
        {
            decimal tong = 0;
            if (tblChiTiet != null)
            {
                foreach (DataRow r in tblChiTiet.Rows)
                    tong += Convert.ToDecimal(r["ThanhTien"]);
            }
            txtTongTien.Text = $"{tong:N0} đ";
        }

        private void ResetValues()
        {
            maDonDangChon = "";
            dangLapMoi = false;
            daSuaChiTiet = false;
            txtMaCT.Text = "";
            dtpNgayLap.Value = DateTime.Today;
            cboKhachHang.SelectedIndex = -1;
            if (cboLoaiDon.Items.Count > 0) cboLoaiDon.SelectedIndex = 0;
            txtMaBaoGiaGoc.Text = "";
            txtNguoiLap.Text = "";
            txtTrangThai.Text = "";
            txtLyDoHuy.Text = "";

            ResetValuesHang();
            Load_ChiTiet("");
            CapNhatNut();
        }

        private void ResetValuesHang()
        {
            cboMatHang.SelectedIndex = -1;
            txtSoLuong.Text = "";
            txtDonGia.Text = "0";
            txtChietKhau.Text = "0";
            lblTonHienTai.Text = "Số lượng tồn hiện tại: 0";
        }

        // 3. Tìm kiếm, lọc và chọn dòng trên lưới

        private void btnLoc_Click(object sender, EventArgs e)
        {
            if (dtpLocTuNgay.Value.Date > dtpLocDenNgay.Value.Date)
            {
                MessageBox.Show("Từ ngày không được lớn hơn Đến ngày!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Load_DataGridView();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTuKhoa.Text = "";
            cboLocLoaiDon.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;
            dtpLocTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpLocDenNgay.Value = DateTime.Today;
            Load_DataGridView();
        }

        private void dgvDonBan_Click(object sender, EventArgs e)
        {
            if (dangLapMoi)
            {
                MessageBox.Show("Đang ở chế độ lập mới! Hãy bấm Lưu hoặc Bỏ qua.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (tblDonBan == null || tblDonBan.Rows.Count == 0 || dgvDonBan.CurrentRow == null)
                return;

            string maDB = Convert.ToString(dgvDonBan.CurrentRow.Cells["MaDonBan"].Value);
            HienThiThongTinDonBan(maDB);
        }

        // 4. Chọn mặt hàng & Thêm/Xóa dòng chi tiết

        private void cboMatHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMatHang.SelectedIndex == -1 || cboMatHang.SelectedValue == null || cboMatHang.SelectedValue is DataRowView)
            {
                txtDonGia.Text = "0";
                txtChietKhau.Text = "0";
                lblTonHienTai.Text = "Số lượng tồn hiện tại: 0";
                return;
            }

            DataTable dt = Functions.GetDataToTable("SELECT GiaBan, SoLuongTon FROM HangHoa WHERE MaHang = @MaHang",
                new SqlParameter("@MaHang", cboMatHang.SelectedValue.ToString()));

            if (dt.Rows.Count > 0)
            {
                txtDonGia.Text = Convert.ToString(dt.Rows[0]["GiaBan"]);
                lblTonHienTai.Text = "Số lượng tồn hiện tại: " + Convert.ToString(dt.Rows[0]["SoLuongTon"]);
            }
            CapNhatChietKhauXemTruoc();
        }

        private void txtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);
        }

        private void txtSoLuong_TextChanged(object sender, EventArgs e)
        {
            CapNhatChietKhauXemTruoc();
        }

        private void CapNhatChietKhauXemTruoc()
        {
            txtChietKhau.Text = (int.TryParse(txtSoLuong.Text.Trim(), out int sl) && sl > 0)
                ? FunctionsNam.TinhChietKhau(sl).ToString()
                : "0";
        }

        private void btnThemDong_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.YeuCauQuyen("thêm mặt hàng vào đơn bán", "ADMIN", "BANHANG")) return;
            if (!DuocSuaDon())
            {
                MessageBox.Show("Chỉ được thêm dòng khi đơn bán ở trạng thái 'Nháp'!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboMatHang.SelectedIndex == -1 || cboMatHang.SelectedValue == null)
            {
                MessageBox.Show("Bạn phải chọn mặt hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMatHang.Focus();
                return;
            }
            if (!int.TryParse(txtSoLuong.Text.Trim(), out int slThem) || slThem <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên lớn hơn 0!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return;
            }

            string maHang = cboMatHang.SelectedValue.ToString();
            string tenHang = cboMatHang.Text;
            decimal donGia = Convert.ToDecimal(txtDonGia.Text);

            DataRow dongTrung = null;
            foreach (DataRow r in tblChiTiet.Rows)
            {
                if (r["MaHang"].ToString() == maHang) { dongTrung = r; break; }
            }

            if (dongTrung != null)
            {
                int tongSL = Convert.ToInt32(dongTrung["SoLuong"]) + slThem;
                int ck = FunctionsNam.TinhChietKhau(tongSL);
                dongTrung["SoLuong"] = tongSL;
                dongTrung["DonGiaBan"] = donGia;
                dongTrung["TyLeChietKhau"] = ck;
                dongTrung["ThanhTien"] = Math.Round(tongSL * donGia * (100 - ck) / 100m, 0);
            }
            else
            {
                int ck = FunctionsNam.TinhChietKhau(slThem);
                tblChiTiet.Rows.Add(maHang, tenHang, slThem, donGia, ck, Math.Round(slThem * donGia * (100 - ck) / 100m, 0));
            }

            daSuaChiTiet = true;
            CapNhatTongTien();
            ResetValuesHang();
            CapNhatNut();
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.YeuCauQuyen("xóa dòng chi tiết đơn bán", "ADMIN", "BANHANG") || !DuocSuaDon()) return;

            if (dgvChiTietDonBan.CurrentRow == null || dgvChiTietDonBan.CurrentRow.Index < 0)
            {
                MessageBox.Show("Bạn chưa chọn dòng nào để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Xóa dòng mặt hàng này khỏi đơn bán?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                tblChiTiet.Rows.RemoveAt(dgvChiTietDonBan.CurrentRow.Index);
                daSuaChiTiet = true;
                CapNhatTongTien();
                CapNhatNut();
            }
        }

        private void dgvChiTietDonBan_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && DuocSuaDon())
                btnXoaDong_Click(sender, e);
        }

        // 5. Các nút nghiệp vụ (Lập mới, Lưu, Bỏ qua, Xác nhận xuất kho, Hủy) & Menu

        private void btnLapMoi_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.YeuCauQuyen("lập mới đơn bán", "ADMIN", "BANHANG")) return;

            ResetValues();
            dangLapMoi = true;
            maDonDangChon = FunctionsNam.TaoMaTuDong("DB", "DonBan", "MaDonBan");

            txtMaCT.Text = maDonDangChon;
            dtpNgayLap.Value = DateTime.Today;
            cboLoaiDon.SelectedIndex = 0;
            cboKhachHang.SelectedValue = MaKhachLe;
            txtNguoiLap.Text = FunctionsNam.TenDangNhapHienTai;
            txtTrangThai.Text = "Nháp";

            CapNhatNut();
            cboMatHang.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.YeuCauQuyen("lưu đơn bán", "ADMIN", "BANHANG")) return;
            if (!DuocSuaDon())
            {
                MessageBox.Show("Chỉ được lưu đơn bán ở trạng thái 'Nháp'!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboLoaiDon.Text == "Bán lẻ" && (cboKhachHang.SelectedIndex == -1 || cboKhachHang.SelectedValue == null))
            {
                cboKhachHang.SelectedValue = MaKhachLe;
            }
            if (cboKhachHang.SelectedIndex == -1 || cboKhachHang.SelectedValue == null)
            {
                MessageBox.Show("Bạn phải chọn khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKhachHang.Focus();
                return;
            }
            if (tblChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Đơn bán phải có ít nhất một mặt hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMatHang.Focus();
                return;
            }

            string maDB = txtMaCT.Text.Trim();
            if (dangLapMoi && Functions.CheckKey("SELECT MaDonBan FROM DonBan WHERE MaDonBan = N'" + maDB + "'"))
                maDB = FunctionsNam.TaoMaTuDong("DB", "DonBan", "MaDonBan");

            int nguoiLapId = FunctionsNam.LayMaNguoiLap();
            string maKH = cboKhachHang.SelectedValue.ToString();
            string loaiDon = cboLoaiDon.Text;
            decimal tongTien = 0;
            foreach (DataRow r in tblChiTiet.Rows)
                tongTien += Convert.ToDecimal(r["ThanhTien"]);

            SqlTransaction tran = Functions.Conn.BeginTransaction();
            try
            {
                if (dangLapMoi)
                {
                    string sqlIns = @"INSERT INTO DonBan(MaDonBan, NgayLap, MaKH, LoaiDon, MaBaoGia, NguoiLap, TrangThai, TongTien)
                                      VALUES(@MaDonBan, @NgayLap, @MaKH, @LoaiDon, NULL, @NguoiLap, N'Nháp', @TongTien)";
                    using (SqlCommand cmd = new SqlCommand(sqlIns, Functions.Conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@MaDonBan", maDB);
                        cmd.Parameters.AddWithValue("@NgayLap", dtpNgayLap.Value.Date);
                        cmd.Parameters.AddWithValue("@MaKH", maKH);
                        cmd.Parameters.AddWithValue("@LoaiDon", loaiDon);
                        cmd.Parameters.AddWithValue("@NguoiLap", nguoiLapId);
                        cmd.Parameters.AddWithValue("@TongTien", tongTien);
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    string sqlUpd = "UPDATE DonBan SET MaKH = @MaKH, LoaiDon = @LoaiDon, TongTien = @TongTien WHERE MaDonBan = @MaDonBan AND TrangThai = N'Nháp'";
                    using (SqlCommand cmd = new SqlCommand(sqlUpd, Functions.Conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@MaKH", maKH);
                        cmd.Parameters.AddWithValue("@LoaiDon", loaiDon);
                        cmd.Parameters.AddWithValue("@TongTien", tongTien);
                        cmd.Parameters.AddWithValue("@MaDonBan", maDB);
                        if (cmd.ExecuteNonQuery() == 0)
                            throw new Exception("Đơn bán không còn ở trạng thái 'Nháp'.");
                    }

                    using (SqlCommand cmdDel = new SqlCommand("DELETE FROM ChiTietBan WHERE MaDonBan = @MaDonBan", Functions.Conn, tran))
                    {
                        cmdDel.Parameters.AddWithValue("@MaDonBan", maDB);
                        cmdDel.ExecuteNonQuery();
                    }
                }

                string sqlCT = @"INSERT INTO ChiTietBan(MaDonBan, MaHang, SoLuong, DonGiaBan, TyLeChietKhau, ThanhTien)
                                 VALUES(@MaDonBan, @MaHang, @SoLuong, @DonGiaBan, @ChietKhau, @ThanhTien)";
                foreach (DataRow r in tblChiTiet.Rows)
                {
                    int sl = Convert.ToInt32(r["SoLuong"]);
                    decimal donGia = Convert.ToDecimal(r["DonGiaBan"]);
                    int ck = FunctionsNam.TinhChietKhau(sl);
                    decimal thanhTien = Math.Round(sl * donGia * (100 - ck) / 100m, 0);

                    using (SqlCommand cmdCT = new SqlCommand(sqlCT, Functions.Conn, tran))
                    {
                        cmdCT.Parameters.AddWithValue("@MaDonBan", maDB);
                        cmdCT.Parameters.AddWithValue("@MaHang", r["MaHang"].ToString());
                        cmdCT.Parameters.AddWithValue("@SoLuong", sl);
                        cmdCT.Parameters.AddWithValue("@DonGiaBan", donGia);
                        cmdCT.Parameters.AddWithValue("@ChietKhau", ck);
                        cmdCT.Parameters.AddWithValue("@ThanhTien", thanhTien);
                        cmdCT.ExecuteNonQuery();
                    }
                }

                tran.Commit();
                maDonDangChon = maDB;
                dangLapMoi = false;
                daSuaChiTiet = false;
                Load_DataGridView();
                MessageBox.Show("Lưu đơn bán ở trạng thái Nháp thành công! (Chưa trừ tồn kho)", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                try { tran.Rollback(); } catch { }
                MessageBox.Show("Lỗi lưu đơn bán:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.YeuCauQuyen("bỏ qua thay đổi đơn bán", "ADMIN", "BANHANG")) return;

            daSuaChiTiet = false;
            maDonDangChon = "";
            Load_DataGridView();
        }

        private void btnXacNhanXuatKho_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.YeuCauQuyen("xác nhận xuất kho đơn bán", "ADMIN", "BANHANG")) return;

            if (daSuaChiTiet)
            {
                MessageBox.Show("Đơn bán đang có thay đổi chưa lưu! Vui lòng bấm Lưu trước khi xác nhận xuất kho.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dangLapMoi || maDonDangChon == "" || txtTrangThai.Text != "Nháp" || tblChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Chỉ đơn bán Nháp đã lưu và có mặt hàng mới được xác nhận xuất kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Xác nhận xuất kho đơn bán [{maDonDangChon}]?\nHệ thống sẽ trừ tồn kho ngay lập tức.",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            SqlTransaction tran = Functions.Conn.BeginTransaction();
            try
            {
                foreach (DataRow r in tblChiTiet.Rows)
                {
                    string maHang = r["MaHang"].ToString();
                    int sl = Convert.ToInt32(r["SoLuong"]);

                    string sqlTon = "UPDATE HangHoa SET SoLuongTon = SoLuongTon - @SoLuong WHERE MaHang = @MaHang AND SoLuongTon >= @SoLuong";
                    using (SqlCommand cmd = new SqlCommand(sqlTon, Functions.Conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@SoLuong", sl);
                        cmd.Parameters.AddWithValue("@MaHang", maHang);
                        if (cmd.ExecuteNonQuery() == 0)
                            throw new Exception($"Mặt hàng [{maHang} - {r["TenHang"]}] không đủ tồn kho để xuất ({sl}).");
                    }
                }

                string sqlDB = @"UPDATE DonBan SET TrangThai = N'Đã xác nhận', NgayXacNhan = GETDATE(), NguoiXacNhan = @NguoiXacNhan WHERE MaDonBan = @MaDonBan AND TrangThai = N'Nháp'";
                using (SqlCommand cmdDB = new SqlCommand(sqlDB, Functions.Conn, tran))
                {
                    cmdDB.Parameters.AddWithValue("@NguoiXacNhan", FunctionsNam.LayMaNguoiLap());
                    cmdDB.Parameters.AddWithValue("@MaDonBan", maDonDangChon);
                    if (cmdDB.ExecuteNonQuery() == 0)
                        throw new Exception("Đơn bán không còn ở trạng thái 'Nháp'.");
                }

                tran.Commit();
                Load_DataGridView();
                MessageBox.Show($"Đã xác nhận xuất kho đơn bán [{maDonDangChon}] thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                try { tran.Rollback(); } catch { }
                MessageBox.Show("Không thể xác nhận xuất kho:\n" + ex.Message + "\n(Đơn vẫn giữ ở trạng thái Nháp, tồn kho không đổi)",
                    "Thiếu tồn / Lỗi nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.YeuCauQuyen("hủy đơn bán", "ADMIN", "BANHANG")) return;

            if (dangLapMoi || maDonDangChon == "" || txtTrangThai.Text != "Nháp")
            {
                MessageBox.Show("Chỉ được hủy đơn bán đang ở trạng thái 'Nháp'!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string lyDo = FunctionsNam.NhapLyDoHuy("Nhập lý do hủy đơn bán");
            if (lyDo == null) return;
            if (string.IsNullOrWhiteSpace(lyDo))
            {
                MessageBox.Show("Bắt buộc phải nhập lý do hủy đơn!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Xác nhận hủy đơn nháp [{maDonDangChon}]? (Tồn kho không thay đổi)",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                string sql = "UPDATE DonBan SET TrangThai = N'Đã hủy', LyDoHuy = @LyDoHuy WHERE MaDonBan = @MaDonBan AND TrangThai = N'Nháp'";
                using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn))
                {
                    cmd.Parameters.AddWithValue("@LyDoHuy", lyDo.Trim());
                    cmd.Parameters.AddWithValue("@MaDonBan", maDonDangChon);
                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show("Đơn bán không còn ở trạng thái 'Nháp'.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                Load_DataGridView();
                MessageBox.Show("Đã hủy đơn bán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hủy đơn bán:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuBaoGia_Click(object sender, EventArgs e)
        {
            if (this.Owner is frmTrangChu)
                return;

            new frmBaoGia().Show();
            Close();
        }

        private void mnuTrangChu_Click(object sender, EventArgs e) => Close();

        private void frmDonBan_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // 6. Phân quyền thanh menu và đăng xuất (giống Đ Tùng)

        private void PhanQuyenMenu()
        {
            mnuTaiKhoan.Visible = FunctionsNam.CoQuyen("ADMIN");
            mnuKhachHang.Visible = FunctionsNam.CoQuyen("ADMIN", "BANHANG", "KETOAN");
            mnuNhaCungCap.Visible = FunctionsNam.CoQuyen("ADMIN", "KHO", "KETOAN");
            mnuBaoGia.Visible = FunctionsNam.CoQuyen("ADMIN", "BANHANG", "KETOAN");
            mnuPhieuNhap.Visible = FunctionsNam.CoQuyen("ADMIN", "KHO", "KETOAN");
            mnuBCDoanhThu.Visible = FunctionsNam.CoQuyen("ADMIN", "KETOAN");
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
    }
}
