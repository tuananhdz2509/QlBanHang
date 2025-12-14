using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_BooMat;

namespace BLL_BooMat
{
    public class BLL_LoadComboBox
    {
        DAL_LoadComboBox dal = new DAL_LoadComboBox();

        public DataTable GetSanPham()
        {
            return dal.LoadSanPham();
        }

        public DataTable GetNhaCungCap()
        {
            return dal.LoadNhaCungCap();
        }

        public DataTable GetNhanVien()
        {
            return dal.LoadNhanVien();
        }
    }
}
