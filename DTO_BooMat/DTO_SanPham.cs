using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_BooMat
{
    public class DTO_SanPham
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public string Loai { get; set; }
        public string DungTich { get; set; }
        public DateTime HanSuDung { get; set; }
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }

        public DTO_SanPham(string tenSP, string loai, string dungTich, DateTime hanSuDung, decimal giaNhap, decimal giaBan)
        {
            TenSP = tenSP;
            Loai = loai;
            DungTich = dungTich;
            HanSuDung = hanSuDung;
            GiaNhap = giaNhap;
            GiaBan = giaBan;
        }

        public DTO_SanPham() { }
    }
}
