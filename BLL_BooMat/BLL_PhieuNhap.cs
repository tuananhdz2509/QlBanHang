using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_BooMat;
using DTO_BooMat;

namespace BLL_BooMat
{
    public class BLL_PhieuNhap
    {
        DAL_PhieuNhap dal = new DAL_PhieuNhap();

        public int LuuPhieuNhap(DTO_PhieuNhap pn)
        {
            return dal.ThemPhieuNhap(pn);
        }

        public bool LuuChiTiet(DTO_CTPhieuNhap ct)
        {
            return dal.ThemChiTiet(ct);
        }
    }
}
