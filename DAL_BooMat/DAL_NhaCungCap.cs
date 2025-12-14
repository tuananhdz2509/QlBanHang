using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_BooMat;

namespace DAL_BooMat
{
    public class DAL_NhaCungCap
    {
        private string connectionString = "Data Source=LAPTOP-TQA2BDCO\\SQLEXPRESS;Initial Catalog=QuanLyDoCongNghe62;Integrated Security=True;";

        public DataTable LayDanhSach()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM NHACUNGCAP";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool Them(DTO_NhaCungCap ncc)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO NHACUNGCAP (TenNCC, DiaChi, SoDienThoai) VALUES (@TenNCC, @DiaChi, @SoDienThoai)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenNCC", ncc.TenNCC);
                cmd.Parameters.AddWithValue("@DiaChi", ncc.DiaChi);
                cmd.Parameters.AddWithValue("@SoDienThoai", ncc.SoDienThoai);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Sua(DTO_NhaCungCap ncc)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE NHACUNGCAP SET TenNCC=@TenNCC, DiaChi=@DiaChi, SoDienThoai=@SoDienThoai WHERE MaNCC=@MaNCC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNCC", ncc.MaNCC);
                cmd.Parameters.AddWithValue("@TenNCC", ncc.TenNCC);
                cmd.Parameters.AddWithValue("@DiaChi", ncc.DiaChi);
                cmd.Parameters.AddWithValue("@SoDienThoai", ncc.SoDienThoai);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Xoa(int maNCC)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM NHACUNGCAP WHERE MaNCC=@MaNCC";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNCC", maNCC);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
