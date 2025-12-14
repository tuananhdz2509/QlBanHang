using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_BooMat
{
    public class DTO_PhieuNhap
    {
        public int MaPN { get; set; }
        public DateTime NgayNhap { get; set; }
        public int MaNV { get; set; }
        public int MaNCC { get; set; }

        public DTO_PhieuNhap(DateTime ngayNhap, int maNV, int maNCC)
        {
            NgayNhap = ngayNhap;
            MaNV = maNV;
            MaNCC = maNCC;
        }
    }
}
