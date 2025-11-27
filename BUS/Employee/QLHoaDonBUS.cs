using QLMuaBanXe.DAL;
using System;
using System.Data;
using System.Data.SqlClient;

namespace QLMuaBanXe.BUS
{
    public class QLHoaDonBUS
    {
        private readonly QLHoaDonDAL dal = new QLHoaDonDAL();
        private const decimal TyGiaUSD = 25000m;

        public DataTable LoadHoaDon() => dal.GetHoaDon();
        public DataTable LoadHoaDonByMaKH(string maKH) => dal.GetHoaDonByMaKH(maKH);
        public DataTable LoadChiTietHoaDon(string maHD) => dal.GetChiTietHoaDon(maHD);
        public DataTable LoadXe() => dal.GetAllXe();

        public void ThemChiTietHoaDon(string maHD, string maXe, int soLuong)
        {
            decimal giaVND = dal.GetGiaXe(maXe);
            decimal giaUSD = Math.Round(giaVND / TyGiaUSD, 2);
            dal.InsertChiTietHoaDon(maHD, maXe, soLuong, giaUSD);
            dal.CapNhatTongTien(maHD);
        }

        public void SuaChiTietHoaDon(string maHD, string oldMaXe, string newMaXe, int soLuong)
        {
            dal.UpdateChiTietHoaDon(maHD, oldMaXe, newMaXe, soLuong);
            dal.CapNhatTongTien(maHD);
        }

        public void XoaChiTietHoaDon(string maHD, string maXe)
        {
            dal.DeleteChiTietHoaDon(maHD, maXe);
            dal.CapNhatTongTien(maHD);
        }

        public void SuaHoaDon(string maHD, string maKH, DateTime ngayLap)
        {
            dal.UpdateHoaDon(maHD, maKH, ngayLap);
        }

        public void XoaHoaDon(string maHD)
        {
            dal.DeleteHoaDon(maHD);
        }
        public void ThemHoaDon(string maHD, string maKH, DateTime ngayLap)
        {
            dal.InsertHoaDon(maHD, maKH, ngayLap);
        }

    }
}
