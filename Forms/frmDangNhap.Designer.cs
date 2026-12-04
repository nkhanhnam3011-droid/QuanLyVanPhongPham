namespace QuanLyVanPhongPham.Forms
{
    partial class frmDangNhap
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
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTenDN = new System.Windows.Forms.TextBox();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnDangNhap = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // label1 - Tiêu đề
            this.label1.AutoSize = false;
            this.label1.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 16.2F,
                System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.SteelBlue;
            this.label1.Location = new System.Drawing.Point(0, 78);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(800, 40);
            this.label1.TabIndex = 0;
            this.label1.Text = "ĐĂNG NHẬP HỆ THỐNG";
            this.label1.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            // label3 - Tên đăng nhập
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 10.2F);
            this.label3.Location = new System.Drawing.Point(203, 165);
            this.label3.Name = "label3";
            this.label3.TabIndex = 1;
            this.label3.Text = "Tên đăng nhập:";

            // txtTenDN
            this.txtTenDN.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 10.2F);
            this.txtTenDN.Location = new System.Drawing.Point(353, 158);
            this.txtTenDN.MaxLength = 50;
            this.txtTenDN.Name = "txtTenDN";
            this.txtTenDN.Size = new System.Drawing.Size(249, 27);
            this.txtTenDN.TabIndex = 0;

            // label4 - Mật khẩu
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 10.2F);
            this.label4.Location = new System.Drawing.Point(206, 224);
            this.label4.Name = "label4";
            this.label4.TabIndex = 3;
            this.label4.Text = "Mật khẩu:";

            // txtMatKhau
            this.txtMatKhau.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 10.2F);
            this.txtMatKhau.Location = new System.Drawing.Point(353, 217);
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.PasswordChar = '*';
            this.txtMatKhau.Size = new System.Drawing.Size(249, 27);
            this.txtMatKhau.TabIndex = 1;

            // btnDangNhap
            this.btnDangNhap.BackColor = System.Drawing.Color.SteelBlue;
            this.btnDangNhap.ForeColor = System.Drawing.Color.White;
            this.btnDangNhap.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 10.2F);
            this.btnDangNhap.FlatStyle =
                System.Windows.Forms.FlatStyle.Popup;
            this.btnDangNhap.Location = new System.Drawing.Point(235, 311);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Size = new System.Drawing.Size(130, 46);
            this.btnDangNhap.TabIndex = 2;
            this.btnDangNhap.Text = "Đăng nhập";
            this.btnDangNhap.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDangNhap.UseVisualStyleBackColor = false;
            this.btnDangNhap.Click +=
                new System.EventHandler(this.btnDangNhap_Click);

            // btnThoat
            this.btnThoat.Font = new System.Drawing.Font(
                "Microsoft Sans Serif", 10.2F);
            this.btnThoat.FlatStyle =
                System.Windows.Forms.FlatStyle.Popup;
            this.btnThoat.Location = new System.Drawing.Point(435, 311);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(130, 46);
            this.btnThoat.TabIndex = 3;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click +=
                new System.EventHandler(this.btnThoat_Click);

            // frmDangNhap
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);

            this.Controls.Add(this.btnDangNhap);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.txtMatKhau);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtTenDN);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);

            this.ForeColor = System.Drawing.SystemColors.Desktop;
            this.Name = "frmDangNhap";
            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập hệ thống";

            this.Load +=
                new System.EventHandler(this.frmDangNhap_Load);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTenDN;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnThoat;
        private System.Windows.Forms.Button btnDangNhap;
    }
}