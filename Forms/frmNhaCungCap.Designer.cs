namespace QuanLyVanPhongPham.Forms
{
    partial class frmNhaCungCap
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.flpPhien = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTaiKhoan = new System.Windows.Forms.Label();
            this.lblNguoiDung = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lnkDangXuat = new System.Windows.Forms.LinkLabel();
            this.mnuChinh = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTrangChu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTaiKhoan = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSanPham = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuKhachHang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNhaCungCap = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuNghiepVu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaoGia = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuDonBan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuPhieuNhap = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTraHang = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBaoCao = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBCDoanhThu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuBCTonKho = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.flpPhien.SuspendLayout();
            this.mnuChinh.SuspendLayout();
            this.SuspendLayout();
            // 
            // flpPhien
            // 
            this.flpPhien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.flpPhien.AutoSize = true;
            this.flpPhien.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpPhien.Controls.Add(this.lblTaiKhoan);
            this.flpPhien.Controls.Add(this.lblNguoiDung);
            this.flpPhien.Controls.Add(this.label2);
            this.flpPhien.Controls.Add(this.lnkDangXuat);
            this.flpPhien.Location = new System.Drawing.Point(795, 6);
            this.flpPhien.Name = "flpPhien";
            this.flpPhien.Size = new System.Drawing.Size(193, 13);
            this.flpPhien.TabIndex = 5;
            this.flpPhien.WrapContents = false;
            // 
            // lblTaiKhoan
            // 
            this.lblTaiKhoan.AutoSize = true;
            this.lblTaiKhoan.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblTaiKhoan.Location = new System.Drawing.Point(3, 0);
            this.lblTaiKhoan.Name = "lblTaiKhoan";
            this.lblTaiKhoan.Size = new System.Drawing.Size(58, 13);
            this.lblTaiKhoan.TabIndex = 1;
            this.lblTaiKhoan.Text = "Tài khoản:";
            // 
            // lblNguoiDung
            // 
            this.lblNguoiDung.AutoSize = true;
            this.lblNguoiDung.Location = new System.Drawing.Point(67, 0);
            this.lblNguoiDung.Name = "lblNguoiDung";
            this.lblNguoiDung.Size = new System.Drawing.Size(46, 13);
            this.lblNguoiDung.TabIndex = 7;
            this.lblNguoiDung.Text = "bỏ trống";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(119, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(9, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "|";
            // 
            // lnkDangXuat
            // 
            this.lnkDangXuat.AutoSize = true;
            this.lnkDangXuat.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
            this.lnkDangXuat.Location = new System.Drawing.Point(134, 0);
            this.lnkDangXuat.Name = "lnkDangXuat";
            this.lnkDangXuat.Size = new System.Drawing.Size(56, 13);
            this.lnkDangXuat.TabIndex = 4;
            this.lnkDangXuat.TabStop = true;
            this.lnkDangXuat.Text = "Đăng xuất";
            // 
            // mnuChinh
            // 
            this.mnuChinh.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.mnuChinh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHeThong,
            this.mnuDanhMuc,
            this.mnuNghiepVu,
            this.mnuBaoCao,
            this.mnuThoat});
            this.mnuChinh.Location = new System.Drawing.Point(0, 0);
            this.mnuChinh.Name = "mnuChinh";
            this.mnuChinh.Padding = new System.Windows.Forms.Padding(4, 1, 0, 1);
            this.mnuChinh.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.mnuChinh.Size = new System.Drawing.Size(1000, 24);
            this.mnuChinh.TabIndex = 4;
            this.mnuChinh.Text = "menuStrip1";
            // 
            // mnuHeThong
            // 
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTrangChu,
            this.mnuTaiKhoan,
            this.toolStripSeparator1,
            this.mnuDangXuat});
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Size = new System.Drawing.Size(69, 22);
            this.mnuHeThong.Text = "Hệ thống";
            // 
            // mnuTrangChu
            // 
            this.mnuTrangChu.Name = "mnuTrangChu";
            this.mnuTrangChu.Size = new System.Drawing.Size(167, 22);
            this.mnuTrangChu.Text = "Trang chủ";
            // 
            // mnuTaiKhoan
            // 
            this.mnuTaiKhoan.Name = "mnuTaiKhoan";
            this.mnuTaiKhoan.Size = new System.Drawing.Size(167, 22);
            this.mnuTaiKhoan.Text = "Quản lý tài khoản";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(164, 6);
            // 
            // mnuDangXuat
            // 
            this.mnuDangXuat.Name = "mnuDangXuat";
            this.mnuDangXuat.Size = new System.Drawing.Size(167, 22);
            this.mnuDangXuat.Text = "Đăng xuất";
            // 
            // mnuDanhMuc
            // 
            this.mnuDanhMuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSanPham,
            this.mnuKhachHang,
            this.mnuNhaCungCap});
            this.mnuDanhMuc.Name = "mnuDanhMuc";
            this.mnuDanhMuc.Size = new System.Drawing.Size(74, 22);
            this.mnuDanhMuc.Text = "Danh mục";
            // 
            // mnuSanPham
            // 
            this.mnuSanPham.Name = "mnuSanPham";
            this.mnuSanPham.Size = new System.Drawing.Size(165, 22);
            this.mnuSanPham.Text = "Văn phòng phẩm";
            // 
            // mnuKhachHang
            // 
            this.mnuKhachHang.Name = "mnuKhachHang";
            this.mnuKhachHang.Size = new System.Drawing.Size(165, 22);
            this.mnuKhachHang.Text = "Khách hàng";
            // 
            // mnuNhaCungCap
            // 
            this.mnuNhaCungCap.Name = "mnuNhaCungCap";
            this.mnuNhaCungCap.Size = new System.Drawing.Size(165, 22);
            this.mnuNhaCungCap.Text = "Nhà cung cấp";
            // 
            // mnuNghiepVu
            // 
            this.mnuNghiepVu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuBaoGia,
            this.mnuDonBan,
            this.mnuPhieuNhap,
            this.mnuTraHang});
            this.mnuNghiepVu.Name = "mnuNghiepVu";
            this.mnuNghiepVu.Size = new System.Drawing.Size(74, 22);
            this.mnuNghiepVu.Text = "Nghiệp vụ";
            // 
            // mnuBaoGia
            // 
            this.mnuBaoGia.Name = "mnuBaoGia";
            this.mnuBaoGia.Size = new System.Drawing.Size(178, 22);
            this.mnuBaoGia.Text = "Báo giá và đặt hàng";
            // 
            // mnuDonBan
            // 
            this.mnuDonBan.Name = "mnuDonBan";
            this.mnuDonBan.Size = new System.Drawing.Size(178, 22);
            this.mnuDonBan.Text = "Đơn bán";
            // 
            // mnuPhieuNhap
            // 
            this.mnuPhieuNhap.Name = "mnuPhieuNhap";
            this.mnuPhieuNhap.Size = new System.Drawing.Size(178, 22);
            this.mnuPhieuNhap.Text = "Phiếu nhập kho";
            // 
            // mnuTraHang
            // 
            this.mnuTraHang.Name = "mnuTraHang";
            this.mnuTraHang.Size = new System.Drawing.Size(178, 22);
            this.mnuTraHang.Text = "Phiếu trả hàng";
            // 
            // mnuBaoCao
            // 
            this.mnuBaoCao.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuBCDoanhThu,
            this.mnuBCTonKho});
            this.mnuBaoCao.Name = "mnuBaoCao";
            this.mnuBaoCao.Size = new System.Drawing.Size(61, 22);
            this.mnuBaoCao.Text = "Báo cáo";
            // 
            // mnuBCDoanhThu
            // 
            this.mnuBCDoanhThu.Name = "mnuBCDoanhThu";
            this.mnuBCDoanhThu.Size = new System.Drawing.Size(250, 22);
            this.mnuBCDoanhThu.Text = "Doanh thu và mặt hàng bán chạy";
            // 
            // mnuBCTonKho
            // 
            this.mnuBCTonKho.Name = "mnuBCTonKho";
            this.mnuBCTonKho.Size = new System.Drawing.Size(250, 22);
            this.mnuBCTonKho.Text = "Trạng thái đơn và hàng tồn";
            // 
            // mnuThoat
            // 
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Size = new System.Drawing.Size(50, 22);
            this.mnuThoat.Text = "Thoát";
            // 
            this.lblTieuDe = new System.Windows.Forms.Label(); this.lblMaNCC = new System.Windows.Forms.Label(); this.lblTenNCC = new System.Windows.Forms.Label(); this.lblDiaChi = new System.Windows.Forms.Label(); this.lblDienThoai = new System.Windows.Forms.Label();
            this.txtMaNCC = new System.Windows.Forms.TextBox(); this.txtTenNCC = new System.Windows.Forms.TextBox(); this.txtDiaChi = new System.Windows.Forms.TextBox(); this.txtDienThoai = new System.Windows.Forms.TextBox(); this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.chkTrangThai = new System.Windows.Forms.CheckBox(); this.btnThem = new System.Windows.Forms.Button(); this.btnSua = new System.Windows.Forms.Button(); this.btnXoa = new System.Windows.Forms.Button(); this.btnLamMoi = new System.Windows.Forms.Button(); this.btnTimKiem = new System.Windows.Forms.Button(); this.dgvNhaCungCap = new System.Windows.Forms.DataGridView();
            this.lblTieuDe.Text = "QUẢN LÝ NHÀ CUNG CẤP"; this.lblTieuDe.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold); this.lblTieuDe.ForeColor = System.Drawing.Color.MidnightBlue; this.lblTieuDe.AutoSize = true; this.lblTieuDe.Location = new System.Drawing.Point(20, 42);
            this.lblMaNCC.Text = "Mã nhà cung cấp"; this.lblMaNCC.AutoSize = true; this.lblMaNCC.Location = new System.Drawing.Point(25, 91); this.lblTenNCC.Text = "Tên nhà cung cấp"; this.lblTenNCC.AutoSize = true; this.lblTenNCC.Location = new System.Drawing.Point(25, 131); this.lblDiaChi.Text = "Địa chỉ"; this.lblDiaChi.AutoSize = true; this.lblDiaChi.Location = new System.Drawing.Point(500, 91); this.lblDienThoai.Text = "Điện thoại"; this.lblDienThoai.AutoSize = true; this.lblDienThoai.Location = new System.Drawing.Point(500, 131);
            this.txtMaNCC.Location = new System.Drawing.Point(160, 88); this.txtMaNCC.Size = new System.Drawing.Size(280, 23); this.txtTenNCC.Location = new System.Drawing.Point(160, 128); this.txtTenNCC.Size = new System.Drawing.Size(280, 23); this.txtDiaChi.Location = new System.Drawing.Point(630, 88); this.txtDiaChi.Size = new System.Drawing.Size(320, 23); this.txtDienThoai.Location = new System.Drawing.Point(630, 128); this.txtDienThoai.Size = new System.Drawing.Size(220, 23);
            this.chkTrangThai.Text = "Đang hoạt động"; this.chkTrangThai.Checked = true; this.chkTrangThai.Location = new System.Drawing.Point(160, 165); this.chkTrangThai.AutoSize = true;
            this.btnThem.Text = "Thêm"; this.btnThem.Location = new System.Drawing.Point(25, 205); this.btnThem.Size = new System.Drawing.Size(95, 30); this.btnSua.Text = "Sửa"; this.btnSua.Location = new System.Drawing.Point(135, 205); this.btnSua.Size = new System.Drawing.Size(95, 30); this.btnXoa.Text = "Xóa"; this.btnXoa.Location = new System.Drawing.Point(245, 205); this.btnXoa.Size = new System.Drawing.Size(95, 30); this.btnLamMoi.Text = "Làm mới"; this.btnLamMoi.Location = new System.Drawing.Point(355, 205); this.btnLamMoi.Size = new System.Drawing.Size(100, 30);
            this.txtTimKiem.Location = new System.Drawing.Point(620, 210); this.txtTimKiem.Size = new System.Drawing.Size(220, 23); this.btnTimKiem.Text = "Tìm kiếm"; this.btnTimKiem.Location = new System.Drawing.Point(850, 205); this.btnTimKiem.Size = new System.Drawing.Size(100, 30);
            this.dgvNhaCungCap.Location = new System.Drawing.Point(25, 255); this.dgvNhaCungCap.Size = new System.Drawing.Size(925, 330); this.dgvNhaCungCap.ReadOnly = true; this.dgvNhaCungCap.AllowUserToAddRows = false; this.dgvNhaCungCap.AllowUserToDeleteRows = false; this.dgvNhaCungCap.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill; this.dgvNhaCungCap.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect; this.dgvNhaCungCap.MultiSelect = false; this.dgvNhaCungCap.BackgroundColor = System.Drawing.Color.White;
            this.Controls.Add(this.lblTieuDe); this.Controls.Add(this.lblMaNCC); this.Controls.Add(this.lblTenNCC); this.Controls.Add(this.lblDiaChi); this.Controls.Add(this.lblDienThoai); this.Controls.Add(this.txtMaNCC); this.Controls.Add(this.txtTenNCC); this.Controls.Add(this.txtDiaChi); this.Controls.Add(this.txtDienThoai); this.Controls.Add(this.chkTrangThai); this.Controls.Add(this.btnThem); this.Controls.Add(this.btnSua); this.Controls.Add(this.btnXoa); this.Controls.Add(this.btnLamMoi); this.Controls.Add(this.txtTimKiem); this.Controls.Add(this.btnTimKiem); this.Controls.Add(this.dgvNhaCungCap);
            // frmNhaCungCap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 650);
            this.Controls.Add(this.flpPhien);
            this.Controls.Add(this.mnuChinh);
            this.MainMenuStrip = this.mnuChinh;
            this.Name = "frmNhaCungCap";
            this.Text = "frmNhaCungCap";
            this.flpPhien.ResumeLayout(false);
            this.flpPhien.PerformLayout();
            this.mnuChinh.ResumeLayout(false);
            this.mnuChinh.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flpPhien;
        private System.Windows.Forms.Label lblTaiKhoan;
        private System.Windows.Forms.Label lblNguoiDung;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.LinkLabel lnkDangXuat;
        private System.Windows.Forms.MenuStrip mnuChinh;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuTrangChu;
        private System.Windows.Forms.ToolStripMenuItem mnuTaiKhoan;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuDangXuat;
        private System.Windows.Forms.ToolStripMenuItem mnuDanhMuc;
        private System.Windows.Forms.ToolStripMenuItem mnuSanPham;
        private System.Windows.Forms.ToolStripMenuItem mnuKhachHang;
        private System.Windows.Forms.ToolStripMenuItem mnuNhaCungCap;
        private System.Windows.Forms.ToolStripMenuItem mnuNghiepVu;
        private System.Windows.Forms.ToolStripMenuItem mnuBaoGia;
        private System.Windows.Forms.ToolStripMenuItem mnuDonBan;
        private System.Windows.Forms.ToolStripMenuItem mnuPhieuNhap;
        private System.Windows.Forms.ToolStripMenuItem mnuTraHang;
        private System.Windows.Forms.ToolStripMenuItem mnuBaoCao;
        private System.Windows.Forms.ToolStripMenuItem mnuBCDoanhThu;
        private System.Windows.Forms.ToolStripMenuItem mnuBCTonKho;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.Label lblTieuDe, lblMaNCC, lblTenNCC, lblDiaChi, lblDienThoai;
        private System.Windows.Forms.TextBox txtMaNCC, txtTenNCC, txtDiaChi, txtDienThoai, txtTimKiem;
        private System.Windows.Forms.CheckBox chkTrangThai;
        private System.Windows.Forms.Button btnThem, btnSua, btnXoa, btnLamMoi, btnTimKiem;
        private System.Windows.Forms.DataGridView dgvNhaCungCap;
    }
}
