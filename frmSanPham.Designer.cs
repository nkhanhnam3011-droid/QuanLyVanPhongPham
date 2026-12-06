namespace QLVanPhongPham
{
    partial class frmSanPham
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
            this.btnLoaiHang = new System.Windows.Forms.Button();
            this.btnDonViTinh = new System.Windows.Forms.Button();
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.lblTuKhoa = new System.Windows.Forms.Label();
            this.txtTuKhoa = new System.Windows.Forms.TextBox();
            this.lblLocLoai = new System.Windows.Forms.Label();
            this.cboLocLoaiHang = new System.Windows.Forms.ComboBox();
            this.lblLocTrangThai = new System.Windows.Forms.Label();
            this.cboLocTrangThai = new System.Windows.Forms.ComboBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnHienThiTatCa = new System.Windows.Forms.Button();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMaHang = new System.Windows.Forms.Label();
            this.txtMaHang = new System.Windows.Forms.TextBox();
            this.lblTenHang = new System.Windows.Forms.Label();
            this.txtTenHang = new System.Windows.Forms.TextBox();
            this.lblLoaiHang = new System.Windows.Forms.Label();
            this.cboLoaiHang = new System.Windows.Forms.ComboBox();
            this.lblDonViTinh = new System.Windows.Forms.Label();
            this.cboDonViTinh = new System.Windows.Forms.ComboBox();
            this.lblGiaBan = new System.Windows.Forms.Label();
            this.txtGiaBan = new System.Windows.Forms.TextBox();
            this.lblSoLuongTon = new System.Windows.Forms.Label();
            this.txtSoLuongTon = new System.Windows.Forms.TextBox();
            this.lblMucTon = new System.Windows.Forms.Label();
            this.txtMucTonToiThieu = new System.Windows.Forms.TextBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.chkDangSuDung = new System.Windows.Forms.CheckBox();
            this.dgvHangHoa = new System.Windows.Forms.DataGridView();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnNgungKichHoat = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnBoQua = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();

            this.grpTimKiem.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHangHoa)).BeginInit();
            this.SuspendLayout();
            //
            // btnLoaiHang
            //
            this.btnLoaiHang.Name = "btnLoaiHang";
            this.btnLoaiHang.Location = new System.Drawing.Point(12, 10);
            this.btnLoaiHang.Size = new System.Drawing.Size(160, 32);
            this.btnLoaiHang.Text = "Quản lý Loại hàng";
            this.btnLoaiHang.Click += new System.EventHandler(this.btnLoaiHang_Click);
            //
            // btnDonViTinh
            //
            this.btnDonViTinh.Name = "btnDonViTinh";
            this.btnDonViTinh.Location = new System.Drawing.Point(182, 10);
            this.btnDonViTinh.Size = new System.Drawing.Size(160, 32);
            this.btnDonViTinh.Text = "Quản lý Đơn vị tính";
            this.btnDonViTinh.Click += new System.EventHandler(this.btnDonViTinh_Click);
            //
            // grpTimKiem
            //
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Location = new System.Drawing.Point(12, 50);
            this.grpTimKiem.Size = new System.Drawing.Size(976, 70);
            this.grpTimKiem.Text = "Tìm kiếm và lọc";
            this.grpTimKiem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblTuKhoa
            //
            this.lblTuKhoa.Name = "lblTuKhoa";
            this.lblTuKhoa.Location = new System.Drawing.Point(16, 32);
            this.lblTuKhoa.AutoSize = true;
            this.lblTuKhoa.Text = "Từ khóa (mã/tên):";
            //
            // txtTuKhoa
            //
            this.txtTuKhoa.Name = "txtTuKhoa";
            this.txtTuKhoa.Location = new System.Drawing.Point(140, 29);
            this.txtTuKhoa.Size = new System.Drawing.Size(150, 25);
            //
            // lblLocLoai
            //
            this.lblLocLoai.Name = "lblLocLoai";
            this.lblLocLoai.Location = new System.Drawing.Point(310, 32);
            this.lblLocLoai.AutoSize = true;
            this.lblLocLoai.Text = "Loại hàng:";
            //
            // cboLocLoaiHang
            //
            this.cboLocLoaiHang.Name = "cboLocLoaiHang";
            this.cboLocLoaiHang.Location = new System.Drawing.Point(385, 29);
            this.cboLocLoaiHang.Size = new System.Drawing.Size(150, 25);
            this.cboLocLoaiHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            //
            // lblLocTrangThai
            //
            this.lblLocTrangThai.Name = "lblLocTrangThai";
            this.lblLocTrangThai.Location = new System.Drawing.Point(550, 32);
            this.lblLocTrangThai.AutoSize = true;
            this.lblLocTrangThai.Text = "Trạng thái:";
            //
            // cboLocTrangThai
            //
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.Location = new System.Drawing.Point(625, 29);
            this.cboLocTrangThai.Size = new System.Drawing.Size(120, 25);
            this.cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "Đang sử dụng", "Ngừng sử dụng" });
            //
            // btnTimKiem
            //
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Location = new System.Drawing.Point(755, 24);
            this.btnTimKiem.Size = new System.Drawing.Size(90, 32);
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            //
            // btnHienThiTatCa
            //
            this.btnHienThiTatCa.Name = "btnHienThiTatCa";
            this.btnHienThiTatCa.Location = new System.Drawing.Point(850, 24);
            this.btnHienThiTatCa.Size = new System.Drawing.Size(116, 32);
            this.btnHienThiTatCa.Text = "Hiển thị toàn bộ";
            this.btnHienThiTatCa.Click += new System.EventHandler(this.btnHienThiTatCa_Click);
            //
            // grpThongTin
            //
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Location = new System.Drawing.Point(12, 130);
            this.grpThongTin.Size = new System.Drawing.Size(976, 150);
            this.grpThongTin.Text = "Thông tin sản phẩm";
            this.grpThongTin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblMaHang
            //
            this.lblMaHang.Name = "lblMaHang";
            this.lblMaHang.Location = new System.Drawing.Point(16, 34);
            this.lblMaHang.AutoSize = true;
            this.lblMaHang.Text = "Mã hàng:";
            //
            // txtMaHang
            //
            this.txtMaHang.Name = "txtMaHang";
            this.txtMaHang.Location = new System.Drawing.Point(135, 31);
            this.txtMaHang.Size = new System.Drawing.Size(150, 25);
            this.txtMaHang.MaxLength = 20;
            this.txtMaHang.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            //
            // lblTenHang
            //
            this.lblTenHang.Name = "lblTenHang";
            this.lblTenHang.Location = new System.Drawing.Point(310, 34);
            this.lblTenHang.AutoSize = true;
            this.lblTenHang.Text = "Tên hàng:";
            //
            // txtTenHang
            //
            this.txtTenHang.Name = "txtTenHang";
            this.txtTenHang.Location = new System.Drawing.Point(385, 31);
            this.txtTenHang.Size = new System.Drawing.Size(300, 25);
            this.txtTenHang.MaxLength = 150;
            //
            // lblLoaiHang
            //
            this.lblLoaiHang.Name = "lblLoaiHang";
            this.lblLoaiHang.Location = new System.Drawing.Point(710, 34);
            this.lblLoaiHang.AutoSize = true;
            this.lblLoaiHang.Text = "Loại hàng:";
            //
            // cboLoaiHang
            //
            this.cboLoaiHang.Name = "cboLoaiHang";
            this.cboLoaiHang.Location = new System.Drawing.Point(790, 31);
            this.cboLoaiHang.Size = new System.Drawing.Size(170, 25);
            this.cboLoaiHang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            //
            // lblDonViTinh
            //
            this.lblDonViTinh.Name = "lblDonViTinh";
            this.lblDonViTinh.Location = new System.Drawing.Point(16, 74);
            this.lblDonViTinh.AutoSize = true;
            this.lblDonViTinh.Text = "Đơn vị tính:";
            //
            // cboDonViTinh
            //
            this.cboDonViTinh.Name = "cboDonViTinh";
            this.cboDonViTinh.Location = new System.Drawing.Point(135, 71);
            this.cboDonViTinh.Size = new System.Drawing.Size(150, 25);
            this.cboDonViTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            //
            // lblGiaBan
            //
            this.lblGiaBan.Name = "lblGiaBan";
            this.lblGiaBan.Location = new System.Drawing.Point(310, 74);
            this.lblGiaBan.AutoSize = true;
            this.lblGiaBan.Text = "Giá bán:";
            //
            // txtGiaBan
            //
            this.txtGiaBan.Name = "txtGiaBan";
            this.txtGiaBan.Location = new System.Drawing.Point(385, 71);
            this.txtGiaBan.Size = new System.Drawing.Size(150, 25);
            this.txtGiaBan.MaxLength = 12;
            this.txtGiaBan.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // lblSoLuongTon
            //
            this.lblSoLuongTon.Name = "lblSoLuongTon";
            this.lblSoLuongTon.Location = new System.Drawing.Point(560, 74);
            this.lblSoLuongTon.AutoSize = true;
            this.lblSoLuongTon.Text = "Số lượng tồn:";
            //
            // txtSoLuongTon
            //
            this.txtSoLuongTon.Name = "txtSoLuongTon";
            this.txtSoLuongTon.Location = new System.Drawing.Point(665, 71);
            this.txtSoLuongTon.Size = new System.Drawing.Size(100, 25);
            this.txtSoLuongTon.ReadOnly = true;
            this.txtSoLuongTon.TabStop = false;
            this.txtSoLuongTon.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // lblMucTon
            //
            this.lblMucTon.Name = "lblMucTon";
            this.lblMucTon.Location = new System.Drawing.Point(16, 114);
            this.lblMucTon.AutoSize = true;
            this.lblMucTon.Text = "Mức tồn tối thiểu:";
            //
            // txtMucTonToiThieu
            //
            this.txtMucTonToiThieu.Name = "txtMucTonToiThieu";
            this.txtMucTonToiThieu.Location = new System.Drawing.Point(135, 111);
            this.txtMucTonToiThieu.Size = new System.Drawing.Size(150, 25);
            this.txtMucTonToiThieu.MaxLength = 6;
            this.txtMucTonToiThieu.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // lblTrangThai
            //
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Location = new System.Drawing.Point(310, 114);
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Text = "Trạng thái:";
            //
            // chkDangSuDung
            //
            this.chkDangSuDung.Name = "chkDangSuDung";
            this.chkDangSuDung.Location = new System.Drawing.Point(385, 113);
            this.chkDangSuDung.Size = new System.Drawing.Size(140, 24);
            this.chkDangSuDung.Text = "Đang sử dụng";
            this.chkDangSuDung.Enabled = false;
            //
            // dgvHangHoa
            //
            this.dgvHangHoa.Name = "dgvHangHoa";
            this.dgvHangHoa.Location = new System.Drawing.Point(12, 290);
            this.dgvHangHoa.Size = new System.Drawing.Size(976, 322);
            this.dgvHangHoa.AllowUserToAddRows = false;
            this.dgvHangHoa.AllowUserToDeleteRows = false;
            this.dgvHangHoa.ReadOnly = true;
            this.dgvHangHoa.MultiSelect = false;
            this.dgvHangHoa.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHangHoa.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHangHoa.RowHeadersVisible = false;
            this.dgvHangHoa.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvHangHoa.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            //
            // btnThem
            //
            this.btnThem.Name = "btnThem";
            this.btnThem.Location = new System.Drawing.Point(12, 626);
            this.btnThem.Size = new System.Drawing.Size(95, 36);
            this.btnThem.Text = "Thêm";
            this.btnThem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // btnSua
            //
            this.btnSua.Name = "btnSua";
            this.btnSua.Location = new System.Drawing.Point(117, 626);
            this.btnSua.Size = new System.Drawing.Size(95, 36);
            this.btnSua.Text = "Sửa";
            this.btnSua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            //
            // btnXoa
            //
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Location = new System.Drawing.Point(222, 626);
            this.btnXoa.Size = new System.Drawing.Size(95, 36);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // btnNgungKichHoat
            //
            this.btnNgungKichHoat.Name = "btnNgungKichHoat";
            this.btnNgungKichHoat.Location = new System.Drawing.Point(327, 626);
            this.btnNgungKichHoat.Size = new System.Drawing.Size(135, 36);
            this.btnNgungKichHoat.Text = "Ngừng / Kích hoạt";
            this.btnNgungKichHoat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNgungKichHoat.Click += new System.EventHandler(this.btnNgungKichHoat_Click);
            //
            // btnLuu
            //
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Location = new System.Drawing.Point(472, 626);
            this.btnLuu.Size = new System.Drawing.Size(95, 36);
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            //
            // btnBoQua
            //
            this.btnBoQua.Name = "btnBoQua";
            this.btnBoQua.Location = new System.Drawing.Point(577, 626);
            this.btnBoQua.Size = new System.Drawing.Size(95, 36);
            this.btnBoQua.Text = "Bỏ qua";
            this.btnBoQua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBoQua.Click += new System.EventHandler(this.btnBoQua_Click);
            //
            // btnDong
            //
            this.btnDong.Name = "btnDong";
            this.btnDong.Location = new System.Drawing.Point(682, 626);
            this.btnDong.Size = new System.Drawing.Size(95, 36);
            this.btnDong.Text = "Đóng";
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            this.btnLoaiHang.TabIndex = 0;
            this.btnDonViTinh.TabIndex = 1;
            this.grpTimKiem.TabIndex = 2;
            this.lblTuKhoa.TabIndex = 3;
            this.txtTuKhoa.TabIndex = 4;
            this.lblLocLoai.TabIndex = 5;
            this.cboLocLoaiHang.TabIndex = 6;
            this.lblLocTrangThai.TabIndex = 7;
            this.cboLocTrangThai.TabIndex = 8;
            this.btnTimKiem.TabIndex = 9;
            this.btnHienThiTatCa.TabIndex = 10;
            this.grpThongTin.TabIndex = 11;
            this.lblMaHang.TabIndex = 12;
            this.txtMaHang.TabIndex = 13;
            this.lblTenHang.TabIndex = 14;
            this.txtTenHang.TabIndex = 15;
            this.lblLoaiHang.TabIndex = 16;
            this.cboLoaiHang.TabIndex = 17;
            this.lblDonViTinh.TabIndex = 18;
            this.cboDonViTinh.TabIndex = 19;
            this.lblGiaBan.TabIndex = 20;
            this.txtGiaBan.TabIndex = 21;
            this.lblSoLuongTon.TabIndex = 22;
            this.txtSoLuongTon.TabIndex = 23;
            this.lblMucTon.TabIndex = 24;
            this.txtMucTonToiThieu.TabIndex = 25;
            this.lblTrangThai.TabIndex = 26;
            this.chkDangSuDung.TabIndex = 27;
            this.dgvHangHoa.TabIndex = 28;
            this.btnThem.TabIndex = 29;
            this.btnSua.TabIndex = 30;
            this.btnXoa.TabIndex = 31;
            this.btnNgungKichHoat.TabIndex = 32;
            this.btnLuu.TabIndex = 33;
            this.btnBoQua.TabIndex = 34;
            this.btnDong.TabIndex = 35;
            //
            // frmSanPham
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 676);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "frmSanPham";
            this.Text = "Quản lý văn phòng phẩm";
            this.MinimumSize = new System.Drawing.Size(1016, 715);
            this.Controls.Add(this.btnLoaiHang);
            this.Controls.Add(this.btnDonViTinh);
            this.Controls.Add(this.grpTimKiem);
            this.grpTimKiem.Controls.Add(this.lblTuKhoa);
            this.grpTimKiem.Controls.Add(this.txtTuKhoa);
            this.grpTimKiem.Controls.Add(this.lblLocLoai);
            this.grpTimKiem.Controls.Add(this.cboLocLoaiHang);
            this.grpTimKiem.Controls.Add(this.lblLocTrangThai);
            this.grpTimKiem.Controls.Add(this.cboLocTrangThai);
            this.grpTimKiem.Controls.Add(this.btnTimKiem);
            this.grpTimKiem.Controls.Add(this.btnHienThiTatCa);
            this.Controls.Add(this.grpThongTin);
            this.grpThongTin.Controls.Add(this.lblMaHang);
            this.grpThongTin.Controls.Add(this.txtMaHang);
            this.grpThongTin.Controls.Add(this.lblTenHang);
            this.grpThongTin.Controls.Add(this.txtTenHang);
            this.grpThongTin.Controls.Add(this.lblLoaiHang);
            this.grpThongTin.Controls.Add(this.cboLoaiHang);
            this.grpThongTin.Controls.Add(this.lblDonViTinh);
            this.grpThongTin.Controls.Add(this.cboDonViTinh);
            this.grpThongTin.Controls.Add(this.lblGiaBan);
            this.grpThongTin.Controls.Add(this.txtGiaBan);
            this.grpThongTin.Controls.Add(this.lblSoLuongTon);
            this.grpThongTin.Controls.Add(this.txtSoLuongTon);
            this.grpThongTin.Controls.Add(this.lblMucTon);
            this.grpThongTin.Controls.Add(this.txtMucTonToiThieu);
            this.grpThongTin.Controls.Add(this.lblTrangThai);
            this.grpThongTin.Controls.Add(this.chkDangSuDung);
            this.Controls.Add(this.dgvHangHoa);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnNgungKichHoat);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnBoQua);
            this.Controls.Add(this.btnDong);
            this.Load += new System.EventHandler(this.frmSanPham_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmSanPham_FormClosing);
            this.txtTuKhoa.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTuKhoa_KeyDown);
            this.txtMaHang.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMaHang_KeyPress);
            this.txtGiaBan.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.SoNguyen_KeyPress);
            this.txtMucTonToiThieu.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.SoNguyen_KeyPress);
            this.dgvHangHoa.SelectionChanged += new System.EventHandler(this.dgvHangHoa_SelectionChanged);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHangHoa)).EndInit();
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnLoaiHang;
        private System.Windows.Forms.Button btnDonViTinh;
        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.Label lblTuKhoa;
        private System.Windows.Forms.TextBox txtTuKhoa;
        private System.Windows.Forms.Label lblLocLoai;
        private System.Windows.Forms.ComboBox cboLocLoaiHang;
        private System.Windows.Forms.Label lblLocTrangThai;
        private System.Windows.Forms.ComboBox cboLocTrangThai;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnHienThiTatCa;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMaHang;
        private System.Windows.Forms.TextBox txtMaHang;
        private System.Windows.Forms.Label lblTenHang;
        private System.Windows.Forms.TextBox txtTenHang;
        private System.Windows.Forms.Label lblLoaiHang;
        private System.Windows.Forms.ComboBox cboLoaiHang;
        private System.Windows.Forms.Label lblDonViTinh;
        private System.Windows.Forms.ComboBox cboDonViTinh;
        private System.Windows.Forms.Label lblGiaBan;
        private System.Windows.Forms.TextBox txtGiaBan;
        private System.Windows.Forms.Label lblSoLuongTon;
        private System.Windows.Forms.TextBox txtSoLuongTon;
        private System.Windows.Forms.Label lblMucTon;
        private System.Windows.Forms.TextBox txtMucTonToiThieu;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.CheckBox chkDangSuDung;
        private System.Windows.Forms.DataGridView dgvHangHoa;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnNgungKichHoat;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnBoQua;
        private System.Windows.Forms.Button btnDong;
    }
}
