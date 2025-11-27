using System.Data;
using QLMuaBanXe.DAL;

namespace QLMuaBanXe.BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDon1DAL dal = new HoaDon1DAL();

        public DataTable LoadHoaDon(string maKH)
        {
            return dal.GetHoaDon(maKH);
        }

        public DataTable LoadChiTietHoaDon(string maHD)
        {
            return dal.GetChiTietHoaDon(maHD);
        }
    }
}
