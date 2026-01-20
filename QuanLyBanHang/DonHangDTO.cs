using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyBanHang
{
    public class DonHangDTO
    {
        public int MaDDH { get; set; }
        public DateTime? NgayDat { get; set; }
        public string TenKH { get; set; }
        public decimal TongTien { get; set; }
        public string TinhTrangGiaoHang { get; set; }
        public string DaThanhToan { get; set; }
    }
}
