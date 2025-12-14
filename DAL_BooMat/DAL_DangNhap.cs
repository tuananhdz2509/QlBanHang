using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_BooMat;

namespace DAL_BooMat
{
    public class DAL_DangNhap
    {
        private static DAL_DangNhap instance;
        private SqlConnection conn;

        public static DAL_DangNhap Instance
        {
            get
            {
                if (instance == null)
                    instance = new DAL_DangNhap();
                return instance;
            }
        }

        private DAL_DangNhap()
        {
            string connectionString = "Data Source=LAPTOP-TQA2BDCO\\SQLEXPRESS;Initial Catalog=QuanLyDoCongNghe62;Integrated Security=True;";
            conn = new SqlConnection(connectionString);
        }

        public DTO_NhanVien KiemTraDangNhap(int maNV, string matKhau)
        {
            string query = "SELECT * FROM NHANVIEN WHERE MaNV = @MaNV AND MatKhau = @MatKhau";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MaNV", maNV);
            cmd.Parameters.AddWithValue("@MatKhau", matKhau);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            DTO_NhanVien nv = null;

            if (reader.Read())
            {
                nv = new DTO_NhanVien
                {
                    MaNV = Convert.ToInt32(reader["MaNV"]),
                    HoTen = reader["HoTen"].ToString(),
                    MatKhau = reader["MatKhau"].ToString(),
                    VaiTro = reader["VaiTro"].ToString()
                };
            }

            reader.Close();
            conn.Close();
            return nv;
        }
    }
}
