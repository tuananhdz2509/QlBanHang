using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_BooMat;

namespace DAL_BooMat
{
    public class DAL_PhieuXuat
    {
        SqlConnection conn = new SqlConnection("Data Source=DESKTOP-1AMUHDB\\THAIHOANG;Initial Catalog=QuanLyDoCongNghe62;Integrated Security=True;");

        public int ThemPhieuXuat(DTO_PhieuXuat px)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO PHIEUXUAT (NgayXuat, MaNV, NoiNhan) OUTPUT INSERTED.MaPX VALUES (@NgayXuat, @MaNV, @NoiNhan)", conn);
            cmd.Parameters.AddWithValue("@NgayXuat", px.NgayXuat);
            cmd.Parameters.AddWithValue("@MaNV", px.MaNV);
            cmd.Parameters.AddWithValue("@NoiNhan", px.NoiNhan);
            int maPX = (int)cmd.ExecuteScalar();
            conn.Close();
            return maPX;
        }

        public void ThemCT_PhieuXuat(DTO_CTPhieuXuat ct)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO CT_PHIEUXUAT (MaPX, MaSP, SoLuong, DonGiaXuat) VALUES (@MaPX, @MaSP, @SoLuong, @DonGiaXuat)", conn);
            cmd.Parameters.AddWithValue("@MaPX", ct.MaPX);
            cmd.Parameters.AddWithValue("@MaSP", ct.MaSP);
            cmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
            cmd.Parameters.AddWithValue("@DonGiaXuat", ct.DonGiaXuat);
            cmd.ExecuteNonQuery();
            conn.Close();
        }
    }
}
