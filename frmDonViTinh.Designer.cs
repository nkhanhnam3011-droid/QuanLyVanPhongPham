namespace QLVanPhongPham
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
            this.grpTimKiem = new System.Windows.Forms.GroupBox();
            this.lblTuKhoa = new System.Windows.Forms.Label();
            this.txtTuKhoa = new System.Windows.Forms.TextBox();
            this.lblLocTrangThai = new System.Windows.Forms.Label();
            this.cboLocTrangThai = new System.Windows.Forms.ComboBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnHienThiTatCa = new System.Windows.Forms.Button();
            this.grpThongTin = new System.Windows.Forms.GroupBox();
            this.lblMa = new System.Windows.Forms.Label();
            this.txtMaDVT = new System.Windows.Forms.TextBox();
            this.lblTen = new System.Windows.Forms.Label();
            this.txtTenDVT = new System.Windows.Forms.TextBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.chkDangSuDung = new System.Windows.Forms.CheckBox();
            this.dgvDonViTinh = new System.Windows.Forms.DataGridView();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnNgungKichHoat = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnBoQua = new System.Windows.Forms.Button();
            this.btnDong = new System.Windows.Forms.Button();

            this.grpTimKiem.SuspendLayout();
            this.grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDonViTinh)).BeginInit();
            this.SuspendLayout();
            //
            // grpTimKiem
            //
            this.grpTimKiem.Name = "grpTimKiem";
            this.grpTimKiem.Location = new System.Drawing.Point(12, 12);
            this.grpTimKiem.Size = new System.Drawing.Size(736, 70);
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
            this.txtTuKhoa.Location = new System.Drawing.Point(135, 29);
            this.txtTuKhoa.Size = new System.Drawing.Size(160, 25);
            //
            // lblLocTrangThai
            //
            this.lblLocTrangThai.Name = "lblLocTrangThai";
            this.lblLocTrangThai.Location = new System.Drawing.Point(310, 32);
            this.lblLocTrangThai.AutoSize = true;
            this.lblLocTrangThai.Text = "Trạng thái:";
            //
            // cboLocTrangThai
            //
            this.cboLocTrangThai.Name = "cboLocTrangThai";
            this.cboLocTrangThai.Location = new System.Drawing.Point(385, 29);
            this.cboLocTrangThai.Size = new System.Drawing.Size(120, 25);
            this.cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "Đang sử dụng", "Ngừng sử dụng" });
            //
            // btnTimKiem
            //
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Location = new System.Drawing.Point(515, 24);
            this.btnTimKiem.Size = new System.Drawing.Size(90, 32);
            this.btnTimKiem.Text = "Tìm kiếm";
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            //
            // btnHienThiTatCa
            //
            this.btnHienThiTatCa.Name = "btnHienThiTatCa";
            this.btnHienThiTatCa.Location = new System.Drawing.Point(610, 24);
            this.btnHienThiTatCa.Size = new System.Drawing.Size(116, 32);
            this.btnHienThiTatCa.Text = "Hiển thị toàn bộ";
            this.btnHienThiTatCa.Click += new System.EventHandler(this.btnHienThiTatCa_Click);
            //
            // grpThongTin
            //
            this.grpThongTin.Name = "grpThongTin";
            this.grpThongTin.Location = new System.Drawing.Point(12, 92);
            this.grpThongTin.Size = new System.Drawing.Size(736, 112);
            this.grpThongTin.Text = "Thông tin đơn vị tính";
            this.grpThongTin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            //
            // lblMa
            //
            this.lblMa.Name = "lblMa";
            this.lblMa.Location = new System.Drawing.Point(16, 36);
            this.lblMa.AutoSize = true;
            this.lblMa.Text = "Mã ĐVT:";
            //
            // txtMaDVT
            //
            this.txtMaDVT.Name = "txtMaDVT";
            this.txtMaDVT.Location = new System.Drawing.Point(100, 33);
            this.txtMaDVT.Size = new System.Drawing.Size(150, 25);
            this.txtMaDVT.MaxLength = 20;
            this.txtMaDVT.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            //
            // lblTen
            //
            this.lblTen.Name = "lblTen";
            this.lblTen.Location = new System.Drawing.Point(280, 36);
            this.lblTen.AutoSize = true;
            this.lblTen.Text = "Tên ĐVT:";
            //
            // txtTenDVT
            //
            this.txtTenDVT.Name = "txtTenDVT";
            this.txtTenDVT.Location = new System.Drawing.Point(365, 33);
            this.txtTenDVT.Size = new System.Drawing.Size(345, 25);
            this.txtTenDVT.MaxLength = 50;
            //
            // lblTrangThai
            //
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Location = new System.Drawing.Point(16, 74);
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.Text = "Trạng thái:";
            //
            // chkDangSuDung
            //
            this.chkDangSuDung.Name = "chkDangSuDung";
            this.chkDangSuDung.Location = new System.Drawing.Point(100, 73);
            this.chkDangSuDung.Size = new System.Drawing.Size(140, 24);
            this.chkDangSuDung.Text = "Đang sử dụng";
            this.chkDangSuDung.Enabled = false;
            //
            // dgvDonViTinh
            //
            this.dgvDonViTinh.Name = "dgvDonViTinh";
            this.dgvDonViTinh.Location = new System.Drawing.Point(12, 214);
            this.dgvDonViTinh.Size = new System.Drawing.Size(736, 280);
            this.dgvDonViTinh.AllowUserToAddRows = false;
            this.dgvDonViTinh.AllowUserToDeleteRows = false;
            this.dgvDonViTinh.ReadOnly = true;
            this.dgvDonViTinh.MultiSelect = false;
            this.dgvDonViTinh.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDonViTinh.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDonViTinh.RowHeadersVisible = false;
            this.dgvDonViTinh.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvDonViTinh.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            //
            // btnThem
            //
            this.btnThem.Name = "btnThem";
            this.btnThem.Location = new System.Drawing.Point(12, 508);
            this.btnThem.Size = new System.Drawing.Size(95, 36);
            this.btnThem.Text = "Thêm";
            this.btnThem.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // btnSua
            //
            this.btnSua.Name = "btnSua";
            this.btnSua.Location = new System.Drawing.Point(117, 508);
            this.btnSua.Size = new System.Drawing.Size(95, 36);
            this.btnSua.Text = "Sửa";
            this.btnSua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            //
            // btnXoa
            //
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Location = new System.Drawing.Point(222, 508);
            this.btnXoa.Size = new System.Drawing.Size(95, 36);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            //
            // btnNgungKichHoat
            //
            this.btnNgungKichHoat.Name = "btnNgungKichHoat";
            this.btnNgungKichHoat.Location = new System.Drawing.Point(327, 508);
            this.btnNgungKichHoat.Size = new System.Drawing.Size(135, 36);
            this.btnNgungKichHoat.Text = "Ngừng / Kích hoạt";
            this.btnNgungKichHoat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNgungKichHoat.Click += new System.EventHandler(this.btnNgungKichHoat_Click);
            //
            // btnLuu
            //
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Location = new System.Drawing.Point(472, 508);
            this.btnLuu.Size = new System.Drawing.Size(95, 36);
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            //
            // btnBoQua
            //
            this.btnBoQua.Name = "btnBoQua";
            this.btnBoQua.Location = new System.Drawing.Point(577, 508);
            this.btnBoQua.Size = new System.Drawing.Size(95, 36);
            this.btnBoQua.Text = "Bỏ qua";
            this.btnBoQua.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnBoQua.Click += new System.EventHandler(this.btnBoQua_Click);
            //
            // btnDong
            //
            this.btnDong.Name = "btnDong";
            this.btnDong.Location = new System.Drawing.Point(682, 508);
            this.btnDong.Size = new System.Drawing.Size(66, 36);
            this.btnDong.Text = "Đóng";
            this.btnDong.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnDong.Click += new System.EventHandler(this.btnDong_Click);
            this.grpTimKiem.TabIndex = 0;
            this.lblTuKhoa.TabIndex = 1;
            this.txtTuKhoa.TabIndex = 2;
            this.lblLocTrangThai.TabIndex = 3;
            this.cboLocTrangThai.TabIndex = 4;
            this.btnTimKiem.TabIndex = 5;
            this.btnHienThiTatCa.TabIndex = 6;
            this.grpThongTin.TabIndex = 7;
            this.lblMa.TabIndex = 8;
            this.txtMaDVT.TabIndex = 9;
            this.lblTen.TabIndex = 10;
            this.txtTenDVT.TabIndex = 11;
            this.lblTrangThai.TabIndex = 12;
            this.chkDangSuDung.TabIndex = 13;
            this.dgvDonViTinh.TabIndex = 14;
            this.btnThem.TabIndex = 15;
            this.btnSua.TabIndex = 16;
            this.btnXoa.TabIndex = 17;
            this.btnNgungKichHoat.TabIndex = 18;
            this.btnLuu.TabIndex = 19;
            this.btnBoQua.TabIndex = 20;
            this.btnDong.TabIndex = 21;
            //
            // frmDonViTinh
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 560);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "frmDonViTinh";
            this.Text = "Quản lý đơn vị tính";
            this.MinimumSize = new System.Drawing.Size(776, 599);
            this.Controls.Add(this.grpTimKiem);
            this.grpTimKiem.Controls.Add(this.lblTuKhoa);
            this.grpTimKiem.Controls.Add(this.txtTuKhoa);
            this.grpTimKiem.Controls.Add(this.lblLocTrangThai);
            this.grpTimKiem.Controls.Add(this.cboLocTrangThai);
            this.grpTimKiem.Controls.Add(this.btnTimKiem);
            this.grpTimKiem.Controls.Add(this.btnHienThiTatCa);
            this.Controls.Add(this.grpThongTin);
            this.grpThongTin.Controls.Add(this.lblMa);
            this.grpThongTin.Controls.Add(this.txtMaDVT);
            this.grpThongTin.Controls.Add(this.lblTen);
            this.grpThongTin.Controls.Add(this.txtTenDVT);
            this.grpThongTin.Controls.Add(this.lblTrangThai);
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
            this.grpTimKiem.ResumeLayout(false);
            this.grpTimKiem.PerformLayout();
            this.grpThongTin.ResumeLayout(false);
            this.grpThongTin.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpTimKiem;
        private System.Windows.Forms.Label lblTuKhoa;
        private System.Windows.Forms.TextBox txtTuKhoa;
        private System.Windows.Forms.Label lblLocTrangThai;
        private System.Windows.Forms.ComboBox cboLocTrangThai;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnHienThiTatCa;
        private System.Windows.Forms.GroupBox grpThongTin;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.TextBox txtMaDVT;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTenDVT;
        private System.Windows.Forms.Label lblTrangThai;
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
