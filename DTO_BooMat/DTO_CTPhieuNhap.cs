using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_BooMat
{
    public class DTO_CTPhieuNhap
    {
        public int MaPN { get; set; }
        public int MaSP { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGiaNhap { get; set; }

        public DTO_CTPhieuNhap(int maPN, int maSP, int soLuong, decimal donGiaNhap)
        {
            MaPN = maPN;
            MaSP = maSP;
            SoLuong = soLuong;
            DonGiaNhap = donGiaNhap;
        }
        public DTO_CTPhieuNhap() { }
    }
}
