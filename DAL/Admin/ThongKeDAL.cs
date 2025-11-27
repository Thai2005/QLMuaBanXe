using System;
using System.Data;

namespace QLMuaBanXe.DAL
{
    public class ThongKeDAL
    {
        private readonly Database db = new Database();

        public DataTable LayDoanhThuTheoThang()
        {
            string query = @"
                SELECT MONTH(NgayLap) AS Thang, SUM(TongTien) AS DoanhThu
                FROM HoaDon
                GROUP BY MONTH(NgayLap)
                ORDER BY Thang";
            return db.GetData(query);
        }

        public DataTable LayTop5KhachHang()
        {
            string query = @"
                SELECT TOP 5 
                    KH.MaKH,
                    KH.TenKH,
                    COUNT(HD.MaHD) AS SoDonMua,
                    SUM(HD.TongTien) AS TongMua
                FROM HoaDon HD
                JOIN KhachHang KH ON KH.MaKH = HD.MaKH
                GROUP BY KH.MaKH, KH.TenKH
                ORDER BY TongMua DESC";
            return db.GetData(query);
        }

        public DataTable LayTongDoanhThu()
        {
            return db.GetData("SELECT SUM(TongTien) AS TongDoanhThu FROM HoaDon");
        }

        public DataTable LayHoaDonMax()
        {
            return db.GetData("SELECT TOP 1 TongTien AS HoaDonMax FROM HoaDon ORDER BY TongTien DESC");
        }

        public DataTable LayTongSoHoaDon()
        {
            return db.GetData("SELECT COUNT(MaHD) AS SoHoaDon FROM HoaDon");
        }
    }
}
