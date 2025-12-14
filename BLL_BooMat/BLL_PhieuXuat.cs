using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO_BooMat;
using DAL_BooMat;

namespace BLL_BooMat
{
    public class BLL_PhieuXuat
    {
        DAL_PhieuXuat dal = new DAL_PhieuXuat();

        public int LuuPhieuXuat(DTO_PhieuXuat px)
        {
            return dal.ThemPhieuXuat(px);
        }

        public void LuuCT_PhieuXuat(DTO_CTPhieuXuat ct)
        {
            dal.ThemCT_PhieuXuat(ct);
        }
    }
}
