using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using QuanLyVanPhongPham.Class;
using QuanLyVanPhongPham.Forms;

namespace QuanLyVanPhongPham
{
    /// <summary>
    /// Form quản lý văn phòng phẩm (bảng HangHoa), kèm lối vào nhanh sang frmLoaiHang và frmDonViTinh.
    /// Người phụ trách: Quốc Tùng.
    /// Quy tắc áp dụng: QT12 (ngừng sử dụng thay vì xóa khi đã có giao dịch), QT13 (kiểm tra quyền trong mã xử lý).
    /// Tồn kho (SoLuongTon) KHÔNG sửa được ở đây: chỉ thay đổi khi xác nhận phiếu nhập / đơn bán / phiếu trả.
    /// </summary>
    public partial class frmSanPham : Form
    {
        private enum CheDoNhap { Xem, ThemMoi, Sua }
        private CheDoNhap cheDo = CheDoNhap.Xem;

        private bool dangNapDuLieu = false;
        private bool chiTraCuu = false;

        // Quyền ghi dữ liệu danh mục: Admin và Nhân viên kho (Bán hàng, Kế toán chỉ tra cứu)
        private static readonly string[] QuyenQuanLy = { "ADMIN", "KHO" };

        public frmSanPham()
        {
            InitializeComponent();
        }

        // ==================================================================
        // MENU ĐIỀU HƯỚNG (giống các form khác: Hệ thống, Danh mục, Nghiệp vụ, Báo cáo, Thoát)
        // ==================================================================

        /// <summary>Ẩn mục menu mà vai trò hiện tại không được mở (theo ma trận phân quyền mục 2.1.2).</summary>
        private void PhanQuyenMenu()
        {
            mnuTaiKhoan.Visible = FunctionsQTung.CoQuyen("ADMIN");
            mnuKhachHang.Visible = FunctionsQTung.CoQuyen("ADMIN", "BANHANG", "KETOAN");
            mnuNhaCungCap.Visible = FunctionsQTung.CoQuyen("ADMIN", "KHO", "KETOAN");
            mnuBaoGia.Visible = FunctionsQTung.CoQuyen("ADMIN", "BANHANG", "KETOAN");
            mnuPhieuNhap.Visible = FunctionsQTung.CoQuyen("ADMIN", "KHO", "KETOAN");
            mnuBCDoanhThu.Visible = FunctionsQTung.CoQuyen("ADMIN", "KETOAN");
            // frmSanPham, frmDonBan, frmTraHang, frmBaoCaoTonKho: cả 4 vai trò đều được mở
        }

        /// <summary>
        /// Mở form khác theo tên lớp. Dùng Type.GetType nên code vẫn biên dịch được kể cả khi tên form
        /// của thành viên khác thay đổi; nếu chưa có form đó sẽ báo thông báo thay vì lỗi biên dịch.
        /// </summary>
        private void MoForm(params string[] tenCacForm)
        {
            // Nếu mở từ Trang chủ thì để frmTrangChu điều phối chuyển màn hình, tránh mở trùng
            if (this.Owner is frmTrangChu)
                return;

            if (cheDo != CheDoNhap.Xem)
            {
                CanhBao("Vui lòng Lưu hoặc Bỏ qua thao tác đang nhập trước khi chuyển sang form khác!");
                return;
            }

            Type loai = null;
            foreach (string ten in tenCacForm)
            {
                loai = Type.GetType("QuanLyVanPhongPham.Forms." + ten) ?? Type.GetType("QuanLyVanPhongPham." + ten);
                if (loai != null) break;
            }
            if (loai == null)
            {
                MessageBox.Show("Chưa có form " + tenCacForm[0] + " trong dự án.", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Form f;
            try
            {
                f = (Form)Activator.CreateInstance(loai);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không mở được " + loai.Name + ":\n" + ex.Message, "Lỗi",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this.Hide();
            try { f.ShowDialog(); }
            finally { f.Dispose(); this.Show(); }
        }

        private void mnuQuanLyTaiKhoan_Click(object sender, EventArgs e) { MoForm("frmQuanLyTaiKhoan", "frmTaiKhoan"); }
        private void mnuKhachHang_Click(object sender, EventArgs e) { MoForm("frmKhachHang"); }
        private void mnuNhaCungCap_Click(object sender, EventArgs e) { MoForm("frmNhaCungCap"); }
        private void mnuBaoGia_Click(object sender, EventArgs e) { MoForm("frmBaoGia"); }
        private void mnuDonBan_Click(object sender, EventArgs e) { MoForm("frmDonBan"); }
        private void mnuPhieuNhap_Click(object sender, EventArgs e) { MoForm("frmPhieuNhap"); }
        private void mnuTraHang_Click(object sender, EventArgs e) { MoForm("frmTraHang"); }
        private void mnuBaoCaoDoanhThu_Click(object sender, EventArgs e) { MoForm("frmBaoCaoDoanhThu"); }
        private void mnuBaoCaoTonKho_Click(object sender, EventArgs e) { MoForm("frmBaoCaoTonKho"); }
        private void mnuSanPham_Click(object sender, EventArgs e) { /* đang ở form Văn phòng phẩm */ }

        private void mnuTrangChu_Click(object sender, EventArgs e)
        {
            if (this.Owner is frmTrangChu)
                return;
            this.Close();
        }

        private void lnkDangXuat_Click(object sender, EventArgs e)
        {
            if (cheDo != CheDoNhap.Xem)
            {
                CanhBao("Vui lòng Lưu hoặc Bỏ qua thao tác đang nhập trước khi đăng xuất!");
                return;
            }
            if (this.Owner is frmTrangChu)
            {
                mnuDangXuat.PerformClick();
                return;
            }
            if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Thông báo",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                FunctionsLy.DangXuat();
                this.Close();
            }
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            if (this.Owner is frmTrangChu)
                return;

            if (cheDo != CheDoNhap.Xem)
            {
                CanhBao("Vui lòng Lưu hoặc Bỏ qua thao tác đang nhập trước khi đăng xuất!");
                return;
            }
            if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Thông báo",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                FunctionsLy.DangXuat();
                this.Close();
            }
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            if (this.Owner is frmTrangChu)
                return;
            if (cheDo != CheDoNhap.Xem)
            {
                CanhBao("Vui lòng Lưu hoặc Bỏ qua thao tác đang nhập trước khi thoát!");
                return;
            }
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình không?", "Xác nhận thoát",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }

        // ==================================================================
        // 1. KHỞI TẠO
        // ==================================================================
        private void frmSanPham_Load(object sender, EventArgs e)
        {
            // Lỗi trong sự kiện Load (sai chuỗi kết nối, thiếu bảng, thiếu cột...) rất dễ bị nuốt khiến form trống,
            // nên bắt lại và hiện nguyên nhân thật.
            try
            {
                if (!FunctionsQTung.YeuCauQuyen("mở Quản lý văn phòng phẩm", "ADMIN", "KHO", "BANHANG", "KETOAN"))
                {
                    Close();
                    return;
                }

                lblNguoiDung.Text = FunctionsQTung.TenDangNhapHienTai;
                flpPhien.Left = this.ClientSize.Width - flpPhien.PreferredSize.Width - 12;
                lnkDangXuat.Click += lnkDangXuat_Click;

                DanhMucDb.KhoiTaoPhien();
                PhanQuyenMenu();
                KhoiTaoForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không khởi tạo được frmSanPham:\n" + ex.Message +
                    "\n\nKiểm tra: chuỗi kết nối trong App.config, tên bảng/cột và dữ liệu mẫu.",
                    "Lỗi khởi tạo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KhoiTaoForm()
        {
            chiTraCuu = !FunctionsQTung.CoQuyen(QuyenQuanLy);

            cboLocTrangThai.SelectedIndex = 0;
            NapComboLoc();
            NapComboNhap(null, null);
            dgvHangHoa.AutoGenerateColumns = true;
            NapDanhSach();
            ResetValues();

            // Người chỉ tra cứu không cần mở form phụ để thêm/sửa loại hàng, đơn vị tính
            if (chiTraCuu)
            {
                btnLoaiHang.Enabled = false;
                btnDonViTinh.Enabled = false;
                this.Text += " (chỉ tra cứu)";
                lblCheDo.Visible = true;
            }
        }

        private void frmSanPham_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (cheDo != CheDoNhap.Xem)
            {
                DialogResult kq = MessageBox.Show(
                    "Bạn đang thêm/sửa hàng hóa dở dang. Thoát và bỏ các thay đổi chưa lưu?",
                    "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (kq == DialogResult.No) e.Cancel = true;
            }
        }

        // ==================================================================
        // 2. NẠP COMBOBOX
        // ==================================================================

        /// <summary>ComboBox lọc: có mục "Tất cả", gồm cả loại hàng đã ngừng để lọc được hàng cũ.</summary>
        private void NapComboLoc()
        {
            string sql = "SELECT '' AS MaLoai, N'-- Tất cả loại --' AS TenLoai, 0 AS Thu " +
                         "UNION ALL SELECT MaLoai, TenLoai, 1 FROM LoaiHang ORDER BY Thu, TenLoai";
            DataTable t = DanhMucDb.GetDataToTable(sql, new SqlParameter[0]);
            cboLocLoaiHang.DataSource = null;
            cboLocLoaiHang.DisplayMember = "TenLoai";
            cboLocLoaiHang.ValueMember = "MaLoai";
            cboLocLoaiHang.DataSource = t;
            cboLocLoaiHang.SelectedIndex = 0;
        }

        /// <summary>
        /// ComboBox nhập liệu: chỉ nạp mục đang sử dụng. Khi xem/sửa một mặt hàng cũ có loại hàng hoặc ĐVT đã ngừng,
        /// truyền mã đó vào để mục ấy vẫn hiển thị đúng (không bị trống).
        /// </summary>
        private void NapComboNhap(string maLoaiGiu, string maDVTGiu)
        {
            DataTable tl = DanhMucDb.GetDataToTable(
                "SELECT '' AS MaLoai, N'-- Chọn loại hàng --' AS TenLoai, 0 AS Thu " +
                "UNION ALL SELECT MaLoai, MaLoai + N' - ' + TenLoai, 1 FROM LoaiHang WHERE TrangThai = 1 OR MaLoai = @Giu " +
                "ORDER BY Thu, TenLoai",
                new SqlParameter[] { new SqlParameter("@Giu", maLoaiGiu ?? "") });
            cboLoaiHang.DataSource = null;
            cboLoaiHang.DisplayMember = "TenLoai";
            cboLoaiHang.ValueMember = "MaLoai";
            cboLoaiHang.DataSource = tl;
            cboLoaiHang.SelectedIndex = 0;

            DataTable td = DanhMucDb.GetDataToTable(
                "SELECT '' AS MaDVT, N'-- Chọn ĐVT --' AS TenDVT, 0 AS Thu " +
                "UNION ALL SELECT MaDVT, MaDVT + N' - ' + TenDVT, 1 FROM DonViTinh WHERE TrangThai = 1 OR MaDVT = @Giu " +
                "ORDER BY Thu, TenDVT",
                new SqlParameter[] { new SqlParameter("@Giu", maDVTGiu ?? "") });
            cboDonViTinh.DataSource = null;
            cboDonViTinh.DisplayMember = "TenDVT";
            cboDonViTinh.ValueMember = "MaDVT";
            cboDonViTinh.DataSource = td;
            cboDonViTinh.SelectedIndex = 0;
        }

        // Mở form phụ bằng ShowDialog(), đóng xong nạp lại các ComboBox (giữ lại lựa chọn đang có)
        private void btnLoaiHang_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;

            string dangChonLoc = Convert.ToString(cboLocLoaiHang.SelectedValue);
            string dangChonNhap = Convert.ToString(cboLoaiHang.SelectedValue);
            string dvt = Convert.ToString(cboDonViTinh.SelectedValue);

            using (frmLoaiHang f = new frmLoaiHang()) { f.ShowDialog(this); }
            if (FunctionsLy.MaTaiKhoan == 0)
            {
                if (this.Owner is frmTrangChu) this.Owner.Close();
                this.Close();
                return;
            }
            if (this.IsDisposed || !this.Visible) return;

            NapComboLoc();
            if (!string.IsNullOrEmpty(dangChonLoc)) cboLocLoaiHang.SelectedValue = dangChonLoc;
            NapComboNhap(dangChonNhap, dvt);
            if (!string.IsNullOrEmpty(dangChonNhap)) cboLoaiHang.SelectedValue = dangChonNhap;
            if (!string.IsNullOrEmpty(dvt)) cboDonViTinh.SelectedValue = dvt;
            NapDanhSach();
            if (cheDo == CheDoNhap.Xem) ResetValues();
        }

        private void btnDonViTinh_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;

            string loai = Convert.ToString(cboLoaiHang.SelectedValue);
            string dangChonNhap = Convert.ToString(cboDonViTinh.SelectedValue);

            using (frmDonViTinh f = new frmDonViTinh()) { f.ShowDialog(this); }
            if (FunctionsLy.MaTaiKhoan == 0)
            {
                if (this.Owner is frmTrangChu) this.Owner.Close();
                this.Close();
                return;
            }
            if (this.IsDisposed || !this.Visible) return;

            NapComboNhap(loai, dangChonNhap);
            if (!string.IsNullOrEmpty(loai)) cboLoaiHang.SelectedValue = loai;
            if (!string.IsNullOrEmpty(dangChonNhap)) cboDonViTinh.SelectedValue = dangChonNhap;
            NapDanhSach();
            if (cheDo == CheDoNhap.Xem) ResetValues();
        }

        // ==================================================================
        // 3. HÀM HỖ TRỢ GIAO DIỆN
        // ==================================================================
        private void ResetValues()
        {
            cheDo = CheDoNhap.Xem;
            txtMaHang.Clear();
            txtTenHang.Clear();
            txtGiaBan.Clear();
            txtMucTonToiThieu.Clear();
            txtSoLuongTon.Text = "0";
            cboLoaiHang.SelectedIndex = 0;
            cboDonViTinh.SelectedIndex = 0;
            chkDangSuDung.Checked = false;
            CapNhatNut();
        }

        private void CapNhatNut()
        {
            bool dangNhap = (cheDo != CheDoNhap.Xem);
            bool coBanGhi = !dangNhap && txtMaHang.Text.Trim() != "";

            txtMaHang.ReadOnly = (cheDo != CheDoNhap.ThemMoi);      // Sửa: khóa ô Mã hàng
            txtTenHang.ReadOnly = !dangNhap;
            txtGiaBan.ReadOnly = !dangNhap;
            txtMucTonToiThieu.ReadOnly = !dangNhap;
            cboLoaiHang.Enabled = dangNhap;
            cboDonViTinh.Enabled = dangNhap;
            // txtSoLuongTon luôn ReadOnly (đặt trong Designer): không sửa tồn kho trực tiếp

            btnThem.Enabled = !chiTraCuu && !dangNhap;
            btnSua.Enabled = !chiTraCuu && coBanGhi;
            btnXoa.Enabled = !chiTraCuu && coBanGhi;
            btnNgungKichHoat.Enabled = !chiTraCuu && coBanGhi;
            btnLuu.Enabled = !chiTraCuu && dangNhap;
            btnBoQua.Enabled = !chiTraCuu && dangNhap;

            btnTimKiem.Enabled = !dangNhap;
            btnHienThiToanBo.Enabled = !dangNhap;
            dgvHangHoa.Enabled = !dangNhap;
        }

        private static string EscapeLike(string s)
        {
            return s.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
        }

        private static void CanhBao(string noiDung)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static void BaoLoi(string noiDung, string tieuDe = "Lỗi")
        {
            MessageBox.Show(noiDung, tieuDe, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>QT13: kiểm tra quyền ngay trong mã xử lý của từng nút.</summary>
        private bool KiemTraQuyen()
        {
            return FunctionsQTung.YeuCauQuyen("quản lý văn phòng phẩm", QuyenQuanLy);
        }

        // ==================================================================
        // 4. NẠP DỮ LIỆU, TÌM KIẾM VÀ LỌC
        // ==================================================================
        private void NapDanhSach()
        {
            string tuKhoa = txtTuKhoa.Text.Trim();
            string maLoaiLoc = Convert.ToString(cboLocLoaiHang.SelectedValue);

            string sql =
                "SELECT h.MaHang, h.TenHang, h.MaLoai, l.TenLoai, h.MaDVT, d.TenDVT, h.GiaBan, h.SoLuongTon, h.MucTonToiThieu, h.TrangThai, " +
                "CASE WHEN h.TrangThai = 1 THEN N'Đang sử dụng' ELSE N'Ngừng sử dụng' END AS TenTrangThai " +
                "FROM HangHoa h " +
                "INNER JOIN LoaiHang l ON h.MaLoai = l.MaLoai " +
                "INNER JOIN DonViTinh d ON h.MaDVT = d.MaDVT " +
                "WHERE 1 = 1";
            List<SqlParameter> prms = new List<SqlParameter>();

            if (tuKhoa != "")
            {
                sql += " AND (h.MaHang LIKE @TuKhoa OR h.TenHang LIKE @TuKhoa)";
                prms.Add(new SqlParameter("@TuKhoa", "%" + EscapeLike(tuKhoa) + "%"));
            }
            if (!string.IsNullOrEmpty(maLoaiLoc))
            {
                sql += " AND h.MaLoai = @MaLoai";
                prms.Add(new SqlParameter("@MaLoai", maLoaiLoc));
            }
            if (cboLocTrangThai.SelectedIndex == 1) sql += " AND h.TrangThai = 1";
            else if (cboLocTrangThai.SelectedIndex == 2) sql += " AND h.TrangThai = 0";
            sql += " ORDER BY h.MaHang";

            DataTable tbl = DanhMucDb.GetDataToTable(sql, prms.ToArray());

            dangNapDuLieu = true;
            dgvHangHoa.DataSource = tbl;
            dgvHangHoa.Columns["MaHang"].HeaderText = "Mã hàng";
            dgvHangHoa.Columns["TenHang"].HeaderText = "Tên hàng";
            dgvHangHoa.Columns["TenLoai"].HeaderText = "Loại hàng";
            dgvHangHoa.Columns["TenDVT"].HeaderText = "ĐVT";
            dgvHangHoa.Columns["GiaBan"].HeaderText = "Giá bán";
            dgvHangHoa.Columns["SoLuongTon"].HeaderText = "Số lượng tồn";
            dgvHangHoa.Columns["MucTonToiThieu"].HeaderText = "Tồn tối thiểu";
            dgvHangHoa.Columns["TenTrangThai"].HeaderText = "Trạng thái";
            dgvHangHoa.Columns["GiaBan"].DefaultCellStyle.Format = "N0";
            dgvHangHoa.Columns["GiaBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvHangHoa.Columns["SoLuongTon"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvHangHoa.Columns["MucTonToiThieu"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            // Ẩn các cột mã khóa ngoại và cột bit: lưới hiển thị TenLoai, TenDVT thay cho mã
            dgvHangHoa.Columns["MaLoai"].Visible = false;
            dgvHangHoa.Columns["MaDVT"].Visible = false;
            dgvHangHoa.Columns["TrangThai"].Visible = false;
            // Tô màu như bản mẫu: tồn = 0 đỏ đậm; tồn <= mức tối thiểu cam đậm
            foreach (DataGridViewRow r in dgvHangHoa.Rows)
            {
                int ton = Convert.ToInt32(r.Cells["SoLuongTon"].Value);
                int muc = Convert.ToInt32(r.Cells["MucTonToiThieu"].Value);
                if (ton == 0)
                {
                    r.Cells["SoLuongTon"].Style.ForeColor = System.Drawing.Color.FromArgb(196, 43, 28);
                    r.Cells["SoLuongTon"].Style.Font = new System.Drawing.Font(dgvHangHoa.Font, System.Drawing.FontStyle.Bold);
                }
                else if (ton <= muc)
                {
                    r.Cells["SoLuongTon"].Style.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
                    r.Cells["SoLuongTon"].Style.Font = new System.Drawing.Font(dgvHangHoa.Font, System.Drawing.FontStyle.Bold);
                }
            }
            dgvHangHoa.ClearSelection();
            dgvHangHoa.CurrentCell = null;
            dangNapDuLieu = false;
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            NapDanhSach();
            ResetValues();
            if (dgvHangHoa.Rows.Count == 0)
                MessageBox.Show("Không tìm thấy mặt hàng nào phù hợp điều kiện!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnHienThiToanBo_Click(object sender, EventArgs e)
        {
            txtTuKhoa.Clear();
            cboLocLoaiHang.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndex = 0;
            NapDanhSach();
            ResetValues();
        }

        private void txtTuKhoa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnTimKiem.PerformClick();
            }
        }

        private void dgvHangHoa_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNapDuLieu || cheDo != CheDoNhap.Xem) return;
            if (dgvHangHoa.CurrentRow == null || dgvHangHoa.CurrentRow.Index < 0) return;

            DataGridViewRow r = dgvHangHoa.CurrentRow;
            string maLoai = Convert.ToString(r.Cells["MaLoai"].Value);
            string maDVT = Convert.ToString(r.Cells["MaDVT"].Value);

            // Nạp lại combo để loại hàng/ĐVT đã ngừng của mặt hàng này vẫn hiển thị được
            NapComboNhap(maLoai, maDVT);

            txtMaHang.Text = Convert.ToString(r.Cells["MaHang"].Value);
            txtTenHang.Text = Convert.ToString(r.Cells["TenHang"].Value);
            cboLoaiHang.SelectedValue = maLoai;
            cboDonViTinh.SelectedValue = maDVT;
            txtGiaBan.Text = Convert.ToDecimal(r.Cells["GiaBan"].Value).ToString("0", CultureInfo.InvariantCulture);
            txtSoLuongTon.Text = Convert.ToString(r.Cells["SoLuongTon"].Value);
            txtMucTonToiThieu.Text = Convert.ToString(r.Cells["MucTonToiThieu"].Value);
            chkDangSuDung.Checked = Convert.ToBoolean(r.Cells["TrangThai"].Value);
            CapNhatNut();
        }

        private void ChonDong(string ma)
        {
            foreach (DataGridViewRow r in dgvHangHoa.Rows)
            {
                if (string.Equals(Convert.ToString(r.Cells["MaHang"].Value), ma, StringComparison.OrdinalIgnoreCase))
                {
                    dgvHangHoa.CurrentCell = r.Cells["TenHang"];
                    r.Selected = true;
                    break;
                }
            }
        }

        // ==================================================================
        // 5. CÁC NÚT THAO TÁC
        // ==================================================================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;

            dgvHangHoa.ClearSelection();
            NapComboNhap(null, null);                // thêm mới: chỉ cho chọn loại hàng/ĐVT đang sử dụng
            txtMaHang.Clear();
            txtTenHang.Clear();
            txtGiaBan.Clear();
            txtMucTonToiThieu.Text = "5";
            txtSoLuongTon.Text = "0";                // hàng mới luôn tồn 0, tồn chỉ tăng khi xác nhận phiếu nhập
            chkDangSuDung.Checked = true;
            cheDo = CheDoNhap.ThemMoi;
            CapNhatNut();
            txtMaHang.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;
            if (txtMaHang.Text.Trim() == "")
            {
                CanhBao("Vui lòng chọn mặt hàng cần sửa trên lưới!");
                return;
            }
            cheDo = CheDoNhap.Sua;
            CapNhatNut();
            txtTenHang.Focus();
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;

            ResetValues();
            NapComboNhap(null, null);
            dgvHangHoa.ClearSelection();
            dgvHangHoa.CurrentCell = null;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;
            if (cheDo == CheDoNhap.Xem) return;

            string ma = txtMaHang.Text.Trim().ToUpper();
            string ten = txtTenHang.Text.Trim();

            // ---- 1. Kiểm tra bắt buộc nhập ----
            if (ma == "")
            {
                CanhBao("Vui lòng nhập mã hàng!");
                txtMaHang.Focus();
                return;
            }
            if (!Regex.IsMatch(ma, "^[A-Z0-9_]+$"))
            {
                CanhBao("Mã hàng chỉ gồm chữ cái không dấu, chữ số hoặc dấu gạch dưới, không chứa khoảng trắng!");
                txtMaHang.Focus();
                return;
            }
            if (ten == "")
            {
                CanhBao("Vui lòng nhập tên hàng!");
                txtTenHang.Focus();
                return;
            }
            if (string.IsNullOrEmpty(Convert.ToString(cboLoaiHang.SelectedValue)))
            {
                CanhBao("Vui lòng chọn loại hàng!");
                cboLoaiHang.Focus();
                return;
            }
            if (string.IsNullOrEmpty(Convert.ToString(cboDonViTinh.SelectedValue)))
            {
                CanhBao("Vui lòng chọn đơn vị tính!");
                cboDonViTinh.Focus();
                return;
            }

            // ---- 2. Kiểm tra giá trị số: giá bán > 0, mức tồn tối thiểu >= 0 ----
            decimal giaBan;
            if (!decimal.TryParse(txtGiaBan.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out giaBan) || giaBan <= 0)
            {
                CanhBao("Giá bán phải là số nguyên lớn hơn 0!");
                txtGiaBan.Focus();
                txtGiaBan.SelectAll();
                return;
            }
            int mucTon;
            if (!int.TryParse(txtMucTonToiThieu.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out mucTon) || mucTon < 0)
            {
                CanhBao("Mức tồn tối thiểu phải là số nguyên lớn hơn hoặc bằng 0!");
                txtMucTonToiThieu.Focus();
                txtMucTonToiThieu.SelectAll();
                return;
            }

            string maLoai = Convert.ToString(cboLoaiHang.SelectedValue);
            string maDVT = Convert.ToString(cboDonViTinh.SelectedValue);

            try
            {
                // ---- 3. Trùng mã (chỉ khi thêm mới) ----
                if (cheDo == CheDoNhap.ThemMoi &&
                    DemBanGhi("SELECT COUNT(*) FROM HangHoa WHERE MaHang = @Ma", new SqlParameter("@Ma", ma)) > 0)
                {
                    BaoLoi("Mã hàng '" + ma + "' đã tồn tại! Vui lòng nhập mã khác.", "Trùng mã");
                    txtMaHang.Focus();
                    txtMaHang.SelectAll();
                    return;
                }

                // ---- 4. Trùng tên hàng cùng loại: cảnh báo, cho người dùng quyết định ----
                int trungTen = DemBanGhi(
                    "SELECT COUNT(*) FROM HangHoa WHERE TenHang = @Ten AND MaLoai = @Loai AND MaHang <> @Ma",
                    new SqlParameter("@Ten", ten), new SqlParameter("@Loai", maLoai), new SqlParameter("@Ma", ma));
                if (trungTen > 0 &&
                    MessageBox.Show("Đã có mặt hàng cùng tên '" + ten + "' trong loại hàng này.\nBạn vẫn muốn lưu không?",
                                    "Trùng tên hàng", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    txtTenHang.Focus();
                    return;
                }

                SqlParameter[] p = new SqlParameter[]
                {
                    new SqlParameter("@Ma", ma),
                    new SqlParameter("@Ten", ten),
                    new SqlParameter("@Loai", maLoai),
                    new SqlParameter("@DVT", maDVT),
                    new SqlParameter("@Gia", SqlDbType.Decimal) { Precision = 18, Scale = 0, Value = giaBan },
                    new SqlParameter("@Muc", mucTon)
                };

                if (cheDo == CheDoNhap.ThemMoi)
                {
                    // Hàng mới: tồn = 0, trạng thái kinh doanh = 1
                    DanhMucDb.RunSql(
                        "INSERT INTO HangHoa(MaHang, TenHang, MaLoai, MaDVT, GiaBan, SoLuongTon, MucTonToiThieu, TrangThai) " +
                        "VALUES(@Ma, @Ten, @Loai, @DVT, @Gia, 0, @Muc, 1)", p);
                }
                else
                {
                    // Sửa: KHÔNG đụng tới SoLuongTon; đổi giá bán không ảnh hưởng chứng từ cũ vì ChiTietBan đã lưu cố định giá
                    DanhMucDb.RunSql(
                        "UPDATE HangHoa SET TenHang = @Ten, MaLoai = @Loai, MaDVT = @DVT, GiaBan = @Gia, MucTonToiThieu = @Muc " +
                        "WHERE MaHang = @Ma", p);
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    BaoLoi("Mã hàng '" + ma + "' đã tồn tại!", "Trùng mã");
                else if (ex.Number == 547)
                    BaoLoi("Dữ liệu không hợp lệ (vi phạm ràng buộc khóa ngoại hoặc CHECK):\n" + ex.Message);
                else
                    BaoLoi("Không lưu được dữ liệu:\n" + ex.Message);
                return;
            }

            MessageBox.Show("Lưu mặt hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            NapDanhSach();
            ResetValues();
            ChonDong(ma);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;
            string ma = txtMaHang.Text.Trim();
            string ten = txtTenHang.Text.Trim();
            if (ma == "")
            {
                CanhBao("Vui lòng chọn mặt hàng cần xóa trên lưới!");
                return;
            }

            // QT12: hàng đã có trong báo giá / đơn bán / phiếu nhập thì chặn xóa
            DataTable t;
            try
            {
                t = DanhMucDb.GetDataToTable(
                    "SELECT (SELECT COUNT(*) FROM ChiTietBaoGia WHERE MaHang = @Ma) AS SoBaoGia, " +
                    "       (SELECT COUNT(*) FROM ChiTietBan    WHERE MaHang = @Ma) AS SoDonBan, " +
                    "       (SELECT COUNT(*) FROM ChiTietNhap   WHERE MaHang = @Ma) AS SoPhieuNhap",
                    new SqlParameter[] { new SqlParameter("@Ma", ma) });
            }
            catch (SqlException ex)
            {
                BaoLoi("Không kiểm tra được dữ liệu liên quan:\n" + ex.Message);
                return;
            }
            int soBaoGia = Convert.ToInt32(t.Rows[0]["SoBaoGia"]);
            int soDonBan = Convert.ToInt32(t.Rows[0]["SoDonBan"]);
            int soPhieuNhap = Convert.ToInt32(t.Rows[0]["SoPhieuNhap"]);
            if (soBaoGia + soDonBan + soPhieuNhap > 0)
            {
                MessageBox.Show(
                    "Không thể xóa mặt hàng '" + ten + "' vì đã phát sinh giao dịch:\n" +
                    "  • Dòng báo giá: " + soBaoGia + "\n  • Dòng đơn bán: " + soDonBan + "\n  • Dòng phiếu nhập: " + soPhieuNhap + "\n\n" +
                    "Hãy dùng nút \"Ngừng / Kích hoạt\" để ngừng kinh doanh, lịch sử giao dịch vẫn được giữ nguyên.",
                    "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa mặt hàng '" + ten + "' không?", "Xác nhận xóa",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;

            try
            {
                DanhMucDb.RunSql("DELETE FROM HangHoa WHERE MaHang = @Ma", new SqlParameter[] { new SqlParameter("@Ma", ma) });
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("Không thể xóa vì mặt hàng đã được sử dụng ở nơi khác. Hãy dùng \"Ngừng / Kích hoạt\".",
                                    "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    BaoLoi("Không xóa được:\n" + ex.Message);
                return;
            }

            MessageBox.Show("Đã xóa mặt hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            NapDanhSach();
            ResetValues();
        }

        private void btnNgungKichHoat_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;
            string ma = txtMaHang.Text.Trim();
            string ten = txtTenHang.Text.Trim();
            if (ma == "")
            {
                CanhBao("Vui lòng chọn mặt hàng trên lưới!");
                return;
            }

            bool dangKinhDoanh = chkDangSuDung.Checked;
            bool trangThaiMoi = !dangKinhDoanh;
            string hanhDong = dangKinhDoanh ? "ngừng sử dụng" : "kích hoạt lại";
            string them = "";

            if (dangKinhDoanh)
            {
                int ton;
                int.TryParse(txtSoLuongTon.Text, out ton);
                if (ton > 0)
                    them = "\nLưu ý: mặt hàng còn tồn " + ton + ", sau khi ngừng sẽ không chọn được khi lập báo giá/đơn bán/phiếu nhập mới.";
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn " + hanhDong + " mặt hàng '" + ten + "' không?" + them,
                                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;

            try
            {
                DanhMucDb.RunSql("UPDATE HangHoa SET TrangThai = @TT WHERE MaHang = @Ma",
                                 new SqlParameter[] { new SqlParameter("@TT", trangThaiMoi), new SqlParameter("@Ma", ma) });
            }
            catch (SqlException ex)
            {
                BaoLoi("Không cập nhật được trạng thái:\n" + ex.Message);
                return;
            }

            MessageBox.Show("Đã " + hanhDong + " mặt hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            NapDanhSach();
            ResetValues();
            ChonDong(ma);
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();     // FormClosing hỏi lại nếu đang thêm/sửa dở dang
        }

        // ==================================================================
        // 6. CHẶN NHẬP SAI NGAY KHI GÕ
        // ==================================================================
        private void txtMaHang_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            bool hopLe = (e.KeyChar >= '0' && e.KeyChar <= '9') ||
                         (e.KeyChar >= 'a' && e.KeyChar <= 'z') ||
                         (e.KeyChar >= 'A' && e.KeyChar <= 'Z') || e.KeyChar == '_';
            if (!hopLe) e.Handled = true;
        }

        // Dùng chung cho txtGiaBan và txtMucTonToiThieu: chỉ nhận chữ số '0'-'9' và Backspace (ASCII 8)
        private void SoNguyen_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && (e.KeyChar < '0' || e.KeyChar > '9'))
                e.Handled = true;
        }

        // ==================================================================
        // 7. TRUY VẤN ĐẾM (có tham số)
        // ==================================================================
        private static int DemBanGhi(string sql, params SqlParameter[] prms)
        {
            DataTable t = DanhMucDb.GetDataToTable(sql, prms);
            return (t.Rows.Count == 0) ? 0 : Convert.ToInt32(t.Rows[0][0]);
        }
    }
}
