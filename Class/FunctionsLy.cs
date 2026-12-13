using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Diagnostics;

namespace QuanLyVanPhongPham.Class
{
    internal class FunctionsLy
    {
        public static int MaTaiKhoan;
        public static string MaVaiTro;
        public static string TenDangNhap;
        public static string HoTen;

        //1. Lấy thông tin tài khoản
        public static DataTable Laytaikhoan(string TenDN)
        {
            string sql = @"SELECT MaTaiKhoan, TenDangNhap,
                          HoTen, MatKhauHash,
                          MaVaiTro, TrangThai
                   FROM TaiKhoan
                   WHERE TenDangNhap = @TenDN";

            return Functions.GetDataToTable (sql, new SqlParameter("@TenDN", TenDN));
        }

        //2. Băm mật khẩu
        public static string BamMatKhau(string MatKhau)
        {
            byte[] salt = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }
            using (var pbkdf2 = new Rfc2898DeriveBytes(
        MatKhau, salt, 600000, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                return "600000:"
                    + Convert.ToBase64String(salt)
                    + ":" + Convert.ToBase64String(hash);
            }
        }
            

        //3. Kiểm tra mật khẩu
        public static bool KiemTraMatKhau(string MatKhau, string hashMatKhau)
        {
            if (string.IsNullOrEmpty(hashMatKhau))
                return false;

            string[] parts = hashMatKhau.Split(':');

            if (parts.Length != 3)
                return false;

            int iterations;

            if (!int.TryParse(parts[0], out iterations))
                return false;

            if (iterations <= 0 || iterations > 1000000)
                return false;

            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] hashCu = Convert.FromBase64String(parts[2]);

            if (salt.Length != 16 || hashCu.Length != 32)
            {
                return false;
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(MatKhau, salt, iterations, HashAlgorithmName.SHA256))
            {
                byte[] hashMoi = pbkdf2.GetBytes(32);

                int ketQua = 0;

                for (int i = 0; i < hashCu.Length; i++)
                {
                    ketQua |= hashCu[i] ^ hashMoi[i];
                }

                return ketQua == 0;
            }
        }

        //4. Lưu phiên đăng nhập
        public static void LuuPhienDangNhap(int MaTK, string TenDN, string Hoten, string MaVT)
        {
            MaTaiKhoan = MaTK;
            TenDangNhap = TenDN;
            HoTen = Hoten;
            MaVaiTro = MaVT;

            // Đồng bộ phiên đăng nhập sang lớp tiện ích của các thành viên khác
            FunctionsDTung.SetPhienDangNhap(MaTK, TenDN, Hoten, MaVT);
            FunctionsNam.SetPhienDangNhap(MaTK, TenDN, Hoten, MaVT);
        }

        //5. Phân quyền
        public static bool CoQuyen(string ChucNang, string ThaoTac)
        {
            if (MaTaiKhoan == 0)
            {
                return false;
            }

            bool Admin = MaVaiTro == "ADMIN";
            bool Kho = MaVaiTro == "KHO";
            bool BanHang = MaVaiTro == "BANHANG";
            bool KeToan = MaVaiTro == "KETOAN";

            bool TraCuu = ThaoTac == "TraCuu";

            bool QuanLy = TraCuu
                || ThaoTac == "Them"
                || ThaoTac == "Sua"
                || ThaoTac == "Xoa";

            switch (ChucNang)
            {
                // 1. Tài khoản và phân quyền
                case "QuanLyTaiKhoan":
                    return Admin && (QuanLy
                        || ThaoTac == "KhoaMo"
                        || ThaoTac == "DatLaiMatKhau"
                        || ThaoTac == "PhanQuyen");
                // 2. Hàng hóa, loại hàng, đơn vị tính
                case "HangHoa":
                case "LoaiHang":
                case "DonViTinh":
                    return ((Admin || Kho) && QuanLy)
                        || ((BanHang || KeToan) && TraCuu);

                // 3. Nhà cung cấp
                case "NhaCungCap":
                    return ((Admin || Kho) && QuanLy)
                        || (KeToan && TraCuu);

                // 4. Khách hàng
                case "KhachHang":
                    return ((Admin || BanHang) && QuanLy)
                        || (KeToan && TraCuu);

                // 5. Báo giá và đặt hàng
                case "BaoGia":
                case "DatHang":
                    return ((Admin || BanHang) && QuanLy)
                        || (KeToan && TraCuu);

                // 6. Đơn bán
                case "DonBan":
                    return (Admin && (QuanLy
                        || ThaoTac == "Lap"
                        || ThaoTac == "SuaNhap"
                        || ThaoTac == "XacNhan"
                        || ThaoTac == "HuyNhap"))
                        || ((Kho || KeToan) && TraCuu)
                        || (BanHang && (TraCuu
                        || ThaoTac == "Lap"
                        || ThaoTac == "SuaNhap"
                        || ThaoTac == "XacNhan"
                        || ThaoTac == "HuyNhap"));

                // 7. Phiếu nhập
                case "PhieuNhap":
                    return (Admin && (QuanLy
                        || ThaoTac == "Lap"
                        || ThaoTac == "SuaNhap"
                        || ThaoTac == "XacNhan"
                        || ThaoTac == "HuyNhap"))
                        || (KeToan && TraCuu)
                        || (Kho && (TraCuu
                        || ThaoTac == "Lap"
                        || ThaoTac == "SuaNhap"
                        || ThaoTac == "XacNhan"
                        || ThaoTac == "HuyNhap"));

                // 8. Phiếu trả
                case "PhieuTra":
                    return (Admin && (QuanLy
                        || ThaoTac == "Lap"
                        || ThaoTac == "SuaNhap"
                        || ThaoTac == "HuyNhap"
                        || ThaoTac == "KiemTra"
                        || ThaoTac == "XacNhan"))
                        || (KeToan && TraCuu)
                        || (Kho && (TraCuu
                        || ThaoTac == "KiemTra"
                        || ThaoTac == "XacNhan"))
                        || (BanHang && (TraCuu
                        || ThaoTac == "Lap"
                        || ThaoTac == "SuaNhap"
                        || ThaoTac == "HuyNhap"));

                // 9. Báo cáo doanh thu, bán chạy
                case "BaoCaoDoanhThu":
                case "BaoCaoBanChay":
                    return (Admin || KeToan)
                        && ThaoTac == "Xem";

                // 10. Báo cáo tồn kho thấp
                case "BaoCaoTonKhoThap":

                // 11. Thống kê đơn theo trạng thái
                case "ThongKeDonTheoTrangThai":
                    return (Admin || Kho || BanHang || KeToan)
                        && ThaoTac == "Xem";

                // 12. Đăng xuất
                case "DangXuat":
                    return (Admin || Kho || BanHang || KeToan)
                        && ThaoTac == "ThucHien";

                // 13. Trang chủ
                case "TrangChu":
                    return (Admin || Kho || BanHang || KeToan)
                        && ThaoTac == "Xem";

                default:
                    return false;
            }
        }

        //6. Đăng xuất
        public static void DangXuat()
        {
            MaTaiKhoan = 0;
            TenDangNhap = "";
            HoTen = "";
            MaVaiTro = "";

            FunctionsDTung.SetPhienDangNhap(0, "", "", "");
            FunctionsNam.SetPhienDangNhap(0, "", "", "");
        }

        //7. Mật khẩu
        public static void DamBaoMatKhauMau()
        {
            string[] DanhSachTaiKhoan =
            {
                "admin",
                "kho",
                "banhang",
                "ketoan",
                "bikhoa"
            };

            string sqlKiemTra = @"SELECT TenDangNhap, MatKhauHash
                                  FROM TaiKhoan
                                  WHERE TenDangNhap = @TenDN";

            foreach (string TenDN in DanhSachTaiKhoan)
            {
                DataTable dt = Functions.GetDataToTable(sqlKiemTra,
                    new SqlParameter("@TenDN", TenDN));

                if (dt.Rows.Count == 0)
                    continue;

                string hashHienTai = Convert.ToString(dt.Rows[0]["MatKhauHash"]);
                if (!string.IsNullOrWhiteSpace(hashHienTai) &&
                    !hashHienTai.StartsWith("THAY_BANG_HASH_", StringComparison.OrdinalIgnoreCase) &&
                    hashHienTai.Split(':').Length == 3)
                {
                    continue;
                }

                string hashMatKhau = BamMatKhau("123");
                string sqlCapNhat = @"UPDATE TaiKhoan
                                      SET MatKhauHash = @MatKhauHash
                                      WHERE TenDangNhap = @TenDN";

                Functions.RunSql(sqlCapNhat,
                    new SqlParameter("@MatKhauHash", hashMatKhau),
                    new SqlParameter("@TenDN", TenDN));
            }
        }

        public static void TaoMatKhauMau()
        {
            string[] DanhSachTaiKhoan =
            {
                "admin",
                "kho",
                "banhang",
                "ketoan",
                "bikhoa"
            };

            foreach (string TenDN in DanhSachTaiKhoan)
            {
                string hashMatKhau = BamMatKhau("123");

                string sql = @"UPDATE TaiKhoan
                       SET MatKhauHash = @MatKhauHash
                       WHERE TenDangNhap = @TenDN";

                Functions.RunSql(sql,
                    new SqlParameter("@MatKhauHash", hashMatKhau),
                    new SqlParameter("@TenDN", TenDN));
            }

            MessageBox.Show("Thiết lập mật khẩu mẫu thành công!");
        }
    }
}
