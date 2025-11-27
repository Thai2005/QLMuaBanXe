using QLMuaBanXe.DAL;
using System;
using System.Data;
using System.Data.SqlClient;

namespace QLMuaBanXe.BUS
{
    public class LapHoaDonBUS
    {
        private readonly LapHoaDonDAL dal = new LapHoaDonDAL();
        private const decimal TyGiaUSD = 25000m;

        public DataTable LoadMaXe() => dal.GetMaXe();
        public DataTable LoadMaKH() => dal.GetMaKH();
        public decimal LayGiaXe(string maXe) => dal.GetGiaXe(maXe);

    }
}
