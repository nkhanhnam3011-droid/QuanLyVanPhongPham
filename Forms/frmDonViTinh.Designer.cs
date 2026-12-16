namespace QuanLyVanPhongPham
{
    partial class frmDonViTinh
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.flpPhien = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTaiKhoan = new System.Windows.Forms.Label();
            this.lblNguoiDung = new System.Windows.Forms.Label();
            this.lblPhanCachPhien = new System.Windows.Forms.Label();
            this.lnkDangXuat = new System.Windows.Forms.LinkLabel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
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
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.lblTuKhoa = new System.Windows.Forms.Label();
            this.txtTuKhoa = new System.Windows.Forms.TextBox();
            this.lblLocTrangThai = new System.Windows.Forms.Label();
            this.cboLocTrangThai = new System.Windows.Forms.ComboBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnHienThiToanBo = new System.Windows.Forms.Button();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMa = new System.Windows.Forms.Label();
            this.txtMaDVT = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.txtTenDVT = new System.Windows.Forms.TextBox();
            this.chkDangSuDung = new System.Windows.Forms.CheckBox();
            this.dgvDonViTinh = new System.Windows.Forms.DataGridView();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnNgungKichHoat = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnBoQua = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.flpPhien.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.grpTimKiem.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonViTinh)).BeginInit();
            this.SuspendLayout();
            // flpPhien
            this.flpPhien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.flpPhien.AutoSize = true;
            this.flpPhien.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpPhien.BackColor = System.Drawing.Color.Transparent;
            this.flpPhien.Controls.Add(this.lblTaiKhoan);
            this.flpPhien.Controls.Add(this.lblNguoiDung);
            this.flpPhien.Controls.Add(this.lblPhanCachPhien);
            this.flpPhien.Controls.Add(this.lnkDangXuat);
            this.flpPhien.Location = new System.Drawing.Point(535, 4);
            this.flpPhien.Name = "flpPhien";
            this.flpPhien.Size = new System.Drawing.Size(230, 17);
            this.flpPhien.WrapContents = false;
            // lblTaiKhoan
            this.lblTaiKhoan.AutoSize = true;
            this.lblTaiKhoan.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblTaiKhoan.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.lblTaiKhoan.Name = "lblTaiKhoan";
            this.lblTaiKhoan.Text = "Tài khoản:";
            // lblNguoiDung
            this.lblNguoiDung.AutoSize = true;
            this.lblNguoiDung.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.lblNguoiDung.Name = "lblNguoiDung";
            this.lblNguoiDung.Text = "bỏ trống";
            // lblPhanCachPhien
            this.lblPhanCachPhien.AutoSize = true;
            this.lblPhanCachPhien.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.lblPhanCachPhien.Name = "lblPhanCachPhien";
            this.lblPhanCachPhien.Text = "|";
            // lnkDangXuat
            this.lnkDangXuat.AutoSize = true;
            this.lnkDangXuat.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline;
            this.lnkDangXuat.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.lnkDangXuat.Name = "lnkDangXuat";
            this.lnkDangXuat.TabStop = true;
            this.lnkDangXuat.Text = "Đăng xuất";
            // menuStrip1
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuHeThong, this.mnuDanhMuc, this.mnuNghiepVu, this.mnuBaoCao, this.mnuThoat });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(780, 25);
            // mnuHeThong
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Text = "Hệ thống";
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuTrangChu, this.mnuTaiKhoan, this.toolStripSeparator1, this.mnuDangXuat });
            this.mnuTrangChu.Name = "mnuTrangChu";
            this.mnuTrangChu.Text = "Trang chủ";
            this.mnuTrangChu.Click += new System.EventHandler(this.mnuTrangChu_Click);
            this.mnuTaiKhoan.Name = "mnuTaiKhoan";
            this.mnuTaiKhoan.Text = "Quản lý tài khoản";
            this.mnuTaiKhoan.Click += new System.EventHandler(this.mnuQuanLyTaiKhoan_Click);
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.mnuDangXuat.Name = "mnuDangXuat";
            this.mnuDangXuat.Text = "Đăng xuất";
            this.mnuDangXuat.Click += new System.EventHandler(this.mnuDangXuat_Click);
            // mnuDanhMuc
            this.mnuDanhMuc.Name = "mnuDanhMuc";
            this.mnuDanhMuc.Text = "Danh mục";
            this.mnuDanhMuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuSanPham, this.mnuKhachHang, this.mnuNhaCungCap });
            this.mnuSanPham.Name = "mnuSanPham";
            this.mnuSanPham.Text = "Văn phòng phẩm";
            this.mnuSanPham.Click += new System.EventHandler(this.mnuSanPham_Click);
            this.mnuKhachHang.Name = "mnuKhachHang";
            this.mnuKhachHang.Text = "Khách hàng";
            this.mnuKhachHang.Click += new System.EventHandler(this.mnuKhachHang_Click);
            this.mnuNhaCungCap.Name = "mnuNhaCungCap";
            this.mnuNhaCungCap.Text = "Nhà cung cấp";
            this.mnuNhaCungCap.Click += new System.EventHandler(this.mnuNhaCungCap_Click);
            // mnuNghiepVu
            this.mnuNghiepVu.Name = "mnuNghiepVu";
            this.mnuNghiepVu.Text = "Nghiệp vụ";
            this.mnuNghiepVu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuBaoGia, this.mnuDonBan, this.mnuPhieuNhap, this.mnuTraHang });
            this.mnuBaoGia.Name = "mnuBaoGia";
            this.mnuBaoGia.Text = "Báo giá";
            this.mnuBaoGia.Click += new System.EventHandler(this.mnuBaoGia_Click);
            this.mnuDonBan.Name = "mnuDonBan";
            this.mnuDonBan.Text = "Đơn bán";
            this.mnuDonBan.Click += new System.EventHandler(this.mnuDonBan_Click);
            this.mnuPhieuNhap.Name = "mnuPhieuNhap";
            this.mnuPhieuNhap.Text = "Phiếu nhập";
            this.mnuPhieuNhap.Click += new System.EventHandler(this.mnuPhieuNhap_Click);
            this.mnuTraHang.Name = "mnuTraHang";
            this.mnuTraHang.Text = "Trả hàng";
            this.mnuTraHang.Click += new System.EventHandler(this.mnuTraHang_Click);
            // mnuBaoCao
            this.mnuBaoCao.Name = "mnuBaoCao";
            this.mnuBaoCao.Text = "Báo cáo";
            this.mnuBaoCao.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuBCDoanhThu, this.mnuBCTonKho });
            this.mnuBCDoanhThu.Name = "mnuBCDoanhThu";
            this.mnuBCDoanhThu.Text = "Doanh thu và mặt hàng bán chạy";
            this.mnuBCDoanhThu.Click += new System.EventHandler(this.mnuBaoCaoDoanhThu_Click);
            this.mnuBCTonKho.Name = "mnuBCTonKho";
            this.mnuBCTonKho.Text = "Trạng thái đơn và hàng tồn";
            this.mnuBCTonKho.Click += new System.EventHandler(this.mnuBaoCaoTonKho_Click);
            // mnuThoat
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Text = "Thoát";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
            // grpTimKiem
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Location = new System.Drawing.Point(12, 36);
            this.grpTimKiem.Size = new System.Drawing.Size(756, 80);
            this.grpTimKiem.Text = "Tìm kiếm và lọc";
            this.grpTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTimKiem.TabIndex = 0;
            // lblTuKhoa
            this.lblTuKhoa.Name = "lblTuKhoa";
            this.lblTuKhoa.Location = new System.Drawing.Point(12, 22);
            this.lblTuKhoa.AutoSize = true;
            this.lblTuKhoa.Text = "Từ khóa (Mã / Tên):";
            this.lblTuKhoa.TabIndex = 1;
            // txtTuKhoa
            this.txtTuKhoa.Name = "txtTuKhoa";
            this.txtTuKhoa.Location = new System.Drawing.Point(12, 42);
            this.txtTuKhoa.Size = new System.Drawing.Size(300, 25);
            this.txtTuKhoa.TabIndex = 2;
            // lblLocTrangThai
            this.lblLocTrangThai.Name = "lblLocTrangThai";
            this.lblLocTrangThai.Location = new System.Drawing.Point(330, 22);
            this.lblLocTrangThai.AutoSize = true;
            this.lblLocTrangThai.Text = "Trạng thái:";
            this.lblLocTrangThai.TabIndex = 3;
            // cboLocTrangThai
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.Location = new System.Drawing.Point(330, 42);
            this.cboLocTrangThai.Size = new System.Drawing.Size(150, 25);
            this.cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "Đang sử dụng", "Ngừng sử dụng" });
            this.cboLocTrangThai.TabIndex = 4;
            // btnTimKiem
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Location = new System.Drawing.Point(500, 38);
            this.btnTimKiem.Size = new System.Drawing.Size(100, 30);
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            this.btnTimKiem.TabIndex = 5;
            // btnHienThiToanBo
            this.btnHienThiToanBo.Name = "btnHienThiToanBo";
            this.btnHienThiToanBo.Location = new System.Drawing.Point(606, 38);
            this.btnHienThiToanBo.Size = new System.Drawing.Size(140, 30);
            this.btnHienThiToanBo.Text = "Hiển thị toàn bộ";
            this.btnHienThiToanBo.Click += new System.EventHandler(this.btnHienThiToanBo_Click);
            this.btnHienThiToanBo.TabIndex = 6;
            // grpThongTin
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Location = new System.Drawing.Point(12, 124);
            this.grpThongTin.Size = new System.Drawing.Size(756, 92);
            this.grpThongTin.Text = "Thông tin đơn vị tính";
            this.grpThongTin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.grpThongTin.TabIndex = 7;
            // lblMa
            this.lblMa.Name = "lblMa";
            this.lblMa.Location = new System.Drawing.Point(14, 22);
            this.lblMa.AutoSize = true;
            this.lblMa.Text = "Mã đơn vị:";
            this.lblMa.TabIndex = 8;
            // txtMaDVT
            this.txtMaDVT.Name = "txtMaDVT";
            this.txtMaDVT.Location = new System.Drawing.Point(14, 42);
            this.txtMaDVT.Size = new System.Drawing.Size(200, 25);
            this.txtMaDVT.MaxLength = 20;
            this.txtMaDVT.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMaDVT.TabIndex = 9;
            // lblTen
            this.lblTen.Name = "lblTen";
            this.lblTen.Location = new System.Drawing.Point(230, 22);
            this.lblTen.AutoSize = true;
            this.lblTen.Text = "Tên đơn vị:";
            this.lblTen.TabIndex = 10;
            // txtTenDVT
            this.txtTenDVT.Name = "txtTenDVT";
            this.txtTenDVT.Location = new System.Drawing.Point(230, 42);
            this.txtTenDVT.Size = new System.Drawing.Size(340, 25);
            this.txtTenDVT.MaxLength = 50;
            this.txtTenDVT.TabIndex = 11;
            // chkDangSuDung
            this.chkDangSuDung.Name = "chkDangSuDung";
            this.chkDangSuDung.Location = new System.Drawing.Point(590, 44);
            this.chkDangSuDung.Size = new System.Drawing.Size(150, 24);
            this.chkDangSuDung.Text = "Đang sử dụng";
            this.chkDangSuDung.Enabled = false;
            this.chkDangSuDung.TabIndex = 12;
            // dgvDonViTinh
            this.dgvDonViTinh.Name = "dgvDonViTinh";
            this.dgvDonViTinh.Location = new System.Drawing.Point(12, 224);
            this.dgvDonViTinh.Size = new System.Drawing.Size(756, 270);
            this.dgvDonViTinh.AllowUserToAddRows = false;
            this.dgvDonViTinh.AllowUserToDeleteRows = false;
            this.dgvDonViTinh.ReadOnly = true;
            this.dgvDonViTinh.MultiSelect = false;
            this.dgvDonViTinh.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDonViTinh.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDonViTinh.RowHeadersVisible = false;
            this.dgvDonViTinh.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvDonViTinh.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDonViTinh.TabIndex = 13;
            // btnThem
            this.btnThem.Name = "btnThem";
            this.btnThem.Location = new System.Drawing.Point(12, 506);
            this.btnThem.Size = new System.Drawing.Size(90, 34);
            this.btnThem.Text = "Thêm";
            this.btnThem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            this.btnThem.TabIndex = 14;
            // btnSua
            this.btnSua.Name = "btnSua";
            this.btnSua.Location = new System.Drawing.Point(108, 506);
            this.btnSua.Size = new System.Drawing.Size(90, 34);
            this.btnSua.Text = "Sửa";
            this.btnSua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            this.btnSua.TabIndex = 15;
            // btnXoa
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Location = new System.Drawing.Point(204, 506);
            this.btnXoa.Size = new System.Drawing.Size(90, 34);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.btnXoa.TabIndex = 16;
            // btnNgungKichHoat
            this.btnNgungKichHoat.Name = "btnNgungKichHoat";
            this.btnNgungKichHoat.Location = new System.Drawing.Point(300, 506);
            this.btnNgungKichHoat.Size = new System.Drawing.Size(140, 34);
            this.btnNgungKichHoat.Text = "Ngừng / Kích hoạt";
            this.btnNgungKichHoat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNgungKichHoat.Click += new System.EventHandler(this.btnNgungKichHoat_Click);
            this.btnNgungKichHoat.TabIndex = 17;
            // btnLuu
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Location = new System.Drawing.Point(460, 506);
            this.btnLuu.Size = new System.Drawing.Size(90, 34);
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            this.btnLuu.TabIndex = 18;
            // btnBoQua
            this.btnBoQua.Name = "btnBoQua";
            this.btnBoQua.Location = new System.Drawing.Point(556, 506);
            this.btnBoQua.Size = new System.Drawing.Size(90, 34);
            this.btnBoQua.Text = "Bỏ qua";
            this.btnBoQua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBoQua.Click += new System.EventHandler(this.btnBoQua_Click);
            this.btnBoQua.TabIndex = 19;
            // btnDong
            this.btnDong.Name = "btnDong";
            this.btnDong.Location = new System.Drawing.Point(678, 506);
            this.btnDong.Size = new System.Drawing.Size(90, 34);
            this.btnDong.Text = "Đóng";
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            this.btnDong.TabIndex = 20;
            // frmDonViTinh
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 552);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.MinimumSize = new System.Drawing.Size(796, 591);
            this.Name = "frmDonViTinh";
            this.Text = "Quản lý Đơn vị tính";
            this.Controls.Add(this.flpPhien);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Controls.Add(this.grpTimKiem);
            this.grpTimKiem.Controls.Add(this.lblTuKhoa);
            this.grpTimKiem.Controls.Add(this.txtTuKhoa);
            this.grpTimKiem.Controls.Add(this.lblLocTrangThai);
            this.grpTimKiem.Controls.Add(this.cboLocTrangThai);
            this.grpTimKiem.Controls.Add(this.btnTimKiem);
            this.grpTimKiem.Controls.Add(this.btnHienThiToanBo);
            this.Controls.Add(this.grpThongTin);
            this.grpThongTin.Controls.Add(this.lblMa);
            this.grpThongTin.Controls.Add(this.txtMaDVT);
            this.grpThongTin.Controls.Add(this.lblTen);
            this.grpThongTin.Controls.Add(this.txtTenDVT);
            this.grpThongTin.Controls.Add(this.chkDangSuDung);
            this.Controls.Add(this.dgvDonViTinh);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnNgungKichHoat);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnBoQua);
            this.Controls.Add(this.btnDong);
            this.Load += new System.EventHandler(this.frmDonViTinh_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmDonViTinh_FormClosing);
            this.txtTuKhoa.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTuKhoa_KeyDown);
            this.txtMaDVT.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMa_KeyPress);
            this.dgvDonViTinh.SelectionChanged += new System.EventHandler(this.dgv_SelectionChanged);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonViTinh)).EndInit();
            this.flpPhien.ResumeLayout(false);
            this.flpPhien.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flpPhien;
        private System.Windows.Forms.Label lblTaiKhoan;
        private System.Windows.Forms.Label lblNguoiDung;
        private System.Windows.Forms.Label lblPhanCachPhien;
        private System.Windows.Forms.LinkLabel lnkDangXuat;
        private System.Windows.Forms.MenuStrip menuStrip1;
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
        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.Label lblTuKhoa;
        private System.Windows.Forms.TextBox txtTuKhoa;
        private System.Windows.Forms.Label lblLocTrangThai;
        private System.Windows.Forms.ComboBox cboLocTrangThai;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnHienThiToanBo;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.TextBox txtMaDVT;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTenDVT;
        private System.Windows.Forms.CheckBox chkDangSuDung;
        private System.Windows.Forms.DataGridView dgvDonViTinh;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnNgungKichHoat;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnBoQua;
        private System.Windows.Forms.Button btnDong;
    }
}
