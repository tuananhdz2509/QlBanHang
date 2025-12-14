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
    public class DAL_SanPham
    {
        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-1AMUHDB\\THAIHOANG;Initial Catalog=QuanLyDoCongNghe62;Integrated Security=True;");

        public DataTable GetAll()
        {
            string query = "SELECT * FROM SANPHAM";
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public bool Insert(DTO_SanPham sp)
        {
            string sql = "INSERT INTO SANPHAM(TenSP, Loai, DungTich, HanSuDung, GiaNhap, GiaBan) VALUES (@TenSP, @Loai, @DungTich, @HanSuDung, @GiaNhap, @GiaBan)";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@TenSP", sp.TenSP);
            cmd.Parameters.AddWithValue("@Loai", sp.Loai);
            cmd.Parameters.AddWithValue("@DungTich", sp.DungTich);
            cmd.Parameters.AddWithValue("@HanSuDung", sp.HanSuDung);
            cmd.Parameters.AddWithValue("@GiaNhap", sp.GiaNhap);
            cmd.Parameters.AddWithValue("@GiaBan", sp.GiaBan);
            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            conn.Close();
            return rows > 0;
        }

        public bool Update(DTO_SanPham sp)
        {
            string sql = "UPDATE SANPHAM SET TenSP=@TenSP, Loai=@Loai, DungTich=@DungTich, HanSuDung=@HanSuDung, GiaNhap=@GiaNhap, GiaBan=@GiaBan WHERE MaSP=@MaSP";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaSP", sp.MaSP);
            cmd.Parameters.AddWithValue("@TenSP", sp.TenSP);
            cmd.Parameters.AddWithValue("@Loai", sp.Loai);
            cmd.Parameters.AddWithValue("@DungTich", sp.DungTich);
            cmd.Parameters.AddWithValue("@HanSuDung", sp.HanSuDung);
            cmd.Parameters.AddWithValue("@GiaNhap", sp.GiaNhap);
            cmd.Parameters.AddWithValue("@GiaBan", sp.GiaBan);
            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            conn.Close();
            return rows > 0;
        }

        public bool Delete(int maSP)
        {
            string sql = "DELETE FROM SANPHAM WHERE MaSP=@MaSP";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaSP", maSP);
            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            conn.Close();
            return rows > 0;
        }

        public DataTable Search(string keyword)
        {
            string sql = "SELECT * FROM SANPHAM WHERE TenSP LIKE @keyword";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            da.SelectCommand.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }
}
