using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_BooMat
{
    public class DTO_PhieuXuat
    {
        public int MaPX { get; set; }
        public DateTime NgayXuat { get; set; }
        public int MaNV { get; set; }
        public string NoiNhan { get; set; }

        public DTO_PhieuXuat() { }

        public DTO_PhieuXuat(DateTime ngayXuat, int maNV, string noiNhan)
        {
            NgayXuat = ngayXuat;
            MaNV = maNV;
            NoiNhan = noiNhan;
        }
    }
}
