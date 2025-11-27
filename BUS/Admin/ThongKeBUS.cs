using System;
using System.Data;
using QLMuaBanXe.DAL;

namespace QLMuaBanXe.BUS
{
    public class ThongKeBUS
    {
        private readonly ThongKeDAL dal = new ThongKeDAL();

        public DataTable LayDoanhThuTheoThang() => dal.LayDoanhThuTheoThang();

        public DataTable LayTop5KhachHang() => dal.LayTop5KhachHang();

        public double LayTongDoanhThu()
        {
            DataTable dt = dal.LayTongDoanhThu();
            return dt.Rows[0]["TongDoanhThu"] == DBNull.Value ? 0 : Convert.ToDouble(dt.Rows[0]["TongDoanhThu"]);
        }

        public double LayHoaDonMax()
        {
            DataTable dt = dal.LayHoaDonMax();
            return dt.Rows.Count > 0 ? Convert.ToDouble(dt.Rows[0]["HoaDonMax"]) : 0;
        }

        public int LayTongSoHoaDon()
        {
            DataTable dt = dal.LayTongSoHoaDon();
            return dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0]["SoHoaDon"]) : 0;
        }
    }
}
