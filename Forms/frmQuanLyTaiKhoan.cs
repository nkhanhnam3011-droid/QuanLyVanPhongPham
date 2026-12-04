using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using QuanLyVanPhongPham.Class;

namespace QuanLyVanPhongPham.Forms
{
    public partial class frmQuanLyTaiKhoan : Form
    {
        private DataTable dtTaiKhoan;
        private bool DangThem = false;
        private int MaTK = 0;
        public frmQuanLyTaiKhoan()
        {
            InitializeComponent();
            chkHoatDong.Enabled = false;

        }

        //Hàm ResetValues
        private void ResetValues()
        {
            txtTenDN.Clear();
            txtHoTen.Clear();
            txtMatKhau.Clear();
            cboVaiTro.SelectedIndex = -1;
            chkHoatDong.Checked = false;
            MaTK = 0;
        }
    }
}
