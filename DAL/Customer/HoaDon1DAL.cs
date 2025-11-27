using System;
using System.Data;
using System.Data.SqlClient;

namespace QLMuaBanXe.DAL
{
    public class HoaDon1DAL
    {
        private readonly Database db = new Database();

        public DataTable GetHoaDon(string maKH)
        {
            string query = "SELECT MaHD, MaKH, NgayLap, TongTien FROM HoaDon WHERE MaKH=@MaKH";
            SqlParameter[] parameters = { new SqlParameter("@MaKH", maKH) };
            return db.GetData(query, parameters);
        }

        public DataTable GetChiTietHoaDon(string maHD)
        {
            string query = "SELECT MaHD, MaXe, SoLuong, DonGia FROM ChiTietHoaDon WHERE MaHD=@MaHD";
            SqlParameter[] parameters = { new SqlParameter("@MaHD", maHD) };
            return db.GetData(query, parameters);
        }
    }
}
