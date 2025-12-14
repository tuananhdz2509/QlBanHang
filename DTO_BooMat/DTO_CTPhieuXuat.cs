using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_BooMat
{
    public class DTO_CTPhieuXuat
    {
        public int MaPX { get; set; }
        public int MaSP { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGiaXuat { get; set; }

        public DTO_CTPhieuXuat(int maPX, int maSP, int soLuong, decimal donGiaXuat)
        {
            MaPX = maPX;
            MaSP = maSP;
            SoLuong = soLuong;
            DonGiaXuat = donGiaXuat;
        }

        public DTO_CTPhieuXuat() { }
    }
}
