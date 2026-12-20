using QuanLyVanPhongPham.Class;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QuanLyVanPhongPham.Forms
{
    public partial class frmTrangChu : Form
    {

        public frmTrangChu(string tenDangNhap) : this()
        {
            lblNguoiDung.Text = tenDangNhap;
        }

        public frmTrangChu()
        {
            InitializeComponent();
        }

        private void frmTrangChu_Load(object sender, EventArgs e)
        {
            CapNhatThongTinPhien();
            mnuDangXuat.Click += mnuDangXuat_Click;
            lnkDangXuat.Click += mnuDangXuat_Click;

            if (FunctionsLy.MaTaiKhoan > 0)
            {
                if (string.IsNullOrWhiteSpace(lblNguoiDung.Text) || lblNguoiDung.Text == "bỏ trống")
                    lblNguoiDung.Text = FunctionsLy.TenDangNhap;

                ApDungPhanQuyenMenu();
            }
        }

        private void CapNhatThongTinPhien()
        {
            string tenHienThi = !string.IsNullOrWhiteSpace(FunctionsLy.HoTen)
                ? FunctionsLy.HoTen
                : (!string.IsNullOrWhiteSpace(FunctionsLy.TenDangNhap) ? FunctionsLy.TenDangNhap : "Người dùng");

            string tenDangNhap = !string.IsNullOrWhiteSpace(FunctionsLy.TenDangNhap)
                ? FunctionsLy.TenDangNhap
                : "admin";

            string maVaiTro = FunctionsLy.MaVaiTro ?? "";
            string tenVaiTro;
            switch (maVaiTro.Trim().ToUpper())
            {
                case "ADMIN":
                    tenVaiTro = "Quản trị viên (ADMIN)";
                    break;
                case "BANHANG":
                    tenVaiTro = "Nhân viên bán hàng (BANHANG)";
                    break;
                case "KHO":
                    tenVaiTro = "Nhân viên kho (KHO)";
                    break;
                case "KETOAN":
                    tenVaiTro = "Kế toán (KETOAN)";
                    break;
                default:
                    tenVaiTro = string.IsNullOrWhiteSpace(maVaiTro) ? "Chưa xác định" : maVaiTro;
                    break;
            }

            lblLoiChao.Text = $"Xin chào, {tenHienThi}";
            lblVaiTro.Text = $"Vai trò: {tenVaiTro}";
            lblPhienDangNhap.Text = $"Phiên: {DateTime.Now:dd/MM/yyyy - HH:mm}";
            lblNguoiDung.Text = tenDangNhap;
        }
        private void ApDungPhanQuyenMenu()
        {
            bool xemTaiKhoan = FunctionsLy.CoQuyen("QuanLyTaiKhoan", "TraCuu");
            mnuTaiKhoan.Visible = xemTaiKhoan;

            bool xemSanPham = FunctionsLy.CoQuyen("HangHoa", "TraCuu");
            bool xemKhachHang = FunctionsLy.CoQuyen("KhachHang", "TraCuu");
            bool xemNCC = FunctionsLy.CoQuyen("NhaCungCap", "TraCuu");
            mnuSanPham.Visible = xemSanPham;
            mnuKhachHang.Visible = xemKhachHang;
            mnuNhaCungCap.Visible = xemNCC;
            mnuDanhMuc.Visible = xemSanPham || xemKhachHang || xemNCC;

            bool xemBaoGia = FunctionsLy.CoQuyen("BaoGia", "TraCuu");
            bool xemDonBan = FunctionsLy.CoQuyen("DonBan", "TraCuu");
            bool xemPhieuNhap = FunctionsLy.CoQuyen("PhieuNhap", "TraCuu");
            bool xemTraHang = FunctionsLy.CoQuyen("PhieuTra", "TraCuu");
            mnuBaoGia.Visible = xemBaoGia;
            mnuDonBan.Visible = xemDonBan;
            mnuPhieuNhap.Visible = xemPhieuNhap;
            mnuTraHang.Visible = xemTraHang;
            mnuNghiepVu.Visible = xemBaoGia || xemDonBan || xemPhieuNhap || xemTraHang;

            bool xemBCDoanhThu = FunctionsLy.CoQuyen("BaoCaoDoanhThu", "Xem");
            bool xemBCTonKho = FunctionsLy.CoQuyen("BaoCaoTonKhoThap", "Xem");
            mnuBCDoanhThu.Visible = xemBCDoanhThu;
            mnuBCTonKho.Visible = xemBCTonKho;
            mnuBaoCao.Visible = xemBCDoanhThu || xemBCTonKho;

            // Ẩn/hiện các nút truy cập nhanh theo đúng quyền của tài khoản đang đăng nhập
            btnTaiKhoan.Visible = xemTaiKhoan;
            btnSanPham.Visible = xemSanPham;
            btnKhachHang.Visible = xemKhachHang;
            btnNhaCungCap.Visible = xemNCC;
            btnBaoGia.Visible = xemBaoGia;
            btnDonBan.Visible = xemDonBan;
            btnPhieuNhap.Visible = xemPhieuNhap;
            btnTraHang.Visible = xemTraHang;
            btnBCDoanhThu.Visible = xemBCDoanhThu;
            btnBCTonKho.Visible = xemBCTonKho;
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            if (FunctionsLy.MaTaiKhoan == 0)
            {
                this.Close();
                return;
            }

            if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                FunctionsLy.DangXuat();
                this.Close();
            }
        }

        private ToolStripItem mucDuocChon;

        private void MoForm(Form formCon, ToolStripMenuItem mucHienTai)
        {
            mucDuocChon = null;
            if (HienForm(formCon, this, mucHienTai) != DialogResult.OK)
                return;

            ToolStripItem dich = mucDuocChon;
            mucDuocChon = null;
            if (dich != null && dich != mnuTrangChu)
                BeginInvoke(new Action(dich.PerformClick));
        }

        private DialogResult HienForm(Form form, Form chuSoHuu, ToolStripMenuItem mucHienTai)
        {
            using (form)
            {
                MenuStrip menu = form.MainMenuStrip;
                if (menu == null)
                {
                    MessageBox.Show("Hãy đặt thuộc tính MainMenuStrip cho " + form.Name + ".");
                    return DialogResult.Cancel;
                }

                GanMenu(form, menu.Items, mucHienTai);
                return form.ShowDialog(chuSoHuu);
            }
        }

        private void GanMenu(Form form, ToolStripItemCollection cacMuc, ToolStripMenuItem mucHienTai)
        {
            foreach (ToolStripItem muc in cacMuc)
            {
                if (muc.Name == "mnuPhien")
                {
                    muc.Text = "Phiên: " + lblNguoiDung.Text;
                    continue;
                }

                ToolStripMenuItem mucCon = muc as ToolStripMenuItem;
                if (mucCon == null)
                    continue;

                ToolStripItem[] timThay = mnuChinh.Items.Find(muc.Name, true);
                ToolStripItem mucGoc = timThay.Length == 0 ? null : timThay[0];
                if (mucGoc != null)
                {
                    mucCon.Available = mucCon.Available && mucGoc.Available;
                    mucCon.Enabled = mucCon.Enabled && mucGoc.Enabled && mucGoc != mucHienTai;
                }

                if (mucCon.HasDropDownItems)
                    GanMenu(form, mucCon.DropDownItems, mucHienTai);
                else if (mucGoc != null)
                    mucCon.Click += (sender, e) =>
                    {
                        if (!mucGoc.Enabled || !mucGoc.Available)
                            return;
                        if (mucGoc == mnuThoat)
                            mnuThoat.PerformClick();
                        else
                        {
                            mucDuocChon = mucGoc;
                            form.DialogResult = DialogResult.OK;
                        }
                    };
            }
        }

        private void mnuTrangChu_Click(object sender, EventArgs e)
        {

        }
        private void mnuSanPham_Click(object sender, EventArgs e)
        {
            MoForm(new frmSanPham(), mnuSanPham);
        }

        private void mnuTaiKhoan_Click(object sender, EventArgs e)
        {
            MoForm(new frmQuanLyTaiKhoan(), mnuTaiKhoan);
        }

        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            MoForm(new frmKhachHang(), mnuKhachHang);
        }

        private void mnuNhaCungCap_Click(object sender, EventArgs e)
        {
            MoForm(new frmNhaCungCap(), mnuNhaCungCap);
        }

        private void mnuBaoGia_Click(object sender, EventArgs e)
        {
            MoForm(new frmBaoGia(), mnuBaoGia);
        }

        private void mnuDonBan_Click(object sender, EventArgs e)
        {
            MoForm(new frmDonBan(), mnuDonBan);
        }

        private void mnuPhieuNhap_Click(object sender, EventArgs e)
        {
            MoForm(new frmPhieuNhap(), mnuPhieuNhap);
        }

        private void mnuTraHang_Click(object sender, EventArgs e)
        {
            MoForm(new frmTraHang(), mnuTraHang);
        }

        private void mnuBCDoanhThu_Click(object sender, EventArgs e)
        {
            MoForm(new frmBaoCaoDoanhThu(), mnuBCDoanhThu);
        }

        private void mnuBCTonKho_Click(object sender, EventArgs e)
        {
            MoForm(new frmBaoCaoTonKho(), mnuBCTonKho);
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn thoát phần mềm?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                Application.Exit();
        }
    }
}
