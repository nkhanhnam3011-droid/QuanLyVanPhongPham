using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyVanPhongPham.Class;

namespace QuanLyVanPhongPham.Forms
{
    public partial class frmBaoGia : Form
    {
        private DataTable tblBG;
        private DataTable tblChiTiet;
        private string maBaoGiaDangChon = "";
        private bool dangLapMoi = false;

        public frmBaoGia()
        {
            InitializeComponent();
        }

        private void frmBaoGia_Load(object sender, EventArgs e)
        {
            try
            {
                if (Functions.Conn == null || Functions.Conn.State != ConnectionState.Open)
                    Functions.Connect();

                lblNguoiDung.Text = FunctionsNam.TenDangNhapHienTai;
                lnkDangXuat.Click += lnkDangXuat_Click;

                if (!FunctionsNam.YeuCauQuyen("mở Quản lý Báo giá", "ADMIN", "BANHANG", "KETOAN"))
                {
                    Close();
                    return;
                }

                PhanQuyenMenu();

                // Khóa các ô chỉ đọc & căn phải ô tổng tiền giống frmDonBan
                txtMaCT.ReadOnly = true;
                txtNguoiLap.ReadOnly = true;
                txtTrangThai.ReadOnly = true;
                txtLyDoHuy.ReadOnly = true;
                txtDonGia.ReadOnly = true;
                txtChietKhau.ReadOnly = true;
                txtTongTien.ReadOnly = true;
                txtTongTien.TextAlign = HorizontalAlignment.Right;
                dtpNgayLap.Enabled = false;

                // Khởi tạo bộ lọc
                dtpLocTuNgay.Value = DateTime.Today.AddDays(-30);
                dtpLocDenNgay.Value = DateTime.Today;

                cboLocTrangThai.Items.Clear();
                cboLocTrangThai.Items.AddRange(new object[]
                {
                    "Tất cả", "Mới lập", "Khách đặt hàng", "Đã chuyển đơn bán", "Đã hủy"
                });
                cboLocTrangThai.SelectedIndex = 0;

                // Nạp danh mục đang hoạt động
                Functions.FillCombo("SELECT MaKH, TenKH FROM KhachHang WHERE TrangThai = 1 ORDER BY TenKH",
                    cboKhachHang, "MaKH", "TenKH");
                cboKhachHang.SelectedIndex = -1;

                Functions.FillCombo("SELECT MaHang, TenHang FROM HangHoa WHERE TrangThai = 1 ORDER BY TenHang",
                    cboMatHang, "MaHang", "TenHang");
                cboMatHang.SelectedIndex = -1;

                Load_DataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo form Báo giá:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 1. Nạp dữ liệu lên DataGridView và hiển thị thông tin báo giá

        private void Load_DataGridView()
        {
            List<SqlParameter> prms = new List<SqlParameter>();
            string sql = @"
                SELECT bg.MaBaoGia, bg.NgayLap, kh.TenKH,
                       ISNULL(tk.TenDangNhap, CAST(bg.NguoiLap AS NVARCHAR(50))) AS NguoiLap,
                       bg.TrangThai,
                       ISNULL(SUM(ct.ThanhTien), 0) AS TongTien
                FROM BaoGia bg
                LEFT JOIN KhachHang kh ON bg.MaKH = kh.MaKH
                LEFT JOIN TaiKhoan tk ON bg.NguoiLap = tk.MaTaiKhoan
                LEFT JOIN ChiTietBaoGia ct ON bg.MaBaoGia = ct.MaBaoGia
                WHERE bg.NgayLap >= @TuNgay AND bg.NgayLap < @DenNgay ";

            prms.Add(new SqlParameter("@TuNgay", dtpLocTuNgay.Value.Date));
            prms.Add(new SqlParameter("@DenNgay", dtpLocDenNgay.Value.Date.AddDays(1)));

            if (txtTuKhoa.Text.Trim().Length > 0)
            {
                sql += "AND (bg.MaBaoGia LIKE @TuKhoa OR kh.TenKH LIKE @TuKhoa) ";
                prms.Add(new SqlParameter("@TuKhoa", "%" + txtTuKhoa.Text.Trim() + "%"));
            }

            if (cboLocTrangThai.SelectedIndex > 0)
            {
                sql += "AND bg.TrangThai = @TrangThai ";
                prms.Add(new SqlParameter("@TrangThai", cboLocTrangThai.Text));
            }

            sql += @"GROUP BY bg.MaBaoGia, bg.NgayLap, kh.TenKH, tk.TenDangNhap, bg.NguoiLap, bg.TrangThai
                     ORDER BY bg.MaBaoGia DESC";

            tblBG = Functions.GetDataToTable(sql, prms.ToArray());
            dgvBaoGia.DataSource = tblBG;
            dgvBaoGia.AllowUserToAddRows = false;
            dgvBaoGia.EditMode = DataGridViewEditMode.EditProgrammatically;

            dgvBaoGia.Columns["MaBaoGia"].HeaderText = "Mã báo giá";
            dgvBaoGia.Columns["NgayLap"].HeaderText = "Ngày lập";
            dgvBaoGia.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvBaoGia.Columns["TenKH"].HeaderText = "Khách hàng";
            dgvBaoGia.Columns["NguoiLap"].HeaderText = "Người lập";
            dgvBaoGia.Columns["TrangThai"].HeaderText = "Trạng thái";
            dgvBaoGia.Columns["TongTien"].HeaderText = "Tổng tiền";
            dgvBaoGia.Columns["TongTien"].DefaultCellStyle.Format = "N0";
            dgvBaoGia.Columns["TongTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            if (tblBG.Rows.Count == 0)
            {
                if (!string.IsNullOrEmpty(maBaoGiaDangChon))
                    HienThiThongTinBaoGia(maBaoGiaDangChon);
                else
                    ResetValues();
                return;
            }

            int dongChon = 0;
            for (int i = 0; i < tblBG.Rows.Count; i++)
            {
                if (Convert.ToString(tblBG.Rows[i]["MaBaoGia"]) == maBaoGiaDangChon)
                {
                    dongChon = i;
                    break;
                }
            }

            dgvBaoGia.ClearSelection();
            dgvBaoGia.Rows[dongChon].Selected = true;
            dgvBaoGia.CurrentCell = dgvBaoGia.Rows[dongChon].Cells[0];
            HienThiThongTinBaoGia(Convert.ToString(tblBG.Rows[dongChon]["MaBaoGia"]));
        }

        private void Load_ChiTiet(string maBaoGia)
        {
            string sql = @"
                SELECT ct.MaHang, hh.TenHang, ct.SoLuong, ct.DonGia, ct.TyLeChietKhau, ct.ThanhTien
                FROM ChiTietBaoGia ct
                INNER JOIN HangHoa hh ON ct.MaHang = hh.MaHang
                WHERE ct.MaBaoGia = @MaBaoGia";

            tblChiTiet = Functions.GetDataToTable(sql, new SqlParameter("@MaBaoGia", maBaoGia ?? ""));
            dgvChiTietBaoGia.DataSource = tblChiTiet;
            dgvChiTietBaoGia.AllowUserToAddRows = false;
            dgvChiTietBaoGia.EditMode = DataGridViewEditMode.EditProgrammatically;

            dgvChiTietBaoGia.Columns["MaHang"].HeaderText = "Mã hàng";
            dgvChiTietBaoGia.Columns["TenHang"].HeaderText = "Tên mặt hàng";
            dgvChiTietBaoGia.Columns["SoLuong"].HeaderText = "Số lượng";
            dgvChiTietBaoGia.Columns["SoLuong"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvChiTietBaoGia.Columns["DonGia"].HeaderText = "Đơn giá";
            dgvChiTietBaoGia.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dgvChiTietBaoGia.Columns["DonGia"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvChiTietBaoGia.Columns["TyLeChietKhau"].HeaderText = "Chiết khấu (%)";
            dgvChiTietBaoGia.Columns["TyLeChietKhau"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvChiTietBaoGia.Columns["ThanhTien"].HeaderText = "Thành tiền";
            dgvChiTietBaoGia.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            dgvChiTietBaoGia.Columns["ThanhTien"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            CapNhatTongTien();
        }

        private void HienThiThongTinBaoGia(string maBaoGia)
        {
            string sql = @"
                SELECT bg.MaBaoGia, bg.NgayLap, bg.MaKH,
                       ISNULL(tk.TenDangNhap, CAST(bg.NguoiLap AS NVARCHAR(50))) AS NguoiLap,
                       bg.TrangThai, bg.LyDoHuy
                FROM BaoGia bg
                LEFT JOIN TaiKhoan tk ON bg.NguoiLap = tk.MaTaiKhoan
                WHERE bg.MaBaoGia = @MaBaoGia";

            DataTable dt = Functions.GetDataToTable(sql, new SqlParameter("@MaBaoGia", maBaoGia));
            if (dt.Rows.Count == 0)
            {
                ResetValues();
                return;
            }

            DataRow r = dt.Rows[0];
            maBaoGiaDangChon = Convert.ToString(r["MaBaoGia"]);
            dangLapMoi = false;

            txtMaCT.Text = maBaoGiaDangChon;
            if (r["NgayLap"] != DBNull.Value)
                dtpNgayLap.Value = Convert.ToDateTime(r["NgayLap"]);
            txtNguoiLap.Text = Convert.ToString(r["NguoiLap"]);
            txtTrangThai.Text = Convert.ToString(r["TrangThai"]);
            txtLyDoHuy.Text = Convert.ToString(r["LyDoHuy"]);

            string maKH = Convert.ToString(r["MaKH"]);
            if (!string.IsNullOrEmpty(maKH))
                cboKhachHang.SelectedValue = maKH;
            else
                cboKhachHang.SelectedIndex = -1;

            ResetValuesHang();
            Load_ChiTiet(maBaoGia);
            CapNhatNut();
        }

        // 2. Hàm phụ trợ phân quyền, trạng thái nút, tổng tiền & làm sạch ô nhập

        private bool DuocSuaBaoGia()
        {
            return FunctionsNam.CoQuyen("ADMIN", "BANHANG")
                && (dangLapMoi || txtTrangThai.Text == "Mới lập")
                && txtMaCT.Text.Trim() != "";
        }

        private void CapNhatNut()
        {
            bool coQuyenSua = FunctionsNam.CoQuyen("ADMIN", "BANHANG");
            bool duocSua = DuocSuaBaoGia();
            bool coDong = tblChiTiet != null && tblChiTiet.Rows.Count > 0;
            bool daLuuMoiLap = coQuyenSua && !dangLapMoi && maBaoGiaDangChon != "" && txtTrangThai.Text == "Mới lập";
            bool daKhachDat = coQuyenSua && !dangLapMoi && maBaoGiaDangChon != "" && txtTrangThai.Text == "Khách đặt hàng";

            cboKhachHang.Enabled = duocSua;
            cboMatHang.Enabled = duocSua;
            txtSoLuong.Enabled = duocSua;
            btnThemDong.Enabled = duocSua;
            btnXoaDong.Enabled = duocSua && coDong;
            btnLuu.Enabled = duocSua;
            btnBoQua.Enabled = duocSua;

            btnLapMoi.Enabled = coQuyenSua && !dangLapMoi;
            btnKhachDatHang.Enabled = daLuuMoiLap && coDong;
            btnChuyenDonBan.Enabled = daKhachDat && coDong;
            btnHuy.Enabled = daLuuMoiLap || daKhachDat;

            if (btnDong != null)
                btnDong.Enabled = true;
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
            maBaoGiaDangChon = "";
            dangLapMoi = false;
            txtMaCT.Text = "";
            dtpNgayLap.Value = DateTime.Today;
            cboKhachHang.SelectedIndex = -1;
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
        }

        // 3. Tìm kiếm, lọc và chọn dòng trên lưới

        private void btnLoc_Click(object sender, EventArgs e)
        {
            if (dtpLocTuNgay.Value.Date > dtpLocDenNgay.Value.Date)
            {
                MessageBox.Show("Từ ngày không được lớn hơn Đến ngày!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Load_DataGridView();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTuKhoa.Text = "";
            cboLocTrangThai.SelectedIndex = 0;
            dtpLocTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpLocDenNgay.Value = DateTime.Today;
            Load_DataGridView();
        }

        private void dgvBaoGia_Click(object sender, EventArgs e)
        {
            if (dangLapMoi)
            {
                MessageBox.Show("Đang ở chế độ lập mới! Hãy bấm Lưu hoặc Bỏ qua.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (tblBG == null || tblBG.Rows.Count == 0 || dgvBaoGia.CurrentRow == null)
                return;

            string maBG = Convert.ToString(dgvBaoGia.CurrentRow.Cells["MaBaoGia"].Value);
            HienThiThongTinBaoGia(maBG);
        }

        // 4. Chọn mặt hàng & Thêm/Xóa dòng chi tiết

        private void cboMatHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMatHang.SelectedIndex == -1 || cboMatHang.SelectedValue == null || cboMatHang.SelectedValue is DataRowView)
            {
                txtDonGia.Text = "0";
                txtChietKhau.Text = "0";
                return;
            }

            string giaBan = Functions.GetFieldValues(
                "SELECT GiaBan FROM HangHoa WHERE MaHang = @MaHang",
                new SqlParameter("@MaHang", cboMatHang.SelectedValue.ToString()));

            txtDonGia.Text = string.IsNullOrEmpty(giaBan) ? "0" : giaBan;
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
            if (int.TryParse(txtSoLuong.Text.Trim(), out int sl) && sl > 0)
                txtChietKhau.Text = FunctionsNam.TinhChietKhau(sl).ToString();
            else
                txtChietKhau.Text = "0";
        }

        private void btnThemDong_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.YeuCauQuyen("thêm mặt hàng vào báo giá", "ADMIN", "BANHANG"))
                return;

            if (!DuocSuaBaoGia())
            {
                MessageBox.Show("Chỉ được thêm dòng khi báo giá ở trạng thái 'Mới lập'!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            decimal.TryParse(txtDonGia.Text, out decimal donGia);

            DataRow dongTrung = null;
            foreach (DataRow r in tblChiTiet.Rows)
            {
                if (Convert.ToString(r["MaHang"]) == maHang)
                {
                    dongTrung = r;
                    break;
                }
            }

            if (dongTrung != null)
            {
                int tongSL = Convert.ToInt32(dongTrung["SoLuong"]) + slThem;
                int ck = FunctionsNam.TinhChietKhau(tongSL);
                dongTrung["SoLuong"] = tongSL;
                dongTrung["DonGia"] = donGia;
                dongTrung["TyLeChietKhau"] = ck;
                dongTrung["ThanhTien"] = Math.Round(tongSL * donGia * (100 - ck) / 100m, 0);
            }
            else
            {
                int ck = FunctionsNam.TinhChietKhau(slThem);
                decimal thanhTien = Math.Round(slThem * donGia * (100 - ck) / 100m, 0);
                tblChiTiet.Rows.Add(maHang, tenHang, slThem, donGia, ck, thanhTien);
            }

            CapNhatTongTien();
            ResetValuesHang();
            CapNhatNut();
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.YeuCauQuyen("xóa mặt hàng khỏi báo giá", "ADMIN", "BANHANG"))
                return;

            if (!DuocSuaBaoGia())
            {
                MessageBox.Show("Chỉ được xóa dòng khi báo giá ở trạng thái 'Mới lập'!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvChiTietBaoGia.CurrentRow == null || dgvChiTietBaoGia.CurrentRow.Index < 0)
            {
                MessageBox.Show("Bạn chưa chọn dòng nào để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Bạn có muốn xóa dòng mặt hàng này không?",
                "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                tblChiTiet.Rows.RemoveAt(dgvChiTietBaoGia.CurrentRow.Index);
                CapNhatTongTien();
                CapNhatNut();
            }
        }

        // 5. Các nút nghiệp vụ (Lập mới, Lưu, Bỏ qua, Khách đặt hàng, Chuyển đơn bán, Hủy, Đóng)

        private void btnLapMoi_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.YeuCauQuyen("lập mới báo giá", "ADMIN", "BANHANG"))
                return;

            ResetValues();
            dangLapMoi = true;
            maBaoGiaDangChon = FunctionsNam.TaoMaTuDong("BG", "BaoGia", "MaBaoGia");

            txtMaCT.Text = maBaoGiaDangChon;
            dtpNgayLap.Value = DateTime.Today;
            txtNguoiLap.Text = FunctionsNam.TenDangNhapHienTai;
            txtTrangThai.Text = "Mới lập";

            CapNhatNut();
            cboKhachHang.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.YeuCauQuyen("lưu báo giá", "ADMIN", "BANHANG"))
                return;

            if (!DuocSuaBaoGia())
            {
                MessageBox.Show("Chỉ được lưu báo giá ở trạng thái 'Mới lập'!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboKhachHang.SelectedIndex == -1 || cboKhachHang.SelectedValue == null)
            {
                MessageBox.Show("Bạn phải chọn khách hàng!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKhachHang.Focus();
                return;
            }

            if (tblChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Báo giá phải có ít nhất một mặt hàng!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMatHang.Focus();
                return;
            }

            if (Functions.Conn == null || Functions.Conn.State != ConnectionState.Open)
                Functions.Connect();

            string maBG = txtMaCT.Text.Trim();
            if (dangLapMoi && Functions.CheckKey("SELECT MaBaoGia FROM BaoGia WHERE MaBaoGia = N'" + maBG.Replace("'", "''") + "'"))
                maBG = FunctionsNam.TaoMaTuDong("BG", "BaoGia", "MaBaoGia");

            string maKH = cboKhachHang.SelectedValue.ToString();
            int nguoiLapId = FunctionsNam.LayMaNguoiLap();
            decimal tongTien = 0;
            foreach (DataRow r in tblChiTiet.Rows)
                tongTien += Convert.ToDecimal(r["ThanhTien"]);

            SqlTransaction tran = Functions.Conn.BeginTransaction();
            try
            {
                if (dangLapMoi)
                {
                    string sqlInsertBG = @"INSERT INTO BaoGia(MaBaoGia, NgayLap, MaKH, NguoiLap, TrangThai, TongTien)
                                           VALUES(@MaBaoGia, @NgayLap, @MaKH, @NguoiLap, N'Mới lập', @TongTien)";
                    using (SqlCommand cmdBG = new SqlCommand(sqlInsertBG, Functions.Conn, tran))
                    {
                        cmdBG.Parameters.Add("@MaBaoGia", SqlDbType.NVarChar).Value = maBG;
                        cmdBG.Parameters.Add("@NgayLap", SqlDbType.DateTime).Value = dtpNgayLap.Value.Date;
                        cmdBG.Parameters.Add("@MaKH", SqlDbType.NVarChar).Value = maKH;
                        cmdBG.Parameters.Add("@NguoiLap", SqlDbType.Int).Value = nguoiLapId;
                        cmdBG.Parameters.Add("@TongTien", SqlDbType.Decimal).Value = tongTien;
                        cmdBG.ExecuteNonQuery();
                    }
                }
                else
                {
                    string sqlUpd = "UPDATE BaoGia SET MaKH = @MaKH, TongTien = @TongTien WHERE MaBaoGia = @MaBaoGia AND TrangThai = N'Mới lập'";
                    using (SqlCommand cmdUpd = new SqlCommand(sqlUpd, Functions.Conn, tran))
                    {
                        cmdUpd.Parameters.AddWithValue("@MaKH", maKH);
                        cmdUpd.Parameters.AddWithValue("@TongTien", tongTien);
                        cmdUpd.Parameters.AddWithValue("@MaBaoGia", maBG);
                        if (cmdUpd.ExecuteNonQuery() == 0)
                            throw new Exception("Báo giá không còn ở trạng thái 'Mới lập'.");
                    }

                    using (SqlCommand cmdDel = new SqlCommand("DELETE FROM ChiTietBaoGia WHERE MaBaoGia = @MaBaoGia", Functions.Conn, tran))
                    {
                        cmdDel.Parameters.AddWithValue("@MaBaoGia", maBG);
                        cmdDel.ExecuteNonQuery();
                    }
                }

                string sqlInsertCT = @"INSERT INTO ChiTietBaoGia(MaBaoGia, MaHang, SoLuong, DonGia, TyLeChietKhau, ThanhTien)
                                       VALUES(@MaBaoGia, @MaHang, @SoLuong, @DonGia, @ChietKhau, @ThanhTien)";

                foreach (DataRow r in tblChiTiet.Rows)
                {
                    int sl = Convert.ToInt32(r["SoLuong"]);
                    decimal donGia = Convert.ToDecimal(r["DonGia"]);
                    int ck = FunctionsNam.TinhChietKhau(sl);
                    decimal thanhTien = Math.Round(sl * donGia * (100 - ck) / 100m, 0);

                    using (SqlCommand cmdCT = new SqlCommand(sqlInsertCT, Functions.Conn, tran))
                    {
                        cmdCT.Parameters.AddWithValue("@MaBaoGia", maBG);
                        cmdCT.Parameters.AddWithValue("@MaHang", r["MaHang"].ToString());
                        cmdCT.Parameters.AddWithValue("@SoLuong", sl);
                        cmdCT.Parameters.AddWithValue("@DonGia", donGia);
                        cmdCT.Parameters.AddWithValue("@ChietKhau", ck);
                        cmdCT.Parameters.AddWithValue("@ThanhTien", thanhTien);
                        cmdCT.ExecuteNonQuery();
                    }
                }

                tran.Commit();
                maBaoGiaDangChon = maBG;
                dangLapMoi = false;
                Load_DataGridView();

                MessageBox.Show("Lưu báo giá thành công! (Không trừ tồn kho)",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                try { tran.Rollback(); } catch { }
                MessageBox.Show("Lỗi lưu báo giá:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.YeuCauQuyen("bỏ qua thay đổi báo giá", "ADMIN", "BANHANG"))
                return;

            maBaoGiaDangChon = "";
            Load_DataGridView();
        }

        private void btnKhachDatHang_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.YeuCauQuyen("cập nhật trạng thái đặt hàng", "ADMIN", "BANHANG"))
                return;

            if (dangLapMoi || maBaoGiaDangChon == "" || txtTrangThai.Text != "Mới lập" || tblChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Hãy lưu báo giá 'Mới lập' có mặt hàng trước khi chuyển sang 'Khách đặt hàng'!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Xác nhận khách đặt hàng cho báo giá [{maBaoGiaDangChon}]? (Chưa trừ tồn kho)",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (Functions.Conn == null || Functions.Conn.State != ConnectionState.Open)
                    Functions.Connect();

                string sql = "UPDATE BaoGia SET TrangThai = N'Khách đặt hàng' WHERE MaBaoGia = @MaBaoGia AND TrangThai = N'Mới lập'";
                using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn))
                {
                    cmd.Parameters.AddWithValue("@MaBaoGia", maBaoGiaDangChon);
                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show("Báo giá không còn ở trạng thái 'Mới lập'.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                Load_DataGridView();
                MessageBox.Show("Đã cập nhật trạng thái 'Khách đặt hàng'!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật trạng thái:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChuyenDonBan_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.YeuCauQuyen("chuyển báo giá sang đơn bán", "ADMIN", "BANHANG"))
                return;

            string maBG = maBaoGiaDangChon;
            if (dangLapMoi || maBG == "" || txtTrangThai.Text != "Khách đặt hàng" || tblChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Chỉ báo giá ở trạng thái 'Khách đặt hàng' mới được chuyển sang Đơn bán!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboKhachHang.SelectedValue == null)
            {
                MessageBox.Show("Báo giá chưa có khách hàng hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Functions.CheckKey("SELECT MaDonBan FROM DonBan WHERE MaBaoGia = N'" + maBG.Replace("'", "''") + "'"))
            {
                MessageBox.Show("Báo giá này đã được chuyển thành đơn bán trước đó!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (MessageBox.Show($"Chuyển báo giá [{maBG}] thành Đơn bán ở trạng thái 'Nháp'? (Chưa trừ tồn kho)",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (Functions.Conn == null || Functions.Conn.State != ConnectionState.Open)
                Functions.Connect();

            string maDB = FunctionsNam.TaoMaTuDong("DB", "DonBan", "MaDonBan");
            int nguoiLapId = FunctionsNam.LayMaNguoiLap();
            string maKH = cboKhachHang.SelectedValue.ToString();
            decimal tongTien = 0;
            foreach (DataRow r in tblChiTiet.Rows)
                tongTien += Convert.ToDecimal(r["ThanhTien"]);

            SqlTransaction tran = Functions.Conn.BeginTransaction();
            try
            {
                string sqlDB = @"INSERT INTO DonBan(MaDonBan, NgayLap, MaKH, LoaiDon, MaBaoGia, NguoiLap, TrangThai, TongTien)
                                 VALUES(@MaDonBan, @NgayLap, @MaKH, N'Bán lẻ', @MaBaoGia, @NguoiLap, N'Nháp', @TongTien)";
                using (SqlCommand cmdDB = new SqlCommand(sqlDB, Functions.Conn, tran))
                {
                    cmdDB.Parameters.Add("@MaDonBan", SqlDbType.NVarChar).Value = maDB;
                    cmdDB.Parameters.Add("@NgayLap", SqlDbType.DateTime).Value = DateTime.Today;
                    cmdDB.Parameters.Add("@MaKH", SqlDbType.NVarChar).Value = maKH;
                    cmdDB.Parameters.Add("@MaBaoGia", SqlDbType.NVarChar).Value = maBG;
                    cmdDB.Parameters.Add("@NguoiLap", SqlDbType.Int).Value = nguoiLapId;
                    cmdDB.Parameters.Add("@TongTien", SqlDbType.Decimal).Value = tongTien;
                    cmdDB.ExecuteNonQuery();
                }

                string sqlCT = @"INSERT INTO ChiTietBan(MaDonBan, MaHang, SoLuong, DonGiaBan, TyLeChietKhau, ThanhTien)
                                 VALUES(@MaDonBan, @MaHang, @SoLuong, @DonGiaBan, @ChietKhau, @ThanhTien)";
                foreach (DataRow r in tblChiTiet.Rows)
                {
                    int sl = Convert.ToInt32(r["SoLuong"]);
                    decimal donGia = Convert.ToDecimal(r["DonGia"]);
                    int ck = FunctionsNam.TinhChietKhau(sl);
                    decimal thanhTien = Math.Round(sl * donGia * (100 - ck) / 100m, 0);

                    using (SqlCommand cmdCT = new SqlCommand(sqlCT, Functions.Conn, tran))
                    {
                        cmdCT.Parameters.Add("@MaDonBan", SqlDbType.NVarChar).Value = maDB;
                        cmdCT.Parameters.Add("@MaHang", SqlDbType.NVarChar).Value = r["MaHang"].ToString();
                        cmdCT.Parameters.Add("@SoLuong", SqlDbType.Int).Value = sl;
                        cmdCT.Parameters.Add("@DonGiaBan", SqlDbType.Decimal).Value = donGia;
                        cmdCT.Parameters.Add("@ChietKhau", SqlDbType.Int).Value = ck;
                        cmdCT.Parameters.Add("@ThanhTien", SqlDbType.Decimal).Value = thanhTien;
                        cmdCT.ExecuteNonQuery();
                    }
                }

                string sqlUpdBG = @"UPDATE BaoGia
                                    SET TrangThai = N'Đã chuyển đơn bán'
                                    WHERE MaBaoGia = @MaBaoGia AND TrangThai = N'Khách đặt hàng'";
                using (SqlCommand cmdBG = new SqlCommand(sqlUpdBG, Functions.Conn, tran))
                {
                    cmdBG.Parameters.Add("@MaBaoGia", SqlDbType.NVarChar).Value = maBG;
                    if (cmdBG.ExecuteNonQuery() == 0)
                        throw new Exception("Báo giá không còn ở trạng thái 'Khách đặt hàng'.");
                }

                tran.Commit();
                Load_DataGridView();

                MessageBox.Show($"Đã tạo Đơn bán nháp [{maDB}] từ báo giá [{maBG}]! Chuyển sang form Đơn bán.",
                    "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                frmDonBan frmDB = new frmDonBan(maDB);
                Hide();
                frmDB.ShowDialog();
                Close();
            }
            catch (Exception ex)
            {
                try { tran.Rollback(); } catch { }
                MessageBox.Show("Lỗi chuyển sang đơn bán:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.YeuCauQuyen("hủy báo giá", "ADMIN", "BANHANG"))
                return;

            if (dangLapMoi || maBaoGiaDangChon == "" || (txtTrangThai.Text != "Mới lập" && txtTrangThai.Text != "Khách đặt hàng"))
            {
                MessageBox.Show("Chỉ được hủy báo giá đang ở trạng thái 'Mới lập' hoặc 'Khách đặt hàng'!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string lyDo = FunctionsNam.NhapLyDoHuy("Nhập lý do hủy báo giá");
            if (lyDo == null) return;
            if (string.IsNullOrWhiteSpace(lyDo))
            {
                MessageBox.Show("Bạn phải nhập lý do hủy báo giá!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc chắn muốn hủy báo giá [{maBaoGiaDangChon}] không?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (Functions.Conn == null || Functions.Conn.State != ConnectionState.Open)
                    Functions.Connect();

                string sql = @"UPDATE BaoGia
                               SET TrangThai = N'Đã hủy', LyDoHuy = @LyDoHuy
                               WHERE MaBaoGia = @MaBaoGia
                                 AND TrangThai IN (N'Mới lập', N'Khách đặt hàng')";
                using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn))
                {
                    cmd.Parameters.AddWithValue("@LyDoHuy", lyDo.Trim());
                    cmd.Parameters.AddWithValue("@MaBaoGia", maBaoGiaDangChon);
                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        MessageBox.Show("Báo giá không còn ở trạng thái cho phép hủy.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                Load_DataGridView();
                txtLyDoHuy.Text = lyDo.Trim();
                MessageBox.Show("Đã hủy báo giá thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hủy báo giá:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            Close();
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
