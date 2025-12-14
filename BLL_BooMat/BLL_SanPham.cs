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
    public class BLL_SanPham
    {
        DAL_SanPham dal = new DAL_SanPham();

        public DataTable LayDanhSach() => dal.GetAll();

        public bool ThemSanPham(DTO_SanPham sp) => dal.Insert(sp);

        public bool CapNhatSanPham(DTO_SanPham sp) => dal.Update(sp);

        public bool XoaSanPham(int maSP) => dal.Delete(maSP);

        public DataTable TimKiem(string tuKhoa) => dal.Search(tuKhoa);
    }
}
