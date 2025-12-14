using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_BooMat;

namespace DAL_BooMat
{
    public class DAL_ThongKe
    {
        private string connectionString = @"Data Source=DESKTOP-1AMUHDB\THAIHOANG;Initial Catalog=QuanLyDoCongNghe62;Integrated Security=True;";
        private SqlConnection conn;

        public DAL_ThongKe()
        {
            conn = new SqlConnection(connectionString);
        }

        public List<string> LayTenSanPham()
        {
            List<string> list = new List<string>();
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT TenSP FROM SANPHAM", conn);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(dr["TenSP"].ToString());
            }
            conn.Close();
            return list;
        }

        public List<string> LayDanhSachLoai()
        {
            List<string> list = new List<string>();
            conn.Open();
            SqlCommand cmd = new SqlCommand("SELECT DISTINCT Loai FROM SANPHAM", conn);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                list.Add(dr["Loai"].ToString());
            }
            conn.Close();
            return list;
        }

        public string LayLoaiTheoTenSanPham(string tenSP)
        {
            string loai = "";
            string query = "SELECT Loai FROM SANPHAM WHERE TenSP = @TenSP";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TenSP", tenSP);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    loai = reader["Loai"].ToString();
                }
                conn.Close();
            }
            return loai;
        }

        public List<DTO_ThongKe> LayDanhSachThongKe(string tenSP, string loai, DateTime? hanSuDung)
        {
            List<DTO_ThongKe> list = new List<DTO_ThongKe>();
            conn.Open();

            string query = @"
            SELECT 
                sp.TenSP, sp.Loai, sp.HanSuDung,
                ISNULL(SUM(pnct.SoLuong), 0) AS TongNhap,
                ISNULL(SUM(pxct.SoLuong), 0) AS TongXuat
            FROM SANPHAM sp
            LEFT JOIN CT_PHIEUNHAP pnct ON sp.MaSP = pnct.MaSP
            LEFT JOIN CT_PHIEUXUAT pxct ON sp.MaSP = pxct.MaSP
            WHERE (sp.TenSP LIKE @TenSP OR @TenSP = '')
              AND (sp.Loai = @Loai OR @Loai = '')
              AND (sp.HanSuDung <= @HanSuDung OR @HanSuDung IS NULL)
            GROUP BY sp.TenSP, sp.Loai, sp.HanSuDung";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@TenSP", $"%{tenSP}%");
            cmd.Parameters.AddWithValue("@Loai", loai);
            cmd.Parameters.AddWithValue("@HanSuDung", hanSuDung.HasValue ? (object)hanSuDung.Value : DBNull.Value);

            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                DTO_ThongKe tk = new DTO_ThongKe
                {
                    TenSP = reader["TenSP"].ToString(),
                    Loai = reader["Loai"].ToString(),
                    HanSuDung = Convert.ToDateTime(reader["HanSuDung"]),
                    TongNhap = Convert.ToInt32(reader["TongNhap"]),
                    TongXuat = Convert.ToInt32(reader["TongXuat"]),
                };
                list.Add(tk);
            }

            conn.Close();
            return list;
        }
    }
}
