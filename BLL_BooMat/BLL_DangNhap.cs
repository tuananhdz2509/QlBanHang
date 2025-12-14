using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL_BooMat;
using DTO_BooMat;

namespace BLL_BooMat
{
    public class BLL_DangNhap
    {
        private static BLL_DangNhap instance;

        public static BLL_DangNhap Instance
        {
            get
            {
                if (instance == null)
                    instance = new BLL_DangNhap();
                return instance;
            }
        }

        public DTO_NhanVien DangNhap(int maNV, string matKhau)
        {
            return DAL_DangNhap.Instance.KiemTraDangNhap(maNV, matKhau);
        }
    }
}
