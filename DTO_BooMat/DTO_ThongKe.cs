using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO_BooMat
{
    public class DTO_ThongKe
    {
        public string TenSP { get; set; }
        public string Loai { get; set; }
        public int TongNhap { get; set; }
        public int TongXuat { get; set; }
        public int TonKho => TongNhap - TongXuat;
        public DateTime HanSuDung { get; set; }
    }
}
