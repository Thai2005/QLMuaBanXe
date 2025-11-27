using QLMuaBanXe.DAL;
using System;
using System.Collections.Generic;

namespace QLMuaBanXe.BUS
{
    public class XeItem
    {
        public string TenXe { get; set; }
        public double GiaUSD { get; set; }
        public string Anh { get; set; }
        public int SoLuong { get; set; } = 1;
        public double ThanhTien => GiaUSD * SoLuong;
    }

    public class XeBUS
    {
        private readonly XeDAL xeDAL = new XeDAL();
        private readonly HoaDonDAL hdDAL = new HoaDonDAL();

        public List<XeItem> GioHang { get; private set; } = new List<XeItem>();

        /// <summary>
        /// Lấy tất cả xe từ DB
        /// </summary>
        public List<XeItem> GetAllXe()
        {
            var dt = xeDAL.GetAllXe();
            var list = new List<XeItem>();
            foreach (System.Data.DataRow row in dt.Rows)
            {
                double giaUSD = 0;
                if (row["GiaBan"] != DBNull.Value)
                    giaUSD = Convert.ToDouble(row["GiaBan"]) / 25000.0; // TyGiaUSD

                list.Add(new XeItem
                {
                    TenXe = row["TenXe"].ToString(),
                    GiaUSD = giaUSD,
                    Anh = row["Anh"].ToString()
                });
            }
            return list;
        }

        /// <summary>
        /// Thêm xe vào giỏ hàng
        /// </summary>
        public void AddToCart(string tenXe, double giaUSD)
        {
            var item = GioHang.Find(x => x.TenXe == tenXe);
            if (item != null)
                item.SoLuong++;
            else
                GioHang.Add(new XeItem { TenXe = tenXe, GiaUSD = giaUSD });
        }

        /// <summary>
        /// Xóa giỏ hàng
        /// </summary>
        public void ClearCart()
        {
            GioHang.Clear();
        }

        /// <summary>
        /// Tính tổng tiền giỏ hàng
        /// </summary>
        public double GetTongTien()
        {
            double tong = 0;
            foreach (var item in GioHang)
                tong += item.ThanhTien;
            return tong;
        }

        /// <summary>
        /// Lưu giỏ hàng thành hóa đơn
        /// </summary>
        public void LuuHoaDon(string maKH)
        {
            var chiTiet = new List<(string TenXe, int SoLuong, decimal DonGia)>();
            foreach (var item in GioHang)
            {
                chiTiet.Add((item.TenXe, item.SoLuong, (decimal)item.GiaUSD));
            }

            hdDAL.SaveHoaDon(maKH, chiTiet);

            // Xóa giỏ hàng sau khi lưu
            GioHang.Clear();
        }

        /// <summary>
        /// Lấy MaXe từ TenXe (dùng nếu cần)
        /// </summary>
        public object GetMaXe(string tenXe)
        {
            return xeDAL.GetMaXeByTen(tenXe);
        }
    }
}
