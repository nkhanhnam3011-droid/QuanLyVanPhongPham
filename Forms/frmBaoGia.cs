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
        private bool dangLapMoi = false;
        private int khoangCachLabelVaBox = 8;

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

                if (!string.IsNullOrWhiteSpace(FunctionsNam.CurrentUsername))
                    lblNguoiDung.Text = $"{FunctionsNam.CurrentUsername} ({FunctionsNam.CurrentRole})";

                txtMaCT.ReadOnly = true;
                txtNguoiLap.ReadOnly = true;
                txtTrangThai.ReadOnly = true;
                txtLyDoHuy.ReadOnly = true;
                txtDonGia.ReadOnly = true;
                txtChietKhau.ReadOnly = true;
                txtTongTien.ReadOnly = true;
                dtpNgayLap.Enabled = false;

                // Nhãn tổng thanh toán chỉ giữ chữ và tự căn theo ô số tiền
                lblTongThanhToan.Text = "Tổng thanh toán:";
                khoangCachLabelVaBox = Math.Max(6, txtTongTien.Left - lblTongThanhToan.Right);
                txtTongTien.LocationChanged += (s, ev) => CanChinhViTriTongThanhToan();
                txtTongTien.SizeChanged += (s, ev) => CanChinhViTriTongThanhToan();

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

                KhoiTaoBangChiTiet();
                Load_DataGridView();
                ResetValues();
                DatTrangThaiDieuKhien("khoi_tao");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khởi tạo form Báo giá: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CanChinhViTriTongThanhToan()
        {
            if (lblTongThanhToan == null || txtTongTien == null) return;
            lblTongThanhToan.Text = "Tổng thanh toán:";
            lblTongThanhToan.Left = txtTongTien.Left - lblTongThanhToan.Width - khoangCachLabelVaBox;
            lblTongThanhToan.Top = txtTongTien.Top + (txtTongTien.Height - lblTongThanhToan.Height) / 2;
        }

        private DataTable LayBangCoThamSo(string sql, params SqlParameter[] prms)
        {
            if (Functions.Conn == null || Functions.Conn.State != ConnectionState.Open)
                Functions.Connect();

            using (SqlCommand cmd = new SqlCommand(sql, Functions.Conn))
            {
                if (prms != null && prms.Length > 0)
                    cmd.Parameters.AddRange(prms);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        private void KhoiTaoBangChiTiet()
        {
            tblChiTiet = new DataTable();
            tblChiTiet.Columns.Add("MaHang", typeof(string));
            tblChiTiet.Columns.Add("TenHang", typeof(string));
            tblChiTiet.Columns.Add("SoLuong", typeof(int));
            tblChiTiet.Columns.Add("DonGia", typeof(decimal));
            tblChiTiet.Columns.Add("TyLeChietKhau", typeof(int));
            tblChiTiet.Columns.Add("ThanhTien", typeof(decimal));

            dgvChiTietBaoGia.DataSource = tblChiTiet;
            dgvChiTietBaoGia.AllowUserToAddRows = false;
            dgvChiTietBaoGia.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private void Load_DataGridView()
        {
            string sql = @"
                SELECT bg.MaBaoGia, bg.NgayLap, kh.TenKH, bg.NguoiLap, bg.TrangThai,
                       ISNULL(SUM(ct.ThanhTien), 0) AS TongTien
                FROM BaoGia bg
                LEFT JOIN KhachHang kh ON bg.MaKH = kh.MaKH
                LEFT JOIN ChiTietBaoGia ct ON bg.MaBaoGia = ct.MaBaoGia
                WHERE 1 = 1";

            List<SqlParameter> prms = new List<SqlParameter>();

            if (txtTuKhoa.Text.Trim().Length > 0)
            {
                sql += " AND (bg.MaBaoGia LIKE @TuKhoa OR kh.TenKH LIKE @TuKhoa)";
                prms.Add(new SqlParameter("@TuKhoa", "%" + txtTuKhoa.Text.Trim() + "%"));
            }

            if (cboLocTrangThai.SelectedIndex > 0)
            {
                sql += " AND bg.TrangThai = @TrangThai";
                prms.Add(new SqlParameter("@TrangThai", cboLocTrangThai.Text));
            }

            sql += @" AND bg.NgayLap >= @TuNgay AND bg.NgayLap < @DenNgay
                     GROUP BY bg.MaBaoGia, bg.NgayLap, kh.TenKH, bg.NguoiLap, bg.TrangThai
                     ORDER BY bg.MaBaoGia DESC";

            prms.Add(new SqlParameter("@TuNgay", dtpLocTuNgay.Value.Date));
            prms.Add(new SqlParameter("@DenNgay", dtpLocDenNgay.Value.Date.AddDays(1)));

            tblBG = LayBangCoThamSo(sql, prms.ToArray());
            dgvBaoGia.DataSource = tblBG;
            dgvBaoGia.AllowUserToAddRows = false;
            dgvBaoGia.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        private void Load_DataGridViewChiTiet(string maBaoGia)
        {
            string sql = @"
                SELECT ct.MaHang, hh.TenHang, ct.SoLuong, ct.DonGia, ct.TyLeChietKhau, ct.ThanhTien
                FROM ChiTietBaoGia ct
                INNER JOIN HangHoa hh ON ct.MaHang = hh.MaHang
                WHERE ct.MaBaoGia = @MaBaoGia";

            tblChiTiet = LayBangCoThamSo(sql, new SqlParameter("@MaBaoGia", maBaoGia));
            dgvChiTietBaoGia.DataSource = tblChiTiet;
            CapNhatTongTien();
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
            txtMaCT.Text = maBG;
            dtpNgayLap.Value = Convert.ToDateTime(dgvBaoGia.CurrentRow.Cells["NgayLap"].Value);
            txtNguoiLap.Text = Convert.ToString(dgvBaoGia.CurrentRow.Cells["NguoiLap"].Value);
            txtTrangThai.Text = Convert.ToString(dgvBaoGia.CurrentRow.Cells["TrangThai"].Value);

            string maKH = Functions.GetFieldValues("SELECT MaKH FROM BaoGia WHERE MaBaoGia = N'" + maBG + "'");
            if (!string.IsNullOrEmpty(maKH))
                cboKhachHang.SelectedValue = maKH;
            else
                cboKhachHang.SelectedIndex = -1;

            Load_DataGridViewChiTiet(maBG);
            ResetValuesHang();
            DatTrangThaiDieuKhien(txtTrangThai.Text == "Mới lập" ? "sua_nhap" : "chi_xem");
        }

        private void txtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (((e.KeyChar >= '0') && (e.KeyChar <= '9')) || (Convert.ToInt32(e.KeyChar) == 8))
                e.Handled = false;
            else
                e.Handled = true;
        }

        private void cboMatHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMatHang.SelectedIndex == -1 || cboMatHang.SelectedValue == null || cboMatHang.SelectedValue is DataRowView)
            {
                txtDonGia.Text = "0";
                txtChietKhau.Text = "0";
                return;
            }

            string maHang = cboMatHang.SelectedValue.ToString();
            string giaBan = Functions.GetFieldValues("SELECT GiaBan FROM HangHoa WHERE MaHang = N'" + maHang + "'");
            txtDonGia.Text = giaBan.Length == 0 ? "0" : giaBan;
            CapNhatChietKhauXemTruoc();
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
            if (!FunctionsNam.CoQuyen("Admin", "Nhân viên bán hàng"))
            {
                MessageBox.Show("Bạn không có quyền thêm mặt hàng vào báo giá!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (!dangLapMoi && txtTrangThai.Text != "Mới lập")
            {
                MessageBox.Show("Chỉ được thêm dòng khi báo giá ở trạng thái 'Mới lập'!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboMatHang.SelectedIndex == -1 || cboMatHang.SelectedValue == null)
            {
                MessageBox.Show("Bạn phải chọn mặt hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMatHang.Focus();
                return;
            }

            if (txtSoLuong.Text.Trim().Length == 0 || !int.TryParse(txtSoLuong.Text.Trim(), out int slThem) || slThem <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên lớn hơn 0", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return;
            }

            string maHang = cboMatHang.SelectedValue.ToString();
            string tenHang = cboMatHang.Text;
            decimal donGia = Convert.ToDecimal(txtDonGia.Text);

            DataRow dongTrung = null;
            foreach (DataRow r in tblChiTiet.Rows)
            {
                if (r["MaHang"].ToString() == maHang)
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
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (!dangLapMoi && txtTrangThai.Text != "Mới lập")
            {
                MessageBox.Show("Chỉ được xóa dòng khi báo giá ở trạng thái 'Mới lập'!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvChiTietBaoGia.CurrentRow == null || dgvChiTietBaoGia.CurrentRow.Index < 0)
            {
                MessageBox.Show("Bạn chưa chọn dòng nào để xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Bạn có muốn xóa dòng mặt hàng này không?",
                "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                tblChiTiet.Rows.RemoveAt(dgvChiTietBaoGia.CurrentRow.Index);
                CapNhatTongTien();
            }
        }

        private void btnLapMoi_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.CoQuyen("Admin", "Nhân viên bán hàng"))
            {
                MessageBox.Show("Bạn không có quyền lập mới báo giá!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            dangLapMoi = true;
            ResetValues();
            txtMaCT.Text = FunctionsNam.TaoMaTuDong("BG", "BaoGia", "MaBaoGia");
            dtpNgayLap.Value = DateTime.Today;
            txtNguoiLap.Text = FunctionsNam.CurrentUsername;
            txtTrangThai.Text = "Mới lập";
            DatTrangThaiDieuKhien("lap_moi");
            cboKhachHang.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.CoQuyen("Admin", "Nhân viên bán hàng"))
            {
                MessageBox.Show("Bạn không có quyền lưu báo giá!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (!dangLapMoi && txtTrangThai.Text != "Mới lập")
            {
                MessageBox.Show("Chỉ được lưu báo giá ở trạng thái 'Mới lập'!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtMaCT.Text.Trim().Length == 0)
            {
                MessageBox.Show("Bạn phải bấm Lập mới để tạo mã báo giá",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboKhachHang.SelectedIndex == -1 || cboKhachHang.SelectedValue == null)
            {
                MessageBox.Show("Bạn phải chọn khách hàng",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKhachHang.Focus();
                return;
            }

            if (tblChiTiet.Rows.Count == 0)
            {
                MessageBox.Show("Báo giá phải có ít nhất một mặt hàng",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboMatHang.Focus();
                return;
            }

            if (Functions.Conn == null || Functions.Conn.State != ConnectionState.Open)
                Functions.Connect();

            string maBG = txtMaCT.Text.Trim();
            string maKH = cboKhachHang.SelectedValue.ToString();
            string nguoiLap = txtNguoiLap.Text.Trim().Length == 0 ? FunctionsNam.CurrentUsername : txtNguoiLap.Text.Trim();

            int nguoiLapId = 0;
            if (!string.IsNullOrWhiteSpace(FunctionsNam.CurrentUserId) && int.TryParse(FunctionsNam.CurrentUserId, out int uid) && uid > 0)
            {
                nguoiLapId = uid;
            }
            else
            {
                string maTK = Functions.GetFieldValues(
                    "SELECT MaTaiKhoan FROM TaiKhoan WHERE TenDangNhap = N'" + FunctionsNam.CurrentUsername.Replace("'", "''") + "'");
                if (!int.TryParse(maTK, out nguoiLapId) || nguoiLapId <= 0)
                    nguoiLapId = 1;
            }

            if (dangLapMoi && Functions.CheckKey("SELECT MaBaoGia FROM BaoGia WHERE MaBaoGia = N'" + maBG + "'"))
            {
                maBG = FunctionsNam.TaoMaTuDong("BG", "BaoGia", "MaBaoGia");
            }

            SqlTransaction tran = Functions.Conn.BeginTransaction();
            try
            {
                if (dangLapMoi)
                {
                    string sqlInsertBG = @"INSERT INTO BaoGia(MaBaoGia, NgayLap, MaKH, NguoiLap, TrangThai)
                               VALUES(@MaBaoGia, @NgayLap, @MaKH, @NguoiLap, N'Mới lập')";
                    using (SqlCommand cmdBG = new SqlCommand(sqlInsertBG, Functions.Conn, tran))
                    {
                        cmdBG.Parameters.Add("@MaBaoGia", SqlDbType.NVarChar).Value = maBG;
                        cmdBG.Parameters.Add("@NgayLap", SqlDbType.DateTime).Value = dtpNgayLap.Value.Date;
                        cmdBG.Parameters.Add("@MaKH", SqlDbType.NVarChar).Value = maKH;
                        cmdBG.Parameters.Add("@NguoiLap", SqlDbType.Int).Value = nguoiLapId;
                        cmdBG.ExecuteNonQuery();
                    }
                }
                else
                {
                    string sqlUpd = "UPDATE BaoGia SET MaKH = @MaKH WHERE MaBaoGia = @MaBaoGia AND TrangThai = N'Mới lập'";
                    using (SqlCommand cmdUpd = new SqlCommand(sqlUpd, Functions.Conn, tran))
                    {
                        cmdUpd.Parameters.AddWithValue("@MaKH", maKH);
                        cmdUpd.Parameters.AddWithValue("@MaBaoGia", maBG);
                        int affected = cmdUpd.ExecuteNonQuery();
                        if (affected == 0)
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
                dangLapMoi = false;
                txtMaCT.Text = maBG;

                MessageBox.Show("Lưu báo giá thành công! (Không trừ tồn kho)",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Load_DataGridView();
                Load_DataGridViewChiTiet(maBG);
                DatTrangThaiDieuKhien("sua_nhap");
            }
            catch (Exception ex)
            {
                try { tran.Rollback(); } catch { }
                MessageBox.Show("Lỗi lưu báo giá: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            dangLapMoi = false;
            ResetValues();
            DatTrangThaiDieuKhien("khoi_tao");
        }

        private void btnKhachDatHang_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.CoQuyen("Admin", "Nhân viên bán hàng"))
            {
                MessageBox.Show("Bạn không có quyền cập nhật trạng thái đặt hàng!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (dangLapMoi || txtTrangThai.Text != "Mới lập")
            {
                MessageBox.Show("Hãy lưu báo giá 'Mới lập' trước khi chuyển sang 'Khách đặt hàng'!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Xác nhận khách đặt hàng cho báo giá này?",
                "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = "UPDATE BaoGia SET TrangThai = N'Khách đặt hàng' WHERE MaBaoGia = N'" + txtMaCT.Text.Trim() + "' AND TrangThai = N'Mới lập'";
                Functions.RunSql(sql);
                txtTrangThai.Text = "Khách đặt hàng";
                Load_DataGridView();
                DatTrangThaiDieuKhien("chi_xem");
            }
        }

        private void btnChuyenDonBan_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.CoQuyen("Admin", "Nhân viên bán hàng"))
            {
                MessageBox.Show("Bạn không có quyền chuyển báo giá sang đơn bán!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            string maBG = txtMaCT.Text.Trim();
            if (maBG.Length == 0 || txtTrangThai.Text != "Khách đặt hàng")
            {
                MessageBox.Show("Chỉ báo giá ở trạng thái 'Khách đặt hàng' mới được chuyển sang Đơn bán!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Functions.CheckKey("SELECT MaDonBan FROM DonBan WHERE MaBaoGia = N'" + maBG + "'"))
            {
                MessageBox.Show("Báo giá này đã được chuyển thành đơn bán trước đó!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (MessageBox.Show("Chuyển báo giá này thành Đơn bán ở trạng thái 'Nháp'? (Chưa trừ tồn kho)",
                "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (Functions.Conn == null || Functions.Conn.State != ConnectionState.Open)
                Functions.Connect();

            string maDB = FunctionsNam.TaoMaTuDong("DB", "DonBan", "MaDonBan");

            SqlTransaction tran = Functions.Conn.BeginTransaction();

            int nguoiLapId = int.TryParse(FunctionsNam.CurrentUserId, out int uid) && uid > 0 ? uid : 1;

            try
            {
                string sqlDB = @"INSERT INTO DonBan(MaDonBan, NgayLap, MaKH, LoaiDon, MaBaoGia, NguoiLap, TrangThai)
                     VALUES(@MaDonBan, @NgayLap, @MaKH, N'Bán lẻ', @MaBaoGia, @NguoiLap, N'Nháp')";
                using (SqlCommand cmdDB = new SqlCommand(sqlDB, Functions.Conn, tran))
                {
                    cmdDB.Parameters.Add("@MaDonBan", SqlDbType.NVarChar).Value = maDB;
                    cmdDB.Parameters.Add("@NgayLap", SqlDbType.DateTime).Value = DateTime.Today;
                    cmdDB.Parameters.Add("@MaKH", SqlDbType.NVarChar).Value = cboKhachHang.SelectedValue.ToString();
                    cmdDB.Parameters.Add("@MaBaoGia", SqlDbType.NVarChar).Value = maBG;
                    cmdDB.Parameters.Add("@NguoiLap", SqlDbType.Int).Value = nguoiLapId;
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
                    int rows = cmdBG.ExecuteNonQuery();
                    if (rows == 0)
                        throw new Exception("Báo giá không còn ở trạng thái 'Khách đặt hàng'.");
                }

                tran.Commit();
                txtTrangThai.Text = "Đã chuyển đơn bán";
                Load_DataGridView();
                DatTrangThaiDieuKhien("chi_xem");

                MessageBox.Show($"Đã tạo Đơn bán nháp [{maDB}] từ báo giá [{maBG}]! Chuyển sang form Đơn bán.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                frmDonBan frmDB = new frmDonBan();
                this.Hide();
                frmDB.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                try { tran.Rollback(); } catch { }
                MessageBox.Show("Lỗi chuyển sang đơn bán: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            if (!FunctionsNam.CoQuyen("Admin", "Nhân viên bán hàng"))
            {
                MessageBox.Show("Bạn không có quyền hủy báo giá!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            if (dangLapMoi || (txtTrangThai.Text != "Mới lập" && txtTrangThai.Text != "Khách đặt hàng"))
            {
                MessageBox.Show("Chỉ được hủy báo giá đang ở trạng thái 'Mới lập' hoặc 'Khách đặt hàng'!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn hủy báo giá này không?",
                "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = @"UPDATE BaoGia
                               SET TrangThai = N'Đã hủy'
                               WHERE MaBaoGia = N'" + txtMaCT.Text.Trim() + @"'
                                 AND TrangThai IN (N'Mới lập', N'Khách đặt hàng')";
                Functions.RunSql(sql);
                txtTrangThai.Text = "Đã hủy";
                Load_DataGridView();
                DatTrangThaiDieuKhien("chi_xem");
            }
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            if (dtpLocTuNgay.Value.Date > dtpLocDenNgay.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn Đến ngày!",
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

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CapNhatTongTien()
        {
            decimal tong = 0;
            foreach (DataRow r in tblChiTiet.Rows)
                tong += Convert.ToDecimal(r["ThanhTien"]);

            txtTongTien.Text = $"{tong:N0} đ";
            CanChinhViTriTongThanhToan();
        }

        private void ResetValues()
        {
            txtMaCT.Text = "";
            dtpNgayLap.Value = DateTime.Today;
            cboKhachHang.SelectedIndex = -1;
            txtNguoiLap.Text = "";
            txtTrangThai.Text = "";
            txtLyDoHuy.Text = "";
            if (tblChiTiet != null) tblChiTiet.Rows.Clear();
            CapNhatTongTien();
            ResetValuesHang();
        }

        private void ResetValuesHang()
        {
            cboMatHang.SelectedIndex = -1;
            txtSoLuong.Text = "";
            txtDonGia.Text = "0";
            txtChietKhau.Text = "0";
        }

        private void DatTrangThaiDieuKhien(string trangThaiForm)
        {
            bool coQuyenSua = FunctionsNam.CoQuyen("Admin", "Nhân viên bán hàng");
            bool choPhepNhap = coQuyenSua && (trangThaiForm == "lap_moi" || trangThaiForm == "sua_nhap");

            cboKhachHang.Enabled = choPhepNhap;
            cboMatHang.Enabled = choPhepNhap;
            txtSoLuong.Enabled = choPhepNhap;
            btnThemDong.Enabled = choPhepNhap;
            btnXoaDong.Enabled = choPhepNhap;
            btnLuu.Enabled = choPhepNhap;
            btnBoQua.Enabled = coQuyenSua && (trangThaiForm == "lap_moi" || trangThaiForm == "sua_nhap");

            btnLapMoi.Enabled = coQuyenSua && (trangThaiForm != "lap_moi");
            btnKhachDatHang.Enabled = coQuyenSua && !dangLapMoi && (txtTrangThai.Text == "Mới lập");
            btnChuyenDonBan.Enabled = coQuyenSua && !dangLapMoi && (txtTrangThai.Text == "Khách đặt hàng");
            btnHuy.Enabled = coQuyenSua && !dangLapMoi &&
                (txtTrangThai.Text == "Mới lập" || txtTrangThai.Text == "Khách đặt hàng");

            if (btnDong != null)
                btnDong.Enabled = true;
        }
    }
}