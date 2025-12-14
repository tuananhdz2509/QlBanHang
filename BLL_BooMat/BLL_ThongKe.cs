using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_BooMat;
using DTO_BooMat;

namespace BLL_BooMat
{
    public class BLL_ThongKe
    {
        DAL_ThongKe dalThongKe = new DAL_ThongKe();

        public List<DTO_ThongKe> LayDuLieuThongKe(string tenSP, string loai, DateTime? hanSuDung)
        {
            return dalThongKe.LayDanhSachThongKe(tenSP, loai, hanSuDung);
        }

        public List<string> LayDanhSachTenSP()
        {
            return dalThongKe.LayTenSanPham();
        }

        public List<string> LayDanhSachLoai()
        {
            return dalThongKe.LayDanhSachLoai();
        }

        public string LayLoaiTheoTenSanPham(string tenSP)
        {
            return dalThongKe.LayLoaiTheoTenSanPham(tenSP);
        }
    }
}
