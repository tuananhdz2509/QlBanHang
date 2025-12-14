using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_BooMat;
using DTO_BooMat;

namespace BLL_BooMat
{
    public class BLL_NhanVien
    {
        DAL_NhanVien dal = new DAL_NhanVien();

        public DataTable LayDanhSach() => dal.LayDanhSach();

        public bool Them(DTO_NhanVien nv) => dal.Them(nv);

        public bool Sua(DTO_NhanVien nv) => dal.Sua(nv);

        public bool Xoa(int maNV) => dal.Xoa(maNV);

        public DataTable TimKiem(string keyword) => dal.TimKiem(keyword);
    }
}
