using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_BooMat
{
    public class DAL_LoadComboBox
    {
        private SqlConnection conn = new SqlConnection("Data Source=LAPTOP-TQA2BDCO\\SQLEXPRESS;Initial Catalog=QuanLyDoCongNghe62;Integrated Security=True;");

        public DataTable LoadSanPham()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT MaSP, TenSP FROM SANPHAM", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable LoadNhaCungCap()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT MaNCC, TenNCC FROM NHACUNGCAP", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable LoadNhanVien()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT MaNV, HoTen FROM NHANVIEN", conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}
