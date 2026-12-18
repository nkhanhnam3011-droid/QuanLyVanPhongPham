namespace QuanLyVanPhongPham.Forms
{
    partial class frmBaoCaoTonKho
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTieuDe, lblTuNgay, lblDenNgay, lblTim;
        private System.Windows.Forms.DateTimePicker dtpTuNgay, dtpDenNgay;
        private System.Windows.Forms.TextBox txtTuKhoa;
        private System.Windows.Forms.Button btnThongKe, btnLamMoi;
        private System.Windows.Forms.Panel pnlTongMatHang, pnlTonThap, pnlTongNhap, pnlTongBan, pnlTongTra;
        private System.Windows.Forms.Label lblTongMatHang, lblTonThap, lblTongNhap, lblTongBan, lblTongTra;
        private System.Windows.Forms.DataGridView dgvTonKho;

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
            this.lblTieuDe.Location = new System.Drawing.Point(24, 18);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "BÁO CÁO TỒN KHO";
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Location = new System.Drawing.Point(28, 77);
            this.lblTuNgay.Text = "Từ ngày:";
            this.dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTuNgay.Location = new System.Drawing.Point(91, 72);
            this.dtpTuNgay.Size = new System.Drawing.Size(130, 23);
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Location = new System.Drawing.Point(235, 77);
            this.lblDenNgay.Text = "Đến ngày:";
            this.dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDenNgay.Location = new System.Drawing.Point(305, 72);
            this.dtpDenNgay.Size = new System.Drawing.Size(130, 23);
            this.lblTim.AutoSize = true;
            this.lblTim.Location = new System.Drawing.Point(455, 77);
            this.lblTim.Text = "Mã/tên hàng:";
            this.txtTuKhoa.Location = new System.Drawing.Point(540, 72);
            this.txtTuKhoa.Size = new System.Drawing.Size(170, 23);
            this.txtTuKhoa.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTuKhoa_KeyDown);
            this.btnThongKe.BackColor = System.Drawing.Color.FromArgb(35, 105, 170);
            this.btnThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongKe.ForeColor = System.Drawing.Color.White;
            this.btnThongKe.Location = new System.Drawing.Point(725, 68);
            this.btnThongKe.Size = new System.Drawing.Size(100, 32);
            this.btnThongKe.Text = "Thống kê";
            this.btnThongKe.UseVisualStyleBackColor = false;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            this.btnLamMoi.Location = new System.Drawing.Point(835, 68);
            this.btnLamMoi.Size = new System.Drawing.Size(90, 32);
            this.btnLamMoi.Text = "Làm mới";
            this.btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            this.pnlTongMatHang.BackColor = System.Drawing.Color.FromArgb(226, 240, 255);
            this.pnlTongMatHang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTongMatHang.Controls.Add(this.lblTongMatHang);
            this.pnlTongMatHang.Location = new System.Drawing.Point(25, 125);
            this.pnlTongMatHang.Size = new System.Drawing.Size(195, 82);
            this.pnlTonThap.BackColor = System.Drawing.Color.FromArgb(255, 239, 230);
            this.pnlTonThap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTonThap.Controls.Add(this.lblTonThap);
            this.pnlTonThap.Location = new System.Drawing.Point(235, 125);
            this.pnlTonThap.Size = new System.Drawing.Size(195, 82);
            this.pnlTongNhap.BackColor = System.Drawing.Color.FromArgb(225, 245, 232);
            this.pnlTongNhap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTongNhap.Controls.Add(this.lblTongNhap);
            this.pnlTongNhap.Location = new System.Drawing.Point(445, 125);
            this.pnlTongNhap.Size = new System.Drawing.Size(195, 82);
            this.pnlTongBan.BackColor = System.Drawing.Color.FromArgb(240, 235, 255);
            this.pnlTongBan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTongBan.Controls.Add(this.lblTongBan);
            this.pnlTongBan.Location = new System.Drawing.Point(655, 125);
            this.pnlTongBan.Size = new System.Drawing.Size(195, 82);
            this.pnlTongTra.BackColor = System.Drawing.Color.FromArgb(245, 242, 225);
            this.pnlTongTra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTongTra.Controls.Add(this.lblTongTra);
            this.pnlTongTra.Location = new System.Drawing.Point(865, 125);
            this.pnlTongTra.Size = new System.Drawing.Size(195, 82);

            System.Windows.Forms.Label[] labels = new System.Windows.Forms.Label[] { lblTongMatHang, lblTonThap, lblTongNhap, lblTongBan, lblTongTra };
            string[] titles = new string[] { "TỔNG MẶT HÀNG", "MẶT HÀNG TỒN THẤP", "SL NHẬP ĐÃ XÁC NHẬN", "SL BÁN ĐÃ XÁC NHẬN", "SL HÀNG ĐÃ NHẬN TRẢ" };
            for (int i = 0; i < labels.Length; i++)
            {
                labels[i].AutoSize = true;
                labels[i].Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
                labels[i].Location = new System.Drawing.Point(10, 38);
                labels[i].Text = "0";
            }
            this.pnlTongMatHang.Controls.Add(new System.Windows.Forms.Label { Text = titles[0], AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold), Location = new System.Drawing.Point(10, 10) });
            this.pnlTonThap.Controls.Add(new System.Windows.Forms.Label { Text = titles[1], AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold), Location = new System.Drawing.Point(10, 10) });
            this.pnlTongNhap.Controls.Add(new System.Windows.Forms.Label { Text = titles[2], AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold), Location = new System.Drawing.Point(10, 10) });
            this.pnlTongBan.Controls.Add(new System.Windows.Forms.Label { Text = titles[3], AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold), Location = new System.Drawing.Point(10, 10) });
            this.pnlTongTra.Controls.Add(new System.Windows.Forms.Label { Text = titles[4], AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold), Location = new System.Drawing.Point(10, 10) });

            this.dgvTonKho.AllowUserToAddRows = false;
            this.dgvTonKho.AllowUserToDeleteRows = false;
            this.dgvTonKho.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTonKho.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTonKho.BackgroundColor = System.Drawing.Color.White;
            this.dgvTonKho.ColumnHeadersHeight = 36;
            this.dgvTonKho.Location = new System.Drawing.Point(25, 225);
            this.dgvTonKho.MultiSelect = false;
            this.dgvTonKho.ReadOnly = true;
            this.dgvTonKho.RowHeadersVisible = false;
            this.dgvTonKho.RowTemplate.Height = 28;
            this.dgvTonKho.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTonKho.Size = new System.Drawing.Size(1035, 405);
            this.ClientSize = new System.Drawing.Size(1085, 660);
            this.BackColor = System.Drawing.Color.WhiteSmoke;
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
            this.MinimumSize = new System.Drawing.Size(950, 620);
            this.Name = "frmBaoCaoTonKho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo cáo tồn kho";
            this.pnlTongMatHang.ResumeLayout(false); this.pnlTongMatHang.PerformLayout();
            this.pnlTonThap.ResumeLayout(false); this.pnlTonThap.PerformLayout();
            this.pnlTongNhap.ResumeLayout(false); this.pnlTongNhap.PerformLayout();
            this.pnlTongBan.ResumeLayout(false); this.pnlTongBan.PerformLayout();
            this.pnlTongTra.ResumeLayout(false); this.pnlTongTra.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonKho)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
