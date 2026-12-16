using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using QuanLyVanPhongPham.Class;
using QuanLyVanPhongPham.Forms;

namespace QuanLyVanPhongPham
{
    /// <summary>
    /// Form quản lý loại hàng (bảng LoaiHang).
    /// Người phụ trách: Quốc Tùng.
    /// Quy tắc áp dụng: QT12 (đã phát sinh giao dịch thì ngừng sử dụng thay vì xóa), QT13 (kiểm tra quyền ngay trong mã xử lý).
    /// </summary>
    public partial class frmLoaiHang : Form
    {
        // ------------------------------------------------------------------
        // Trạng thái nhập liệu của form: Xem (chỉ đọc) / ThemMoi / Sua
        // ------------------------------------------------------------------
        private enum CheDoNhap { Xem, ThemMoi, Sua }
        private CheDoNhap cheDo = CheDoNhap.Xem;

        private bool dangNapDuLieu = false;   // chặn sự kiện SelectionChanged khi đang gán DataSource
        private bool chiTraCuu = false;       // true khi vai trò chỉ được tra cứu (Kế toán, Nhân viên bán hàng)

        // Vai trò được phép thêm/sửa/xóa/ngừng (theo ma trận phân quyền mục 2.1.2)
        private static readonly string[] QuyenQuanLy = { "ADMIN", "KHO" };

        public frmLoaiHang()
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
        private void mnuSanPham_Click(object sender, EventArgs e) { this.Close(); }   // quay về frmSanPham

        private void mnuTrangChu_Click(object sender, EventArgs e)
        {
            if (this.Owner is frmTrangChu)
                return;
            if (cheDo != CheDoNhap.Xem)
            {
                CanhBao("Vui lòng Lưu hoặc Bỏ qua thao tác đang nhập trước khi về Trang chủ!");
                return;
            }
            Form chuSoHuu = this.Owner;
            this.Close();
            if (chuSoHuu is frmSanPham)
                chuSoHuu.Close();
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
        private void frmLoaiHang_Load(object sender, EventArgs e)
        {
            // Lỗi trong sự kiện Load (sai chuỗi kết nối, thiếu bảng, thiếu cột...) rất dễ bị nuốt khiến form trống,
            // nên bắt lại và hiện nguyên nhân thật.
            try
            {
                if (!FunctionsQTung.YeuCauQuyen("mở Quản lý loại hàng", "ADMIN", "KHO", "BANHANG", "KETOAN"))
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
                MessageBox.Show("Không khởi tạo được frmLoaiHang:\n" + ex.Message +
                    "\n\nKiểm tra: chuỗi kết nối trong App.config, tên bảng/cột và dữ liệu mẫu.",
                    "Lỗi khởi tạo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KhoiTaoForm()
        {
            // Mọi vai trò đều được mở form; chỉ ADMIN/KHO được thao tác ghi dữ liệu
            chiTraCuu = !FunctionsQTung.CoQuyen(QuyenQuanLy);

            cboLocTrangThai.SelectedIndex = 0;
            dgvLoaiHang.AutoGenerateColumns = true;
            NapDanhSach();
            ResetValues();

            if (chiTraCuu)
                this.Text += " (chỉ tra cứu)";
        }

        private void frmLoaiHang_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Bảo vệ thao tác đang dở dang khi bấm nút X của cửa sổ
            if (cheDo != CheDoNhap.Xem)
            {
                DialogResult kq = MessageBox.Show(
                    "Bạn đang thêm/sửa loại hàng dở dang. Thoát và bỏ các thay đổi chưa lưu?",
                    "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (kq == DialogResult.No) e.Cancel = true;
            }
        }

        // ==================================================================
        // 2. HÀM HỖ TRỢ GIAO DIỆN
        // ==================================================================

        /// <summary>Đưa ô nhập liệu và nút bấm về trạng thái ban đầu (giống ResetValues() trong giáo trình).</summary>
        private void ResetValues()
        {
            cheDo = CheDoNhap.Xem;
            txtMaLoai.Clear();
            txtTenLoai.Clear();
            chkDangSuDung.Checked = false;
            CapNhatNut();
        }

        /// <summary>Khóa/mở ô nhập và nút theo chế độ hiện tại và quyền của người dùng.</summary>
        private void CapNhatNut()
        {
            bool dangNhap = (cheDo != CheDoNhap.Xem);
            bool coBanGhi = !dangNhap && txtMaLoai.Text.Trim() != "";

            txtMaLoai.ReadOnly = (cheDo != CheDoNhap.ThemMoi);   // Sửa: khóa ô Mã
            txtTenLoai.ReadOnly = !dangNhap;

            btnThem.Enabled = !chiTraCuu && !dangNhap;
            btnSua.Enabled = !chiTraCuu && coBanGhi;
            btnXoa.Enabled = !chiTraCuu && coBanGhi;
            btnNgungKichHoat.Enabled = !chiTraCuu && coBanGhi;
            btnLuu.Enabled = !chiTraCuu && dangNhap;
            btnBoQua.Enabled = !chiTraCuu && dangNhap;

            // Đang thêm/sửa thì không cho tìm kiếm hoặc đổi dòng trên lưới để tránh thao tác sai
            btnTimKiem.Enabled = !dangNhap;
            btnHienThiToanBo.Enabled = !dangNhap;
            dgvLoaiHang.Enabled = !dangNhap;
        }

        private static string EscapeLike(string s)
        {
            // Escape ký tự đặc biệt của LIKE để người dùng gõ % _ [ vẫn tìm đúng
            return s.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
        }

        private static bool ThongBaoLoi(string noiDung, string tieuDe = "Lỗi")
        {
            MessageBox.Show(noiDung, tieuDe, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        private static void CanhBao(string noiDung)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>QT13: kiểm tra quyền ngay trong mã xử lý, không chỉ dựa vào việc khóa nút.</summary>
        private bool KiemTraQuyen()
        {
            return FunctionsQTung.YeuCauQuyen("quản lý loại hàng", QuyenQuanLy);
        }

        // ==================================================================
        // 3. NẠP DỮ LIỆU, TÌM KIẾM VÀ LỌC
        // ==================================================================
        private void NapDanhSach()
        {
            string tuKhoa = txtTuKhoa.Text.Trim();

            // Kỹ thuật WHERE 1 = 1 để ghép linh hoạt nhiều điều kiện; dùng tham số @TuKhoa thay cho cộng chuỗi
            string sql = "SELECT MaLoai, TenLoai, TrangThai, " +
                         "CASE WHEN TrangThai = 1 THEN N'Đang sử dụng' ELSE N'Ngừng sử dụng' END AS TenTrangThai " +
                         "FROM LoaiHang WHERE 1 = 1";
            List<SqlParameter> prms = new List<SqlParameter>();

            if (tuKhoa != "")
            {
                sql += " AND (MaLoai LIKE @TuKhoa OR TenLoai LIKE @TuKhoa)";
                prms.Add(new SqlParameter("@TuKhoa", "%" + EscapeLike(tuKhoa) + "%"));
            }
            if (cboLocTrangThai.SelectedIndex == 1) sql += " AND TrangThai = 1";
            else if (cboLocTrangThai.SelectedIndex == 2) sql += " AND TrangThai = 0";
            sql += " ORDER BY MaLoai";

            DataTable tbl = DanhMucDb.GetDataToTable(sql, prms.ToArray());

            dangNapDuLieu = true;
            dgvLoaiHang.DataSource = tbl;
            dgvLoaiHang.Columns["MaLoai"].HeaderText = "Mã loại";
            dgvLoaiHang.Columns["TenLoai"].HeaderText = "Tên loại";
            dgvLoaiHang.Columns["TenTrangThai"].HeaderText = "Trạng thái";
            dgvLoaiHang.Columns["TrangThai"].Visible = false;        // cột bit chỉ dùng để xử lý, không hiển thị
            dgvLoaiHang.ClearSelection();
            dgvLoaiHang.CurrentCell = null;
            dangNapDuLieu = false;
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            NapDanhSach();
            ResetValues();
            if (dgvLoaiHang.Rows.Count == 0)
                MessageBox.Show("Không tìm thấy loại hàng nào phù hợp điều kiện!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnHienThiToanBo_Click(object sender, EventArgs e)
        {
            txtTuKhoa.Clear();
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

        private void dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dangNapDuLieu || cheDo != CheDoNhap.Xem) return;
            if (dgvLoaiHang.CurrentRow == null || dgvLoaiHang.CurrentRow.Index < 0) return;

            DataGridViewRow r = dgvLoaiHang.CurrentRow;
            txtMaLoai.Text = Convert.ToString(r.Cells["MaLoai"].Value);
            txtTenLoai.Text = Convert.ToString(r.Cells["TenLoai"].Value);
            chkDangSuDung.Checked = Convert.ToBoolean(r.Cells["TrangThai"].Value);
            CapNhatNut();
        }

        /// <summary>Sau khi lưu, nạp lại lưới và chọn đúng dòng vừa thêm/sửa.</summary>
        private void ChonDong(string ma)
        {
            foreach (DataGridViewRow r in dgvLoaiHang.Rows)
            {
                if (string.Equals(Convert.ToString(r.Cells["MaLoai"].Value), ma, StringComparison.OrdinalIgnoreCase))
                {
                    dgvLoaiHang.CurrentCell = r.Cells["MaLoai"];
                    r.Selected = true;
                    break;
                }
            }
        }

        // ==================================================================
        // 4. CÁC NÚT THAO TÁC
        // ==================================================================
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;

            dgvLoaiHang.ClearSelection();
            txtMaLoai.Clear();
            txtTenLoai.Clear();
            chkDangSuDung.Checked = true;      // bản ghi mới mặc định "Đang sử dụng"
            cheDo = CheDoNhap.ThemMoi;
            CapNhatNut();
            txtMaLoai.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;
            if (txtMaLoai.Text.Trim() == "")
            {
                CanhBao("Vui lòng chọn loại hàng cần sửa trên lưới!");
                return;
            }
            cheDo = CheDoNhap.Sua;            // ô Mã bị khóa vì là khóa chính
            CapNhatNut();
            txtTenLoai.Focus();
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;

            ResetValues();
            dgvLoaiHang.ClearSelection();
            dgvLoaiHang.CurrentCell = null;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;
            if (cheDo == CheDoNhap.Xem) return;

            string ma = txtMaLoai.Text.Trim().ToUpper();
            string ten = txtTenLoai.Text.Trim();

            // ---- Kiểm tra dữ liệu đầu vào (Warning) ----
            if (ma == "")
            {
                CanhBao("Vui lòng nhập mã loại!");
                txtMaLoai.Focus();
                return;
            }
            if (!Regex.IsMatch(ma, "^[A-Z0-9_]+$"))
            {
                CanhBao("Mã loại chỉ gồm chữ cái không dấu, chữ số hoặc dấu gạch dưới, không chứa khoảng trắng!");
                txtMaLoai.Focus();
                return;
            }
            if (ten == "")
            {
                CanhBao("Vui lòng nhập tên loại!");
                txtTenLoai.Focus();
                return;
            }

            try
            {
                // ---- Kiểm tra trùng mã (chỉ khi thêm mới) ----
                if (cheDo == CheDoNhap.ThemMoi && DemBanGhi("SELECT COUNT(*) FROM LoaiHang WHERE MaLoai = @Ma",
                                                            new SqlParameter("@Ma", ma)) > 0)
                {
                    ThongBaoLoi("Mã loại hàng '" + ma + "' đã tồn tại! Vui lòng nhập mã khác.", "Trùng mã");
                    txtMaLoai.Focus();
                    txtMaLoai.SelectAll();
                    return;
                }

                // ---- Kiểm tra trùng tên với bản ghi khác ----
                if (DemBanGhi("SELECT COUNT(*) FROM LoaiHang WHERE TenLoai = @Ten AND MaLoai <> @Ma",
                              new SqlParameter("@Ten", ten), new SqlParameter("@Ma", ma)) > 0)
                {
                    ThongBaoLoi("Tên loại hàng '" + ten + "' đã có trong danh mục!", "Trùng tên");
                    txtTenLoai.Focus();
                    return;
                }

                if (cheDo == CheDoNhap.ThemMoi)
                {
                    DanhMucDb.RunSql("INSERT INTO LoaiHang(MaLoai, TenLoai, TrangThai) VALUES(@Ma, @Ten, 1)",
                                     new SqlParameter[] { new SqlParameter("@Ma", ma), new SqlParameter("@Ten", ten) });
                }
                else
                {
                    DanhMucDb.RunSql("UPDATE LoaiHang SET TenLoai = @Ten WHERE MaLoai = @Ma",
                                     new SqlParameter[] { new SqlParameter("@Ten", ten), new SqlParameter("@Ma", ma) });
                }
            }
            catch (SqlException ex)
            {
                // 2627/2601: vi phạm PRIMARY KEY / UNIQUE (hai người dùng cùng lưu một mã)
                if (ex.Number == 2627 || ex.Number == 2601)
                    ThongBaoLoi("Mã loại hàng '" + ma + "' đã tồn tại!", "Trùng mã");
                else
                    ThongBaoLoi("Không lưu được dữ liệu:\n" + ex.Message);
                return;
            }

            MessageBox.Show("Lưu loại hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            NapDanhSach();
            ResetValues();
            ChonDong(ma);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;
            string ma = txtMaLoai.Text.Trim();
            string ten = txtTenLoai.Text.Trim();
            if (ma == "")
            {
                CanhBao("Vui lòng chọn loại hàng cần xóa trên lưới!");
                return;
            }

            // QT12: đã gắn với hàng hóa thì chặn xóa, hướng dẫn dùng Ngừng / Kích hoạt
            int soHang;
            try
            {
                soHang = DemBanGhi("SELECT COUNT(*) FROM HangHoa WHERE MaLoai = @Ma", new SqlParameter("@Ma", ma));
            }
            catch (SqlException ex)
            {
                ThongBaoLoi("Không kiểm tra được dữ liệu liên quan:\n" + ex.Message);
                return;
            }
            if (soHang > 0)
            {
                MessageBox.Show(
                    "Không thể xóa loại hàng '" + ten + "' vì đang được dùng bởi " + soHang + " mặt hàng.\n" +
                    "Hãy dùng nút \"Ngừng / Kích hoạt\" để ngừng sử dụng, dữ liệu lịch sử vẫn được giữ nguyên.",
                    "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa loại hàng '" + ten + "' không?", "Xác nhận xóa",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;

            try
            {
                DanhMucDb.RunSql("DELETE FROM LoaiHang WHERE MaLoai = @Ma",
                                 new SqlParameter[] { new SqlParameter("@Ma", ma) });
            }
            catch (SqlException ex)
            {
                // 547: vi phạm khóa ngoại (lớp bảo vệ thứ hai nếu có tham chiếu mà bước đếm bỏ sót)
                if (ex.Number == 547)
                    MessageBox.Show("Không thể xóa vì dữ liệu đã được sử dụng ở nơi khác. Hãy dùng \"Ngừng / Kích hoạt\".",
                                    "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    ThongBaoLoi("Không xóa được:\n" + ex.Message);
                return;
            }

            MessageBox.Show("Đã xóa loại hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            NapDanhSach();
            ResetValues();
        }

        private void btnNgungKichHoat_Click(object sender, EventArgs e)
        {
            if (!KiemTraQuyen()) return;
            string ma = txtMaLoai.Text.Trim();
            string ten = txtTenLoai.Text.Trim();
            if (ma == "")
            {
                CanhBao("Vui lòng chọn loại hàng trên lưới!");
                return;
            }

            bool dangSuDung = chkDangSuDung.Checked;
            bool trangThaiMoi = !dangSuDung;
            string hanhDong = dangSuDung ? "ngừng sử dụng" : "kích hoạt lại";

            try
            {
                string canhBaoThem = "";
                if (dangSuDung)
                {
                    int dangKinhDoanh = DemBanGhi("SELECT COUNT(*) FROM HangHoa WHERE MaLoai = @Ma AND TrangThai = 1",
                                                  new SqlParameter("@Ma", ma));
                    if (dangKinhDoanh > 0)
                        canhBaoThem = "\nLưu ý: hiện còn " + dangKinhDoanh + " mặt hàng đang kinh doanh thuộc loại hàng này (vẫn giữ nguyên, chỉ không chọn được cho hàng mới).";
                }

                if (MessageBox.Show("Bạn có chắc chắn muốn " + hanhDong + " loại hàng '" + ten + "' không?" + canhBaoThem,
                                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;

                DanhMucDb.RunSql("UPDATE LoaiHang SET TrangThai = @TT WHERE MaLoai = @Ma",
                                 new SqlParameter[] { new SqlParameter("@TT", trangThaiMoi), new SqlParameter("@Ma", ma) });
            }
            catch (SqlException ex)
            {
                ThongBaoLoi("Không cập nhật được trạng thái:\n" + ex.Message);
                return;
            }

            MessageBox.Show("Đã " + hanhDong + " loại hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            NapDanhSach();
            ResetValues();
            ChonDong(ma);
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();     // FormClosing sẽ hỏi lại nếu đang thêm/sửa dở dang
        }

        // ==================================================================
        // 5. CHẶN NHẬP SAI NGAY KHI GÕ
        // ==================================================================
        private void txtMa_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho nhập chữ cái không dấu, chữ số, '_' và phím điều khiển (Backspace...)
            if (char.IsControl(e.KeyChar)) return;
            bool hopLe = (e.KeyChar >= '0' && e.KeyChar <= '9') ||
                         (e.KeyChar >= 'a' && e.KeyChar <= 'z') ||
                         (e.KeyChar >= 'A' && e.KeyChar <= 'Z') || e.KeyChar == '_';
            if (!hopLe) e.Handled = true;
        }

        // ==================================================================
        // 6. TRUY VẤN ĐẾM (có tham số)
        // ==================================================================
        private static int DemBanGhi(string sql, params SqlParameter[] prms)
        {
            DataTable t = DanhMucDb.GetDataToTable(sql, prms);
            return (t.Rows.Count == 0) ? 0 : Convert.ToInt32(t.Rows[0][0]);
        }
    }
}
