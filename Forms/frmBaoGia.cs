using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyVanPhongPham.Forms
{
    public partial class frmBaoGia : Form
    {
        public frmBaoGia()
        {
            InitializeComponent();
            txtMaCT.ReadOnly = true;
            txtNguoiLap.ReadOnly = true;
            txtTrangThai.ReadOnly = true;
            txtChietKhau.ReadOnly = true;
            txtTongTien.ReadOnly = true;
            txtLyDoHuy.ReadOnly = true;
            txtSoLuong.KeyPress += txtSoLuong_KeyPress;
            txtDonGia.KeyPress += txtDonGia_KeyPress;
        }
        private void txtSoLuong_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= '0' && e.KeyChar <= '9') ||
                Convert.ToInt32(e.KeyChar) == 8)
                e.Handled = false;
            else
                e.Handled = true;
        }
        private void txtDonGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= '0' && e.KeyChar <= '9') ||
                Convert.ToInt32(e.KeyChar) == 8)
                e.Handled = false;
            else
                e.Handled = true;
        }
    }
}
