using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QLMuaBanXe.DAL
{
    public class LapHoaDonDAL
    {
        private readonly Database db = new Database();

        // --- Khách hàng & Xe ---
        public DataTable GetMaKH()
        {
            string query = "SELECT MaKH FROM KhachHang";
            return db.GetData(query);
        }

        public DataTable GetMaXe()
        {
            string query = "SELECT MaXe FROM Xe";
            return db.GetData(query);
        }
        public decimal GetGiaXe(string maXe)
        {
            string query = "SELECT GiaBan FROM Xe WHERE MaXe=@MaXe";
            SqlParameter[] parameters = { new SqlParameter("@MaXe", maXe) };
            object result = db.ExecuteScalar(query, parameters);
            return result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 0;
        }
         public string GetMaNV(string maTK)
        {
            try
            {
                db.OpenConnect();
                string query = "SELECT MaNV FROM NhanVien WHERE MaTK=@MaTK";

                using (SqlCommand cmd = new SqlCommand(query, db.SqlCon))
                {
                    cmd.Parameters.Add("@MaTK", System.Data.SqlDbType.NVarChar, 10).Value = maTK;
                    object result = cmd.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        return null;

                    return result.ToString();
                }
            }
            finally
            {
                db.CloseConnect();
            }
        }
        public void SaveHoaDon(string maKH, List<(string MaXe, int SoLuong, decimal DonGia)> chiTiet, string maNV)
        {
            const decimal TyGiaUSD = 25000m; // 1 USD = 25,000 VND

            db.OpenConnect();
            SqlTransaction transaction = db.SqlCon.BeginTransaction();

            try
            {
                // 1️⃣ Insert hóa đơn mới
                string insertHD = @"
            INSERT INTO HoaDon (MaKH, MaNV, TongTien, NgayLap)
            VALUES (@MaKH, @MaNV, 0, GETDATE());
            SELECT TOP 1 MaHD FROM HoaDon WHERE MaKH=@MaKH ORDER BY NgayLap DESC";

                SqlCommand cmdHD = new SqlCommand(insertHD, db.SqlCon, transaction);
                cmdHD.Parameters.AddWithValue("@MaKH", maKH);
                cmdHD.Parameters.AddWithValue("@MaNV", maNV);
                object maHDObj = cmdHD.ExecuteScalar();
                if (maHDObj == null || maHDObj == DBNull.Value)
                    throw new Exception("Không lấy được MaHD sau khi insert hóa đơn.");

                string maHD = maHDObj.ToString();
                decimal tongTienHD = 0m;

                // 2️⃣ Thêm chi tiết hóa đơn (bằng USD)
                foreach (var item in chiTiet)
                {
                    // Lấy MaXe từ DB
                    string queryMaXe = "SELECT MaXe FROM Xe WHERE MaXe=@MaXe";
                    SqlCommand cmdMaXe = new SqlCommand(queryMaXe, db.SqlCon, transaction);
                    cmdMaXe.Parameters.AddWithValue("@MaXe", item.MaXe);
                    object maXeObj = cmdMaXe.ExecuteScalar();

                    if (maXeObj == null || maXeObj == DBNull.Value)
                        throw new Exception($"Không tìm thấy MaXe: {item.MaXe}");

                    string maXe = maXeObj.ToString();

                    // Chuyển DonGia từ VND sang USD
                    decimal donGiaUSD = item.DonGia / TyGiaUSD;

                    // Insert chi tiết hóa đơn bằng USD
                    string insertCT = "INSERT INTO ChiTietHoaDon (MaHD, MaXe, SoLuong, DonGia) VALUES (@MaHD,@MaXe,@SoLuong,@DonGia)";
                    SqlCommand cmdCT = new SqlCommand(insertCT, db.SqlCon, transaction);
                    cmdCT.Parameters.AddWithValue("@MaHD", maHD);
                    cmdCT.Parameters.AddWithValue("@MaXe", maXe);
                    cmdCT.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                    cmdCT.Parameters.AddWithValue("@DonGia", donGiaUSD);
                    cmdCT.ExecuteNonQuery();

                    // Cộng tổng tiền hóa đơn bằng USD
                    tongTienHD += item.SoLuong * donGiaUSD;
                }

                // 3️⃣ Cập nhật tổng tiền hóa đơn bằng USD
                string updateHD = "UPDATE HoaDon SET TongTien=@TongTien WHERE MaHD=@MaHD";
                SqlCommand cmdUpdate = new SqlCommand(updateHD, db.SqlCon, transaction);
                cmdUpdate.Parameters.AddWithValue("@TongTien", tongTienHD);
                cmdUpdate.Parameters.AddWithValue("@MaHD", maHD);
                cmdUpdate.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
            finally
            {
                db.CloseConnect();
            }
        }



    }
}
