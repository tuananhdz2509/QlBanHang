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
    public class BLL_NhaCungCap
    {
        DAL_NhaCungCap dal = new DAL_NhaCungCap();

        public DataTable LayDanhSach() => dal.LayDanhSach();
        public bool Them(DTO_NhaCungCap ncc) => dal.Them(ncc);
        public bool Sua(DTO_NhaCungCap ncc) => dal.Sua(ncc);
        public bool Xoa(int maNCC) => dal.Xoa(maNCC);
    }
}
