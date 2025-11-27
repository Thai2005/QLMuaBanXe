using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace QLMuaBanXe.DAL
{
    public class HoaDonDAL
    {
        private readonly Database db = new Database();

        /// <summary>
        /// Lưu hóa đơn và chi tiết hóa đơn trong 1 transaction
        /// </summary>
        /// 

        public void SaveHoaDon(string maKH, List<(string TenXe, int SoLuong, decimal DonGia)> chiTiet)
        {
            db.OpenConnect();
            SqlTransaction transaction = db.SqlCon.BeginTransaction();

            try
            {
                // 1. Insert hóa đơn mới
                string insertHD = @"INSERT INTO HoaDon (MaKH, MaNV, TongTien, NgayLap)
                                    VALUES (@MaKH, NULL, 0, GETDATE());
                                    SELECT TOP 1 MaHD FROM HoaDon WHERE MaKH=@MaKH ORDER BY NgayLap DESC";
                SqlCommand cmdHD = new SqlCommand(insertHD, db.SqlCon, transaction);
                cmdHD.Parameters.AddWithValue("@MaKH", maKH);
                string maHD = cmdHD.ExecuteScalar().ToString();

                decimal tongTienHD = 0;

                // 2. Thêm chi tiết hóa đơn
                foreach (var item in chiTiet)
                {
                    // Lấy MaXe từ TenXe
                    string queryMaXe = "SELECT MaXe FROM Xe WHERE TenXe=@TenXe";
                    SqlCommand cmdMaXe = new SqlCommand(queryMaXe, db.SqlCon, transaction);
                    cmdMaXe.Parameters.AddWithValue("@TenXe", item.TenXe);
                    object maXeObj = cmdMaXe.ExecuteScalar();
                    if (maXeObj == null) throw new Exception($"Không tìm thấy MaXe cho xe: {item.TenXe}");
                    string maXe = maXeObj.ToString();

                    // Insert chi tiết
                    string insertCT = "INSERT INTO ChiTietHoaDon (MaHD, MaXe, SoLuong, DonGia) VALUES (@MaHD,@MaXe,@SoLuong,@DonGia)";
                    SqlCommand cmdCT = new SqlCommand(insertCT, db.SqlCon, transaction);
                    cmdCT.Parameters.AddWithValue("@MaHD", maHD);
                    cmdCT.Parameters.AddWithValue("@MaXe", maXe);
                    cmdCT.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                    cmdCT.Parameters.AddWithValue("@DonGia", item.DonGia);
                    cmdCT.ExecuteNonQuery();

                    tongTienHD += item.SoLuong * item.DonGia;
                }

                // 3. Cập nhật tổng tiền hóa đơn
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
