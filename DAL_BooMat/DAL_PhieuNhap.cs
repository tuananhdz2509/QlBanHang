using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_BooMat;

namespace DAL_BooMat
{
    public class DAL_PhieuNhap
    {
        private SqlConnection conn = new SqlConnection("Data Source=LAPTOP-TQA2BDCO\\SQLEXPRESS;Initial Catalog=QuanLyDoCongNghe62;Integrated Security=True;");


        public int ThemPhieuNhap(DTO_PhieuNhap pn)
        {
            string query = "INSERT INTO PHIEUNHAP(NgayNhap, MaNV, MaNCC) OUTPUT INSERTED.MaPN VALUES(@NgayNhap, @MaNV, @MaNCC)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@NgayNhap", pn.NgayNhap);
            cmd.Parameters.AddWithValue("@MaNV", pn.MaNV);
            cmd.Parameters.AddWithValue("@MaNCC", pn.MaNCC);

            conn.Open();
            int maPN = (int)cmd.ExecuteScalar();
            conn.Close();
            return maPN;
        }

        public bool ThemChiTiet(DTO_CTPhieuNhap ct)
        {
            string query = "INSERT INTO CT_PHIEUNHAP VALUES(@MaPN, @MaSP, @SoLuong, @DonGiaNhap)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@MaPN", ct.MaPN);
            cmd.Parameters.AddWithValue("@MaSP", ct.MaSP);
            cmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
            cmd.Parameters.AddWithValue("@DonGiaNhap", ct.DonGiaNhap);

            conn.Open();
            int result = cmd.ExecuteNonQuery();
            conn.Close();
            return result > 0;
        }
    }
}
