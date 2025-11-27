using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLMuaBanXe.Models
{
    public class NhanVien
    {
        public string MaNV { get; set; }
        public string MaTK { get; set; }
        public string TenNV { get; set; }
        public string QueQuan { get; set; }
        public DateTime NgaySinh { get; set; }
        public string SDT { get; set; }
        public string DiaChi { get; set; }

        public string ChucVu { get; set; }

        public int ThamNien { get; set; }

    }

}
