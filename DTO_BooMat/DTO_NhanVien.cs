using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_BooMat
{
    public class DTO_NhanVien
    {
        public int MaNV { get; set; }
        public string HoTen { get; set; }
        public string MatKhau { get; set; }
        public string VaiTro { get; set; }

        public DTO_NhanVien() { }

        public DTO_NhanVien(string hoTen, string matKhau, string vaiTro)
        {
            HoTen = hoTen;
            MatKhau = matKhau;
            VaiTro = vaiTro;
        }

        public DTO_NhanVien(int maNV, string hoTen, string matKhau, string vaiTro)
        {
            MaNV = maNV;
            HoTen = hoTen;
            MatKhau = matKhau;
            VaiTro = vaiTro;
        }
    }
}
