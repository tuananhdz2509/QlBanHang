using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_BooMat
{
    public class DTO_NhaCungCap
    {
        public int MaNCC { get; set; }
        public string TenNCC { get; set; }
        public string DiaChi { get; set; }
        public string SoDienThoai { get; set; }

        public DTO_NhaCungCap(string tenNCC, string diaChi, string soDienThoai)
        {
            TenNCC = tenNCC;
            DiaChi = diaChi;
            SoDienThoai = soDienThoai;
        }

        public DTO_NhaCungCap(int maNCC, string tenNCC, string diaChi, string soDienThoai)
        {
            MaNCC = maNCC;
            TenNCC = tenNCC;
            DiaChi = diaChi;
            SoDienThoai = soDienThoai;
        }
    }
}
