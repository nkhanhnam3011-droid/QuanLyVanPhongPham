namespace QuanLyVanPhongPham.Forms
{
    partial class frmBaoCaoTonKho
    {
        private System.ComponentModel.IContainer components = null;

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


        private System.Windows.Forms.Label lblTieuDe, lblTuNgay, lblDenNgay, lblTim;
        private System.Windows.Forms.DateTimePicker dtpTuNgay, dtpDenNgay;
        private System.Windows.Forms.TextBox txtTuKhoa;
        private System.Windows.Forms.Button btnThongKe, btnLamMoi;
        private System.Windows.Forms.Panel pnlTongMatHang, pnlTonThap, pnlTongNhap, pnlTongBan, pnlTongTra;
        private System.Windows.Forms.Label lblTongMatHang, lblTonThap, lblTongNhap, lblTongBan, lblTongTra;
        private System.Windows.Forms.Label lblTitleTongMatHang, lblTitleTonThap, lblTitleTongNhap, lblTitleTongBan, lblTitleTongTra;
        private System.Windows.Forms.DataGridView dgvTonKho;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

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

            this.mnuChinh.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuHeThong, this.mnuDanhMuc, this.mnuNghiepVu, this.mnuBaoCao, this.mnuThoat });
            this.mnuChinh.Location = new System.Drawing.Point(0, 0);
            this.mnuChinh.Name = "mnuChinh";
            this.mnuChinh.Size = new System.Drawing.Size(1080, 24);
            this.mnuChinh.TabIndex = 0;

            this.mnuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuTrangChu, this.mnuTaiKhoan, this.toolStripSeparator1, this.mnuDangXuat });
            this.mnuHeThong.Name = "mnuHeThong";
            this.mnuHeThong.Text = "Hệ thống";
            this.mnuTrangChu.Name = "mnuTrangChu";
            this.mnuTrangChu.Text = "Trang chủ";
            this.mnuTaiKhoan.Name = "mnuTaiKhoan";
            this.mnuTaiKhoan.Text = "Quản lý tài khoản";
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.mnuDangXuat.Name = "mnuDangXuat";
            this.mnuDangXuat.Text = "Đăng xuất";

            this.mnuDanhMuc.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuSanPham, this.mnuKhachHang, this.mnuNhaCungCap });
            this.mnuDanhMuc.Name = "mnuDanhMuc";
            this.mnuDanhMuc.Text = "Danh mục";
            this.mnuSanPham.Name = "mnuSanPham";
            this.mnuSanPham.Text = "Sản phẩm";
            this.mnuKhachHang.Name = "mnuKhachHang";
            this.mnuKhachHang.Text = "Khách hàng";
            this.mnuNhaCungCap.Name = "mnuNhaCungCap";
            this.mnuNhaCungCap.Text = "Nhà cung cấp";

            this.mnuNghiepVu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuBaoGia, this.mnuDonBan, this.mnuPhieuNhap, this.mnuTraHang });
            this.mnuNghiepVu.Name = "mnuNghiepVu";
            this.mnuNghiepVu.Text = "Nghiệp vụ";
            this.mnuBaoGia.Name = "mnuBaoGia";
            this.mnuBaoGia.Text = "Báo giá";
            this.mnuDonBan.Name = "mnuDonBan";
            this.mnuDonBan.Text = "Đơn bán";
            this.mnuPhieuNhap.Name = "mnuPhieuNhap";
            this.mnuPhieuNhap.Text = "Phiếu nhập";
            this.mnuTraHang.Name = "mnuTraHang";
            this.mnuTraHang.Text = "Trả hàng";

            this.mnuBaoCao.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnuBCDoanhThu, this.mnuBCTonKho });
            this.mnuBaoCao.Name = "mnuBaoCao";
            this.mnuBaoCao.Text = "Báo cáo";
            this.mnuBCDoanhThu.Name = "mnuBCDoanhThu";
            this.mnuBCDoanhThu.Text = "Báo cáo doanh thu";
            this.mnuBCTonKho.Name = "mnuBCTonKho";
            this.mnuBCTonKho.Text = "Báo cáo tồn kho";
            this.mnuThoat.Name = "mnuThoat";
            this.mnuThoat.Text = "Thoát";


            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.lblTim = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.txtTuKhoa = new System.Windows.Forms.TextBox();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.btnLamMoi = new System.Windows.Forms.Button();
            this.pnlTongMatHang = new System.Windows.Forms.Panel();
            this.pnlTonThap = new System.Windows.Forms.Panel();
            this.pnlTongNhap = new System.Windows.Forms.Panel();
            this.pnlTongBan = new System.Windows.Forms.Panel();
            this.pnlTongTra = new System.Windows.Forms.Panel();
            this.lblTongMatHang = new System.Windows.Forms.Label();
            this.lblTonThap = new System.Windows.Forms.Label();
            this.lblTongNhap = new System.Windows.Forms.Label();
            this.lblTongBan = new System.Windows.Forms.Label();
            this.lblTongTra = new System.Windows.Forms.Label();
            this.lblTitleTongMatHang = new System.Windows.Forms.Label();
            this.lblTitleTonThap = new System.Windows.Forms.Label();
            this.lblTitleTongNhap = new System.Windows.Forms.Label();
            this.lblTitleTongBan = new System.Windows.Forms.Label();
            this.lblTitleTongTra = new System.Windows.Forms.Label();
            this.dgvTonKho = new System.Windows.Forms.DataGridView();
            this.pnlTongMatHang.SuspendLayout();
            this.pnlTonThap.SuspendLayout();
            this.pnlTongNhap.SuspendLayout();
            this.pnlTongBan.SuspendLayout();
            this.pnlTongTra.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonKho)).BeginInit();

            this.SuspendLayout();

            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(35, 75, 125);
            this.lblTieuDe.Location = new System.Drawing.Point(24, 38);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "BÁO CÁO TỒN KHO";

            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Location = new System.Drawing.Point(28, 92);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Text = "Từ ngày:";
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(91, 87);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(130, 23);

            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Location = new System.Drawing.Point(235, 92);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Text = "Đến ngày:";
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(305, 87);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(130, 23);

            this.lblTim.AutoSize = true;
            this.lblTim.Location = new System.Drawing.Point(455, 92);
            this.lblTim.Name = "lblTim";
            this.lblTim.Text = "Mã/tên hàng:";
            this.txtTuKhoa.Location = new System.Drawing.Point(540, 87);
            this.txtTuKhoa.Name = "txtTuKhoa";
            this.txtTuKhoa.Size = new System.Drawing.Size(170, 23);
            this.txtTuKhoa.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTuKhoa_KeyDown);

            this.btnThongKe.BackColor = System.Drawing.Color.FromArgb(35, 105, 170);
            this.btnThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongKe.ForeColor = System.Drawing.Color.White;
            this.btnThongKe.Location = new System.Drawing.Point(725, 83);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(100, 32);
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = false;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);

            this.btnLamMoi.Location = new System.Drawing.Point(835, 83);
            this.btnLamMoi.Name = "btnLamMoi";
            this.btnLamMoi.Size = new System.Drawing.Size(90, 32);
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            this.pnlTongMatHang.BackColor = System.Drawing.Color.FromArgb(226, 240, 255);
            this.pnlTongMatHang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTongMatHang.Controls.Add(this.lblTitleTongMatHang);
            this.pnlTongMatHang.Controls.Add(this.lblTongMatHang);
            this.pnlTongMatHang.Location = new System.Drawing.Point(25, 135);
            this.pnlTongMatHang.Name = "pnlTongMatHang";
            this.pnlTongMatHang.Size = new System.Drawing.Size(195, 82);

            this.pnlTonThap.BackColor = System.Drawing.Color.FromArgb(255, 239, 230);
            this.pnlTonThap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTonThap.Controls.Add(this.lblTitleTonThap);
            this.pnlTonThap.Controls.Add(this.lblTonThap);
            this.pnlTonThap.Location = new System.Drawing.Point(235, 135);
            this.pnlTonThap.Name = "pnlTonThap";
            this.pnlTonThap.Size = new System.Drawing.Size(195, 82);

            this.pnlTongNhap.BackColor = System.Drawing.Color.FromArgb(225, 245, 232);
            this.pnlTongNhap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTongNhap.Controls.Add(this.lblTitleTongNhap);
            this.pnlTongNhap.Controls.Add(this.lblTongNhap);
            this.pnlTongNhap.Location = new System.Drawing.Point(445, 135);
            this.pnlTongNhap.Name = "pnlTongNhap";
            this.pnlTongNhap.Size = new System.Drawing.Size(195, 82);

            this.pnlTongBan.BackColor = System.Drawing.Color.FromArgb(240, 235, 255);
            this.pnlTongBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTongBan.Controls.Add(this.lblTitleTongBan);
            this.pnlTongBan.Controls.Add(this.lblTongBan);
            this.pnlTongBan.Location = new System.Drawing.Point(655, 135);
            this.pnlTongBan.Name = "pnlTongBan";
            this.pnlTongBan.Size = new System.Drawing.Size(195, 82);

            this.pnlTongTra.BackColor = System.Drawing.Color.FromArgb(245, 242, 225);
            this.pnlTongTra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTongTra.Controls.Add(this.lblTitleTongTra);
            this.pnlTongTra.Controls.Add(this.lblTongTra);
            this.pnlTongTra.Location = new System.Drawing.Point(865, 135);
            this.pnlTongTra.Name = "pnlTongTra";
            this.pnlTongTra.Size = new System.Drawing.Size(195, 82);

            this.lblTitleTongMatHang.AutoSize = true;
            this.lblTitleTongMatHang.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTitleTongMatHang.Location = new System.Drawing.Point(10, 10);
            this.lblTitleTongMatHang.Name = "lblTitleTongMatHang";
            this.lblTitleTongMatHang.Text = "TỔNG MẶT HÀNG";

            this.lblTitleTonThap.AutoSize = true;
            this.lblTitleTonThap.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTitleTonThap.Location = new System.Drawing.Point(10, 10);
            this.lblTitleTonThap.Name = "lblTitleTonThap";
            this.lblTitleTonThap.Text = "MẶT HÀNG TỒN THẤP";

            this.lblTitleTongNhap.AutoSize = true;
            this.lblTitleTongNhap.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTitleTongNhap.Location = new System.Drawing.Point(10, 10);
            this.lblTitleTongNhap.Name = "lblTitleTongNhap";
            this.lblTitleTongNhap.Text = "SL NHẬP ĐÃ XÁC NHẬN";

            this.lblTitleTongBan.AutoSize = true;
            this.lblTitleTongBan.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTitleTongBan.Location = new System.Drawing.Point(10, 10);
            this.lblTitleTongBan.Name = "lblTitleTongBan";
            this.lblTitleTongBan.Text = "SL BÁN ĐÃ XÁC NHẬN";

            this.lblTitleTongTra.AutoSize = true;
            this.lblTitleTongTra.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblTitleTongTra.Location = new System.Drawing.Point(10, 10);
            this.lblTitleTongTra.Name = "lblTitleTongTra";
            this.lblTitleTongTra.Text = "SL HÀNG ĐÃ NHẬN TRẢ";

            this.lblTongMatHang.AutoSize = true;
            this.lblTongMatHang.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTongMatHang.Location = new System.Drawing.Point(10, 38);
            this.lblTongMatHang.Name = "lblTongMatHang";
            this.lblTongMatHang.Text = "0";

            this.lblTonThap.AutoSize = true;
            this.lblTonThap.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTonThap.Location = new System.Drawing.Point(10, 38);
            this.lblTonThap.Name = "lblTonThap";
            this.lblTonThap.Text = "0";

            this.lblTongNhap.AutoSize = true;
            this.lblTongNhap.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTongNhap.Location = new System.Drawing.Point(10, 38);
            this.lblTongNhap.Name = "lblTongNhap";
            this.lblTongNhap.Text = "0";

            this.lblTongBan.AutoSize = true;
            this.lblTongBan.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTongBan.Location = new System.Drawing.Point(10, 38);
            this.lblTongBan.Name = "lblTongBan";
            this.lblTongBan.Text = "0";

            this.lblTongTra.AutoSize = true;
            this.lblTongTra.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTongTra.Location = new System.Drawing.Point(10, 38);
            this.lblTongTra.Name = "lblTongTra";
            this.lblTongTra.Text = "0";

            this.dgvTonKho.AllowUserToAddRows = false;
            this.dgvTonKho.AllowUserToDeleteRows = false;
            this.dgvTonKho.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTonKho.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTonKho.BackgroundColor = System.Drawing.Color.White;
            this.dgvTonKho.ColumnHeadersHeight = 36;
            this.dgvTonKho.Location = new System.Drawing.Point(25, 235);
            this.dgvTonKho.MultiSelect = false;
            this.dgvTonKho.Name = "dgvTonKho";
            this.dgvTonKho.ReadOnly = true;
            this.dgvTonKho.RowHeadersVisible = false;
            this.dgvTonKho.RowTemplate.Height = 28;
            this.dgvTonKho.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTonKho.Size = new System.Drawing.Size(1035, 395);

            this.Controls.Add(this.dgvTonKho);
            this.Controls.Add(this.pnlTongTra);
            this.Controls.Add(this.pnlTongBan);
            this.Controls.Add(this.pnlTongNhap);
            this.Controls.Add(this.pnlTonThap);
            this.Controls.Add(this.pnlTongMatHang);
            this.Controls.Add(this.btnLamMoi);
            this.Controls.Add(this.btnThongKe);
            this.Controls.Add(this.txtTuKhoa);
            this.Controls.Add(this.lblTim);
            this.Controls.Add(this.dtpDenNgay);
            this.Controls.Add(this.lblDenNgay);
            this.Controls.Add(this.dtpTuNgay);
            this.Controls.Add(this.lblTuNgay);
            this.Controls.Add(this.lblTieuDe);

            this.pnlTongMatHang.ResumeLayout(false);
            this.pnlTongMatHang.PerformLayout();
            this.pnlTonThap.ResumeLayout(false);
            this.pnlTonThap.PerformLayout();
            this.pnlTongNhap.ResumeLayout(false);
            this.pnlTongNhap.PerformLayout();
            this.pnlTongBan.ResumeLayout(false);
            this.pnlTongBan.PerformLayout();
            this.pnlTongTra.ResumeLayout(false);
            this.pnlTongTra.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonKho)).EndInit();

            this.Controls.Add(this.mnuChinh);
            this.MainMenuStrip = this.mnuChinh;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1085, 680);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "frmBaoCaoTonKho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo tồn kho";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
