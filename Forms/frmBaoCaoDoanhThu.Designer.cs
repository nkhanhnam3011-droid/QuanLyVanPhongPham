namespace QuanLyVanPhongPham.Forms
{
    partial class frmBaoCaoDoanhThu
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

        private System.Windows.Forms.MenuStrip mnuChinh;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong, mnuDanhMuc, mnuNghiepVu, mnuBaoCao;
        private System.Windows.Forms.ToolStripMenuItem mnuTrangChu, mnuTaiKhoan, mnuDangXuat, mnuSanPham, mnuKhachHang, mnuNhaCungCap, mnuBaoGia, mnuDonBan, mnuPhieuNhap, mnuTraHang, mnuBCDoanhThu, mnuBCTonKho, mnuThoat;
        private System.Windows.Forms.Label lblTieuDe, lblGhiChu, lblTuNgay, lblDenNgay, lblLoaiDon, lblTongDon, lblTienBan, lblTienHoan, lblDoanhThuThuan;
        private System.Windows.Forms.DateTimePicker dtpTuNgay, dtpDenNgay;
        private System.Windows.Forms.ComboBox cboLoaiDon;
        private System.Windows.Forms.Button btnThongKe, btnLamMoi, btnXuatExcel, btnDong;
        private System.Windows.Forms.GroupBox grpLoc, grpTongHop, grpBanChay;
        private System.Windows.Forms.DataGridView dgvDoanhThu, dgvBanChay;
        private System.Windows.Forms.Panel pnlBieuDo;

        private void InitializeComponent()
        {
            this.mnuChinh = new System.Windows.Forms.MenuStrip();
            this.mnuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTrangChu = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTaiKhoan = new System.Windows.Forms.ToolStripMenuItem();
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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.grpLoc = new System.Windows.Forms.GroupBox();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblLoaiDon = new System.Windows.Forms.Label();
            this.cboLoaiDon = new System.Windows.Forms.ComboBox();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.btnXuatExcel = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();
            this.grpTongHop = new System.Windows.Forms.GroupBox();
            this.dgvDoanhThu = new System.Windows.Forms.DataGridView();
            this.grpBanChay = new System.Windows.Forms.GroupBox();
            this.dgvBanChay = new System.Windows.Forms.DataGridView();
            this.pnlBieuDo = new System.Windows.Forms.Panel();
            this.lblTongDon = new System.Windows.Forms.Label();
            this.lblTienBan = new System.Windows.Forms.Label();
            this.lblTienHoan = new System.Windows.Forms.Label();
            this.lblDoanhThuThuan = new System.Windows.Forms.Label();
            this.mnuChinh.SuspendLayout();
            this.grpLoc.SuspendLayout();
            this.grpTongHop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).BeginInit();
            this.grpBanChay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBanChay)).BeginInit();
            this.SuspendLayout();
            // 
            // mnuChinh
            // 
            this.mnuChinh.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.mnuChinh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuHeThong,
            this.mnuDanhMuc,
            this.mnuNghiepVu,
            this.mnuBaoCao,
            this.mnuThoat});
            this.mnuChinh.Location = new System.Drawing.Point(0, 0);
            this.mnuChinh.Name = "mnuChinh";
            this.mnuChinh.Size = new System.Drawing.Size(1440, 28);
            this.mnuChinh.TabIndex = 5;
            // 
            // mnuHeThong
            // 
            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuTrangChu,
            this.mnuTaiKhoan,
            this.mnuDangXuat});
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Size = new System.Drawing.Size(85, 24);
            this.mnuHeThong.Text = "Hệ thống";
            // 
            // mnuTrangChu
            // 
            this.mnuTrangChu.Name = "mnuTrangChu";
            this.mnuTrangChu.Size = new System.Drawing.Size(207, 26);
            this.mnuTrangChu.Text = "Trang chủ";
            // 
            // mnuTaiKhoan
            // 
            this.mnuTaiKhoan.Name = "mnuTaiKhoan";
            this.mnuTaiKhoan.Size = new System.Drawing.Size(207, 26);
            this.mnuTaiKhoan.Text = "Quản lý tài khoản";
            // 
            // mnuDangXuat
            // 
            this.mnuDangXuat.Name = "mnuDangXuat";
            this.mnuDangXuat.Size = new System.Drawing.Size(207, 26);
            this.mnuDangXuat.Text = "Đăng xuất";
            // 
            // mnuDanhMuc
            // 
            this.mnuDanhMuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuSanPham,
            this.mnuKhachHang,
            this.mnuNhaCungCap});
            this.mnuDanhMuc.Name = "mnuDanhMuc";
            this.mnuDanhMuc.Size = new System.Drawing.Size(90, 24);
            this.mnuDanhMuc.Text = "Danh mục";
            // 
            // mnuSanPham
            // 
            this.mnuSanPham.Name = "mnuSanPham";
            this.mnuSanPham.Size = new System.Drawing.Size(205, 26);
            this.mnuSanPham.Text = "Văn phòng phẩm";
            // 
            // mnuKhachHang
            // 
            this.mnuKhachHang.Name = "mnuKhachHang";
            this.mnuKhachHang.Size = new System.Drawing.Size(205, 26);
            this.mnuKhachHang.Text = "Khách hàng";
            // 
            // mnuNhaCungCap
            // 
            this.mnuNhaCungCap.Name = "mnuNhaCungCap";
            this.mnuNhaCungCap.Size = new System.Drawing.Size(205, 26);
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
            this.mnuNghiepVu.Size = new System.Drawing.Size(91, 24);
            this.mnuNghiepVu.Text = "Nghiệp vụ";
            // 
            // mnuBaoGia
            // 
            this.mnuBaoGia.Name = "mnuBaoGia";
            this.mnuBaoGia.Size = new System.Drawing.Size(225, 26);
            this.mnuBaoGia.Text = "Báo giá và đặt hàng";
            // 
            // mnuDonBan
            // 
            this.mnuDonBan.Name = "mnuDonBan";
            this.mnuDonBan.Size = new System.Drawing.Size(225, 26);
            this.mnuDonBan.Text = "Đơn bán";
            // 
            // mnuPhieuNhap
            // 
            this.mnuPhieuNhap.Name = "mnuPhieuNhap";
            this.mnuPhieuNhap.Size = new System.Drawing.Size(225, 26);
            this.mnuPhieuNhap.Text = "Phiếu nhập kho";
            // 
            // mnuTraHang
            // 
            this.mnuTraHang.Name = "mnuTraHang";
            this.mnuTraHang.Size = new System.Drawing.Size(225, 26);
            this.mnuTraHang.Text = "Phiếu trả hàng";
            // 
            // mnuBaoCao
            // 
            this.mnuBaoCao.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuBCDoanhThu,
            this.mnuBCTonKho});
            this.mnuBaoCao.Name = "mnuBaoCao";
            this.mnuBaoCao.Size = new System.Drawing.Size(77, 24);
            this.mnuBaoCao.Text = "Báo cáo";
            // 
            // mnuBCDoanhThu
            // 
            this.mnuBCDoanhThu.Name = "mnuBCDoanhThu";
            this.mnuBCDoanhThu.Size = new System.Drawing.Size(310, 26);
            this.mnuBCDoanhThu.Text = "Doanh thu và mặt hàng bán chạy";
            // 
            // mnuBCTonKho
            // 
            this.mnuBCTonKho.Name = "mnuBCTonKho";
            this.mnuBCTonKho.Size = new System.Drawing.Size(310, 26);
            this.mnuBCTonKho.Text = "Trạng thái đơn và hàng tồn";
            // 
            // mnuThoat
            // 
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Size = new System.Drawing.Size(61, 24);
            this.mnuThoat.Text = "Thoát";
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(65)))), ((int)(((byte)(90)))));
            this.lblTieuDe.Location = new System.Drawing.Point(20, 42);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(577, 35);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "BÁO CÁO DOANH THU & MẶT HÀNG BÁN CHẠY";
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.ForeColor = System.Drawing.Color.DimGray;
            this.lblGhiChu.Location = new System.Drawing.Point(930, 54);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(430, 16);
            this.lblGhiChu.TabIndex = 1;
            this.lblGhiChu.Text = "Chỉ Admin & Kế toán";
            // 
            // grpLoc
            // 
            this.grpLoc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLoc.Controls.Add(this.lblTuNgay);
            this.grpLoc.Controls.Add(this.dtpTuNgay);
            this.grpLoc.Controls.Add(this.lblDenNgay);
            this.grpLoc.Controls.Add(this.dtpDenNgay);
            this.grpLoc.Controls.Add(this.lblLoaiDon);
            this.grpLoc.Controls.Add(this.cboLoaiDon);
            this.grpLoc.Controls.Add(this.btnThongKe);
            this.grpLoc.Controls.Add(this.btnLamMoi);
            this.grpLoc.Controls.Add(this.btnXuatExcel);
            this.grpLoc.Controls.Add(this.btnDong);
            this.grpLoc.Location = new System.Drawing.Point(20, 88);
            this.grpLoc.Name = "grpLoc";
            this.grpLoc.Size = new System.Drawing.Size(1398, 92);
            this.grpLoc.TabIndex = 2;
            this.grpLoc.TabStop = false;
            this.grpLoc.Text = "Bộ lọc báo cáo";
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Location = new System.Drawing.Point(16, 25);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(59, 16);
            this.lblTuNgay.TabIndex = 0;
            this.lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(16, 52);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(165, 22);
            this.dtpTuNgay.TabIndex = 1;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Location = new System.Drawing.Point(190, 25);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(67, 16);
            this.lblDenNgay.TabIndex = 2;
            this.lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(190, 52);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(165, 22);
            this.dtpDenNgay.TabIndex = 3;
            // 
            // lblLoaiDon
            // 
            this.lblLoaiDon.AutoSize = true;
            this.lblLoaiDon.Location = new System.Drawing.Point(365, 25);
            this.lblLoaiDon.Name = "lblLoaiDon";
            this.lblLoaiDon.Size = new System.Drawing.Size(62, 16);
            this.lblLoaiDon.TabIndex = 4;
            this.lblLoaiDon.Text = "Loại đơn:";
            // 
            // cboLoaiDon
            // 
            this.cboLoaiDon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiDon.Items.AddRange(new object[] {
            "Tất cả",
            "Bán lẻ",
            "Bán sỉ"});
            this.cboLoaiDon.Location = new System.Drawing.Point(365, 52);
            this.cboLoaiDon.Name = "cboLoaiDon";
            this.cboLoaiDon.Size = new System.Drawing.Size(190, 24);
            this.cboLoaiDon.TabIndex = 5;
            // 
            // btnThongKe
            // 
            this.btnThongKe.Location = new System.Drawing.Point(570, 50);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(125, 32);
            this.btnThongKe.TabIndex = 6;
            this.btnThongKe.Text = "Xem báo cáo";
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // btnLamMoi
            // 
            this.btnLamMoi.Location = new System.Drawing.Point(703, 50);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(90, 32);
            this.btnLamMoi.TabIndex = 7;
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);
            // 
            // btnXuatExcel
            // 
            this.btnXuatExcel.Location = new System.Drawing.Point(801, 50);
            this.btnXuatExcel.Name = "btnXuatExcel";
            this.btnXuatExcel.Size = new System.Drawing.Size(145, 32);
            this.btnXuatExcel.TabIndex = 8;
            this.btnXuatExcel.Text = "Xuất Excel (.csv)";
            this.btnXuatExcel.Click += new System.EventHandler(this.btnXuatExcel_Click);
            // 
            // btnDong
            // 
            this.btnDong.Location = new System.Drawing.Point(954, 50);
            this.btnDong.Name = "btnDong";
            this.btnDong.Size = new System.Drawing.Size(75, 32);
            this.btnDong.TabIndex = 9;
            this.btnDong.Text = "Đóng";
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            // 
            // grpTongHop
            // 
            this.grpTongHop.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpTongHop.Controls.Add(this.dgvDoanhThu);
            this.grpTongHop.Location = new System.Drawing.Point(20, 190);
            this.grpTongHop.Name = "grpTongHop";
            this.grpTongHop.Size = new System.Drawing.Size(1398, 190);
            this.grpTongHop.TabIndex = 3;
            this.grpTongHop.TabStop = false;
            this.grpTongHop.Text = "Doanh thu thực tế";
            // 
            // dgvDoanhThu
            // 
            this.dgvDoanhThu.AllowUserToAddRows = false;
            this.dgvDoanhThu.AllowUserToDeleteRows = false;
            this.dgvDoanhThu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDoanhThu.BackgroundColor = System.Drawing.Color.White;
            this.dgvDoanhThu.ColumnHeadersHeight = 29;
            this.dgvDoanhThu.Location = new System.Drawing.Point(16, 25);
            this.dgvDoanhThu.Name = "dgvDoanhThu";
            this.dgvDoanhThu.ReadOnly = true;
            this.dgvDoanhThu.RowHeadersVisible = false;
            this.dgvDoanhThu.RowHeadersWidth = 51;
            this.dgvDoanhThu.RowTemplate.Height = 30;
            this.dgvDoanhThu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDoanhThu.Size = new System.Drawing.Size(1365, 150);
            this.dgvDoanhThu.TabIndex = 0;
            // 
            // grpBanChay
            // 
            this.grpBanChay.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpBanChay.Controls.Add(this.dgvBanChay);
            this.grpBanChay.Controls.Add(this.pnlBieuDo);
            this.grpBanChay.Location = new System.Drawing.Point(20, 390);
            this.grpBanChay.Name = "grpBanChay";
            this.grpBanChay.Size = new System.Drawing.Size(1398, 360);
            this.grpBanChay.TabIndex = 4;
            this.grpBanChay.TabStop = false;
            this.grpBanChay.Text = "Mặt hàng bán chạy";
            this.grpBanChay.Enter += new System.EventHandler(this.grpBanChay_Enter);
            // 
            // dgvBanChay
            // 
            this.dgvBanChay.AllowUserToAddRows = false;
            this.dgvBanChay.AllowUserToDeleteRows = false;
            this.dgvBanChay.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dgvBanChay.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBanChay.BackgroundColor = System.Drawing.Color.White;
            this.dgvBanChay.ColumnHeadersHeight = 29;
            this.dgvBanChay.Location = new System.Drawing.Point(16, 25);
            this.dgvBanChay.Name = "dgvBanChay";
            this.dgvBanChay.ReadOnly = true;
            this.dgvBanChay.RowHeadersVisible = false;
            this.dgvBanChay.RowHeadersWidth = 51;
            this.dgvBanChay.RowTemplate.Height = 32;
            this.dgvBanChay.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBanChay.Size = new System.Drawing.Size(680, 310);
            this.dgvBanChay.TabIndex = 0;
            // 
            // pnlBieuDo
            // 
            this.pnlBieuDo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlBieuDo.BackColor = System.Drawing.Color.White;
            this.pnlBieuDo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBieuDo.Location = new System.Drawing.Point(710, 48);
            this.pnlBieuDo.Name = "pnlBieuDo";
            this.pnlBieuDo.Size = new System.Drawing.Size(670, 290);
            this.pnlBieuDo.TabIndex = 1;
            this.pnlBieuDo.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBieuDo_Paint);
            // 
            // lblTongDon
            // 
            this.lblTongDon.Location = new System.Drawing.Point(0, 0);
            this.lblTongDon.Name = "lblTongDon";
            this.lblTongDon.Size = new System.Drawing.Size(100, 23);
            this.lblTongDon.TabIndex = 0;
            // 
            // lblTienBan
            // 
            this.lblTienBan.Location = new System.Drawing.Point(0, 0);
            this.lblTienBan.Name = "lblTienBan";
            this.lblTienBan.Size = new System.Drawing.Size(100, 23);
            this.lblTienBan.TabIndex = 0;
            // 
            // lblTienHoan
            // 
            this.lblTienHoan.Location = new System.Drawing.Point(0, 0);
            this.lblTienHoan.Name = "lblTienHoan";
            this.lblTienHoan.Size = new System.Drawing.Size(100, 23);
            this.lblTienHoan.TabIndex = 0;
            // 
            // lblDoanhThuThuan
            // 
            this.lblDoanhThuThuan.Location = new System.Drawing.Point(0, 0);
            this.lblDoanhThuThuan.Name = "lblDoanhThuThuan";
            this.lblDoanhThuThuan.Size = new System.Drawing.Size(100, 23);
            this.lblDoanhThuThuan.TabIndex = 0;
            // 
            // frmBaoCaoDoanhThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1440, 770);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblGhiChu);
            this.Controls.Add(this.grpLoc);
            this.Controls.Add(this.grpTongHop);
            this.Controls.Add(this.grpBanChay);
            this.Controls.Add(this.mnuChinh);
            this.MainMenuStrip = this.mnuChinh;
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "frmBaoCaoDoanhThu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý cửa hàng văn phòng phẩm — Báo cáo Doanh thu & Mặt hàng bán chạy [frmBaoCa" +
    "oDoanhThu]";
            this.mnuChinh.ResumeLayout(false);
            this.mnuChinh.PerformLayout();
            this.grpLoc.ResumeLayout(false);
            this.grpLoc.PerformLayout();
            this.grpTongHop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThu)).EndInit();
            this.grpBanChay.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBanChay)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
