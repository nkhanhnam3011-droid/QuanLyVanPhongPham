namespace QuanLyVanPhongPham.Forms
{
    partial class frmTrangChu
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
            this.lblTaiKhoan = new System.Windows.Forms.Label();
            this.flpPhien = new System.Windows.Forms.FlowLayoutPanel();
            this.lblNguoiDung = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lnkDangXuat = new System.Windows.Forms.LinkLabel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlTheChao = new System.Windows.Forms.Panel();
            this.lblLoiChao = new System.Windows.Forms.Label();
            this.lblVaiTro = new System.Windows.Forms.Label();
            this.lblPhienDangNhap = new System.Windows.Forms.Label();
            this.mnuChinh.SuspendLayout();
            this.flpPhien.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlTheChao.SuspendLayout();
            this.SuspendLayout();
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
            this.mnuChinh.Size = new System.Drawing.Size(800, 24);
            this.mnuChinh.TabIndex = 0;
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
            this.mnuTrangChu.Click += new System.EventHandler(this.mnuTrangChu_Click);
            // 
            // mnuTaiKhoan
            // 
            this.mnuTaiKhoan.Name = "mnuTaiKhoan";
            this.mnuTaiKhoan.Size = new System.Drawing.Size(167, 22);
            this.mnuTaiKhoan.Text = "Quản lý tài khoản";
            this.mnuTaiKhoan.Click += new System.EventHandler(this.mnuTaiKhoan_Click);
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
            this.mnuSanPham.Click += new System.EventHandler(this.mnuSanPham_Click);
            // 
            // mnuKhachHang
            // 
            this.mnuKhachHang.Name = "mnuKhachHang";
            this.mnuKhachHang.Size = new System.Drawing.Size(165, 22);
            this.mnuKhachHang.Text = "Khách hàng";
            this.mnuKhachHang.Click += new System.EventHandler(this.mnuKhachHang_Click);
            // 
            // mnuNhaCungCap
            // 
            this.mnuNhaCungCap.Name = "mnuNhaCungCap";
            this.mnuNhaCungCap.Size = new System.Drawing.Size(165, 22);
            this.mnuNhaCungCap.Text = "Nhà cung cấp";
            this.mnuNhaCungCap.Click += new System.EventHandler(this.mnuNhaCungCap_Click);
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
            this.mnuBaoGia.Click += new System.EventHandler(this.mnuBaoGia_Click);
            // 
            // mnuDonBan
            // 
            this.mnuDonBan.Name = "mnuDonBan";
            this.mnuDonBan.Size = new System.Drawing.Size(178, 22);
            this.mnuDonBan.Text = "Đơn bán";
            this.mnuDonBan.Click += new System.EventHandler(this.mnuDonBan_Click);
            // 
            // mnuPhieuNhap
            // 
            this.mnuPhieuNhap.Name = "mnuPhieuNhap";
            this.mnuPhieuNhap.Size = new System.Drawing.Size(178, 22);
            this.mnuPhieuNhap.Text = "Phiếu nhập kho";
            this.mnuPhieuNhap.Click += new System.EventHandler(this.mnuPhieuNhap_Click);
            // 
            // mnuTraHang
            // 
            this.mnuTraHang.Name = "mnuTraHang";
            this.mnuTraHang.Size = new System.Drawing.Size(178, 22);
            this.mnuTraHang.Text = "Phiếu trả hàng";
            this.mnuTraHang.Click += new System.EventHandler(this.mnuTraHang_Click);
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
            this.mnuBCDoanhThu.Click += new System.EventHandler(this.mnuBCDoanhThu_Click);
            // 
            // mnuBCTonKho
            // 
            this.mnuBCTonKho.Name = "mnuBCTonKho";
            this.mnuBCTonKho.Size = new System.Drawing.Size(250, 22);
            this.mnuBCTonKho.Text = "Trạng thái đơn và hàng tồn";
            this.mnuBCTonKho.Click += new System.EventHandler(this.mnuBCTonKho_Click);
            // 
            // mnuThoat
            // 
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Size = new System.Drawing.Size(50, 22);
            this.mnuThoat.Text = "Thoát";
            this.mnuThoat.Click += new System.EventHandler(this.mnuThoat_Click);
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
            // flpPhien
            // 
            this.flpPhien.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.flpPhien.AutoSize = true;
            this.flpPhien.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpPhien.Controls.Add(this.lblTaiKhoan);
            this.flpPhien.Controls.Add(this.lblNguoiDung);
            this.flpPhien.Controls.Add(this.label2);
            this.flpPhien.Controls.Add(this.lnkDangXuat);
            this.flpPhien.Location = new System.Drawing.Point(595, 6);
            this.flpPhien.Name = "flpPhien";
            this.flpPhien.Size = new System.Drawing.Size(193, 13);
            this.flpPhien.TabIndex = 3;
            this.flpPhien.WrapContents = false;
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
            // pictureBox1
            // 
            this.pictureBox1.Image = global::QuanLyVanPhongPham.Properties.Resources.cuahang;
            this.pictureBox1.Location = new System.Drawing.Point(24, 41);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(63, 57);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(93, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(428, 30);
            this.label1.TabIndex = 5;
            this.label1.Text = "QUẢN LÝ CỬA HÀNG VĂN PHÒNG PHẨM";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(110, 77);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 21);
            this.label3.TabIndex = 6;
            this.label3.Text = "Nhóm 1";
            // 
            // pnlTheChao
            // 
            this.pnlTheChao.BackColor = System.Drawing.SystemColors.ControlLight;
            this.pnlTheChao.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pnlTheChao.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTheChao.Controls.Add(this.lblPhienDangNhap);
            this.pnlTheChao.Controls.Add(this.lblVaiTro);
            this.pnlTheChao.Controls.Add(this.lblLoiChao);
            this.pnlTheChao.ForeColor = System.Drawing.SystemColors.ControlText;
            this.pnlTheChao.Location = new System.Drawing.Point(556, 41);
            this.pnlTheChao.Name = "pnlTheChao";
            this.pnlTheChao.Size = new System.Drawing.Size(229, 99);
            this.pnlTheChao.TabIndex = 7;
            // 
            // lblLoiChao
            // 
            this.lblLoiChao.AutoSize = true;
            this.lblLoiChao.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLoiChao.Location = new System.Drawing.Point(14, 13);
            this.lblLoiChao.Name = "lblLoiChao";
            this.lblLoiChao.Size = new System.Drawing.Size(82, 17);
            this.lblLoiChao.TabIndex = 8;
            this.lblLoiChao.Text = "Xin chào, ...";
            // 
            // lblVaiTro
            // 
            this.lblVaiTro.AutoSize = true;
            this.lblVaiTro.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVaiTro.Location = new System.Drawing.Point(14, 41);
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.Size = new System.Drawing.Size(56, 15);
            this.lblVaiTro.TabIndex = 9;
            this.lblVaiTro.Text = "Vai trò: ...";
            // 
            // lblPhienDangNhap
            // 
            this.lblPhienDangNhap.AutoSize = true;
            this.lblPhienDangNhap.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhienDangNhap.Location = new System.Drawing.Point(36, 67);
            this.lblPhienDangNhap.Name = "lblPhienDangNhap";
            this.lblPhienDangNhap.Size = new System.Drawing.Size(167, 15);
            this.lblPhienDangNhap.TabIndex = 10;
            this.lblPhienDangNhap.Text = "Phiên: dd/MM/yyyy - HH:mm";
            // 
            // frmTrangChu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlTheChao);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.flpPhien);
            this.Controls.Add(this.mnuChinh);
            this.MainMenuStrip = this.mnuChinh;
            this.Name = "frmTrangChu";
            this.Text = "frmTrangChu";
            this.Load += new System.EventHandler(this.frmTrangChu_Load);
            this.mnuChinh.ResumeLayout(false);
            this.mnuChinh.PerformLayout();
            this.flpPhien.ResumeLayout(false);
            this.flpPhien.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlTheChao.ResumeLayout(false);
            this.pnlTheChao.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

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
        private System.Windows.Forms.Label lblTaiKhoan;
        private System.Windows.Forms.FlowLayoutPanel flpPhien;
        private System.Windows.Forms.LinkLabel lnkDangXuat;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblNguoiDung;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel pnlTheChao;
        private System.Windows.Forms.Label lblPhienDangNhap;
        private System.Windows.Forms.Label lblVaiTro;
        private System.Windows.Forms.Label lblLoiChao;
    }
}