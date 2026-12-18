namespace QuanLyVanPhongPham.Forms
{
    partial class frmBaoCaoDoanhThu
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTieuDe, lblTuNgay, lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay, dtpDenNgay;
        private System.Windows.Forms.Button btnThongKe, btnHomNay;
        private System.Windows.Forms.Panel pnlTongBan, pnlTongHoan, pnlDoanhThuThuan, pnlSoDon;
        private System.Windows.Forms.Label lblTongBan, lblTongHoan, lblDoanhThuThuan, lblSoDon;
        private System.Windows.Forms.DataGridView dgvBaoCao;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.btnHomNay = new System.Windows.Forms.Button();
            this.pnlTongBan = new System.Windows.Forms.Panel();
            this.pnlTongHoan = new System.Windows.Forms.Panel();
            this.pnlDoanhThuThuan = new System.Windows.Forms.Panel();
            this.pnlSoDon = new System.Windows.Forms.Panel();
            this.lblTongBan = new System.Windows.Forms.Label();
            this.lblTongHoan = new System.Windows.Forms.Label();
            this.lblDoanhThuThuan = new System.Windows.Forms.Label();
            this.lblSoDon = new System.Windows.Forms.Label();
            this.dgvBaoCao = new System.Windows.Forms.DataGridView();
            this.pnlTongBan.SuspendLayout();
            this.pnlTongHoan.SuspendLayout();
            this.pnlDoanhThuThuan.SuspendLayout();
            this.pnlSoDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(35, 75, 125);
            this.lblTieuDe.Location = new System.Drawing.Point(24, 20);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(281, 31);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "BÁO CÁO DOANH THU";
            // 
            // lblTuNgay
            // 
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Location = new System.Drawing.Point(28, 77);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Size = new System.Drawing.Size(49, 15);
            this.lblTuNgay.TabIndex = 1;
            this.lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(91, 72);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(135, 23);
            this.dtpTuNgay.TabIndex = 2;
            // 
            // lblDenNgay
            // 
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Location = new System.Drawing.Point(250, 77);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Size = new System.Drawing.Size(56, 15);
            this.lblDenNgay.TabIndex = 3;
            this.lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(320, 72);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(135, 23);
            this.dtpDenNgay.TabIndex = 4;
            // 
            // btnThongKe
            // 
            this.btnThongKe.BackColor = System.Drawing.Color.FromArgb(35, 105, 170);
            this.btnThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongKe.ForeColor = System.Drawing.Color.White;
            this.btnThongKe.Location = new System.Drawing.Point(480, 68);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(105, 32);
            this.btnThongKe.TabIndex = 5;
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = false;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // btnHomNay
            // 
            this.btnHomNay.Location = new System.Drawing.Point(595, 68);
            this.btnHomNay.Name = "btnHomNay";
            this.btnHomNay.Size = new System.Drawing.Size(140, 32);
            this.btnHomNay.TabIndex = 6;
            this.btnHomNay.Text = "30 ngày gần nhất";
            this.btnHomNay.UseVisualStyleBackColor = true;
            this.btnHomNay.Click += new System.EventHandler(this.btnHomNay_Click);
            // 
            // Cards
            // 
            this.pnlTongBan.BackColor = System.Drawing.Color.FromArgb(226, 240, 255);
            this.pnlTongBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTongBan.Controls.Add(this.lblTongBan);
            this.pnlTongBan.Location = new System.Drawing.Point(28, 125);
            this.pnlTongBan.Name = "pnlTongBan";
            this.pnlTongBan.Size = new System.Drawing.Size(245, 82);
            this.pnlTongBan.TabIndex = 7;
            this.pnlTongHoan.BackColor = System.Drawing.Color.FromArgb(255, 239, 230);
            this.pnlTongHoan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTongHoan.Controls.Add(this.lblTongHoan);
            this.pnlTongHoan.Location = new System.Drawing.Point(285, 125);
            this.pnlTongHoan.Name = "pnlTongHoan";
            this.pnlTongHoan.Size = new System.Drawing.Size(245, 82);
            this.pnlTongHoan.TabIndex = 8;
            this.pnlDoanhThuThuan.BackColor = System.Drawing.Color.FromArgb(225, 245, 232);
            this.pnlDoanhThuThuan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDoanhThuThuan.Controls.Add(this.lblDoanhThuThuan);
            this.pnlDoanhThuThuan.Location = new System.Drawing.Point(542, 125);
            this.pnlDoanhThuThuan.Name = "pnlDoanhThuThuan";
            this.pnlDoanhThuThuan.Size = new System.Drawing.Size(245, 82);
            this.pnlDoanhThuThuan.TabIndex = 9;
            this.pnlSoDon.BackColor = System.Drawing.Color.FromArgb(240, 235, 255);
            this.pnlSoDon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSoDon.Controls.Add(this.lblSoDon);
            this.pnlSoDon.Location = new System.Drawing.Point(799, 125);
            this.pnlSoDon.Name = "pnlSoDon";
            this.pnlSoDon.Size = new System.Drawing.Size(245, 82);
            this.pnlSoDon.TabIndex = 10;
            // 
            // Card titles
            this.pnlTongBan.Controls.Add(new System.Windows.Forms.Label { Text = "TỔNG TIỀN BÁN", AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.DimGray, Location = new System.Drawing.Point(12, 9) });
            this.pnlTongHoan.Controls.Add(new System.Windows.Forms.Label { Text = "TIỀN ĐÃ HOÀN", AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.DimGray, Location = new System.Drawing.Point(12, 9) });
            this.pnlDoanhThuThuan.Controls.Add(new System.Windows.Forms.Label { Text = "DOANH THU THUẦN", AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.DimGray, Location = new System.Drawing.Point(12, 9) });
            this.pnlSoDon.Controls.Add(new System.Windows.Forms.Label { Text = "SỐ ĐƠN ĐÃ XÁC NHẬN", AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold), ForeColor = System.Drawing.Color.DimGray, Location = new System.Drawing.Point(12, 9) });
            // Card labels
            // 
            this.lblTongBan.AutoSize = true;
            this.lblTongBan.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTongBan.Location = new System.Drawing.Point(12, 28);
            this.lblTongBan.Name = "lblTongBan";
            this.lblTongBan.Size = new System.Drawing.Size(24, 28);
            this.lblTongBan.TabIndex = 0;
            this.lblTongBan.Text = "0";
            this.lblTongHoan.AutoSize = true;
            this.lblTongHoan.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTongHoan.Location = new System.Drawing.Point(12, 28);
            this.lblTongHoan.Name = "lblTongHoan";
            this.lblTongHoan.Size = new System.Drawing.Size(24, 28);
            this.lblTongHoan.TabIndex = 0;
            this.lblTongHoan.Text = "0";
            this.lblDoanhThuThuan.AutoSize = true;
            this.lblDoanhThuThuan.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblDoanhThuThuan.Location = new System.Drawing.Point(12, 28);
            this.lblDoanhThuThuan.Name = "lblDoanhThuThuan";
            this.lblDoanhThuThuan.Size = new System.Drawing.Size(24, 28);
            this.lblDoanhThuThuan.TabIndex = 0;
            this.lblDoanhThuThuan.Text = "0";
            this.lblSoDon.AutoSize = true;
            this.lblSoDon.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblSoDon.Location = new System.Drawing.Point(12, 28);
            this.lblSoDon.Name = "lblSoDon";
            this.lblSoDon.Size = new System.Drawing.Size(24, 28);
            this.lblSoDon.TabIndex = 0;
            this.lblSoDon.Text = "0";
            // 
            // dgvBaoCao
            // 
            this.dgvBaoCao.AllowUserToAddRows = false;
            this.dgvBaoCao.AllowUserToDeleteRows = false;
            this.dgvBaoCao.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBaoCao.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBaoCao.BackgroundColor = System.Drawing.Color.White;
            this.dgvBaoCao.ColumnHeadersHeight = 36;
            this.dgvBaoCao.Location = new System.Drawing.Point(28, 225);
            this.dgvBaoCao.MultiSelect = false;
            this.dgvBaoCao.Name = "dgvBaoCao";
            this.dgvBaoCao.ReadOnly = true;
            this.dgvBaoCao.RowHeadersVisible = false;
            this.dgvBaoCao.RowTemplate.Height = 28;
            this.dgvBaoCao.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBaoCao.Size = new System.Drawing.Size(1016, 405);
            this.dgvBaoCao.TabIndex = 11;
            // 
            // frmBaoCaoDoanhThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1075, 660);
            this.Controls.Add(this.dgvBaoCao);
            this.Controls.Add(this.pnlSoDon);
            this.Controls.Add(this.pnlDoanhThuThuan);
            this.Controls.Add(this.pnlTongHoan);
            this.Controls.Add(this.pnlTongBan);
            this.Controls.Add(this.btnHomNay);
            this.Controls.Add(this.btnThongKe);
            this.Controls.Add(this.dtpDenNgay);
            this.Controls.Add(this.lblDenNgay);
            this.Controls.Add(this.dtpTuNgay);
            this.Controls.Add(this.lblTuNgay);
            this.Controls.Add(this.lblTieuDe);
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "frmBaoCaoDoanhThu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo doanh thu";
            this.pnlTongBan.ResumeLayout(false);
            this.pnlTongBan.PerformLayout();
            this.pnlTongHoan.ResumeLayout(false);
            this.pnlTongHoan.PerformLayout();
            this.pnlDoanhThuThuan.ResumeLayout(false);
            this.pnlDoanhThuThuan.PerformLayout();
            this.pnlSoDon.ResumeLayout(false);
            this.pnlSoDon.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBaoCao)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
