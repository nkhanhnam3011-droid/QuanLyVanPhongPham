using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace QuanLyVanPhongPham
{
    /// <summary>
    /// Lớp cầu nối của 3 form danh mục (frmSanPham, frmLoaiHang, frmDonViTinh) với lớp dùng chung FunctionsDTung của nhóm.
    /// Dùng reflection để tìm lớp FunctionsDTung theo TÊN nên không phụ thuộc namespace hay tên hàm đọc/ghi CSDL
    /// của Nam; chỉ cần lớp đó tồn tại trong cùng project.
    /// Nếu không tự tìm được chuỗi kết nối, gán thủ công: DanhMucDb.ChuoiKetNoi = "Server=...;Database=...;...";
    /// </summary>
    internal static class DanhMucDb
    {
        public static string ChuoiKetNoi = "";

        private static Type lopChung;
        private const BindingFlags TinhTat = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        private static Type LopChung
        {
            get
            {
                if (lopChung == null)
                    lopChung = Assembly.GetExecutingAssembly().GetTypes().FirstOrDefault(t => t.Name == "FunctionsDTung");
                return lopChung;
            }
        }

        /// <summary>Gọi FunctionsDTung.KhoiTaoPhienMacDinh() (nếu có) giống các form khác, để chạy form riêng lẻ vẫn có phiên.</summary>
        public static void KhoiTaoPhien()
        {
            if (LopChung == null) return;
            MethodInfo m = LopChung.GetMethod("KhoiTaoPhienMacDinh", TinhTat, null, Type.EmptyTypes, null);
            if (m != null) m.Invoke(null, null);
        }

        // ---------------- PHÂN QUYỀN ----------------

        /// <summary>Vai trò hiện tại nếu tìm thấy trong FunctionsDTung (thành viên static kiểu chuỗi có tên chứa "VaiTro"); không thấy thì trả null.</summary>
        private static string VaiTroHienTai()
        {
            if (LopChung == null) return null;
            foreach (FieldInfo f in LopChung.GetFields(TinhTat))
                if (f.FieldType == typeof(string) && f.Name.IndexOf("vaitro", StringComparison.OrdinalIgnoreCase) >= 0)
                    return f.GetValue(null) as string;
            foreach (PropertyInfo p in LopChung.GetProperties(TinhTat))
                if (p.PropertyType == typeof(string) && p.CanRead && p.GetIndexParameters().Length == 0 &&
                    p.Name.IndexOf("vaitro", StringComparison.OrdinalIgnoreCase) >= 0)
                    return p.GetValue(null, null) as string;
            return null;
        }

        /// <summary>Kiểm tra ÂM THẦM (không hiện hộp thoại) để ẩn menu, khóa nút. Không xác định được vai trò thì cho phép hiển thị.</summary>
        public static bool CoQuyenHienThi(params string[] cacVaiTro)
        {
            string vt = VaiTroHienTai();
            if (string.IsNullOrEmpty(vt)) return true;
            return cacVaiTro.Any(v => string.Equals(v, vt, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Kiểm tra quyền khi thao tác: dùng FunctionsDTung.YeuCauQuyen (hàm tự báo "không có quyền" khi sai).</summary>
        public static bool YeuCauQuyen(string tenChucNang, params string[] cacVaiTro)
        {
            if (LopChung != null)
            {
                MethodInfo m = LopChung.GetMethods(TinhTat).FirstOrDefault(x =>
                {
                    if (x.Name != "YeuCauQuyen" || x.ReturnType != typeof(bool)) return false;
                    ParameterInfo[] ps = x.GetParameters();
                    return ps.Length == 2 && ps[0].ParameterType == typeof(string) && ps[1].ParameterType == typeof(string[]);
                });
                if (m != null) return (bool)m.Invoke(null, new object[] { tenChucNang, cacVaiTro });
            }
            // Không có hàm của nhóm: tự kiểm tra và tự báo
            if (CoQuyenHienThi(cacVaiTro)) return true;
            MessageBox.Show("Bạn không có quyền " + tenChucNang + "!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return false;
        }

        // ---------------- CSDL ----------------

        private static string TimChuoiKetNoi()
        {
            if (!string.IsNullOrWhiteSpace(ChuoiKetNoi)) return ChuoiKetNoi;
            if (LopChung != null)
            {
                foreach (FieldInfo f in LopChung.GetFields(TinhTat))
                {
                    object v = f.GetValue(null);
                    string s = DocChuoi(v);
                    if (s != null) return ChuoiKetNoi = s;
                }
                foreach (PropertyInfo p in LopChung.GetProperties(TinhTat))
                {
                    if (!p.CanRead || p.GetIndexParameters().Length > 0) continue;
                    object v; try { v = p.GetValue(null, null); } catch { continue; }
                    string s = DocChuoi(v);
                    if (s != null) return ChuoiKetNoi = s;
                }
            }
            throw new InvalidOperationException(
                "Không tìm thấy chuỗi kết nối trong FunctionsDTung. Hãy gán DanhMucDb.ChuoiKetNoi = \"Server=...;Database=...;...\"");
        }

        private static string DocChuoi(object v)
        {
            if (v is SqlConnection) return ((SqlConnection)v).ConnectionString;
            string s = v as string;
            if (s != null && (s.IndexOf("Data Source", StringComparison.OrdinalIgnoreCase) >= 0 ||
                              s.IndexOf("Server=", StringComparison.OrdinalIgnoreCase) >= 0)) return s;
            return null;
        }

        public static DataTable GetDataToTable(string sql, SqlParameter[] prms)
        {
            DataTable t = new DataTable();
            using (SqlConnection cn = new SqlConnection(TimChuoiKetNoi()))
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                if (prms != null && prms.Length > 0) cmd.Parameters.AddRange(prms);
                new SqlDataAdapter(cmd).Fill(t);
            }
            return t;
        }

        public static void RunSql(string sql, SqlParameter[] prms)
        {
            using (SqlConnection cn = new SqlConnection(TimChuoiKetNoi()))
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                if (prms != null && prms.Length > 0) cmd.Parameters.AddRange(prms);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
