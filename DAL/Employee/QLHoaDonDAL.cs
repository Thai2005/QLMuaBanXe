using System;
using System.Data;
using System.Data.SqlClient;

namespace QLMuaBanXe.DAL
{
    public class QLHoaDonDAL
    {
        private readonly Database db = new Database();

        // --- Hóa đơn ---
        public DataTable GetHoaDon()
        {
            string query = "SELECT MaHD, MaKH, NgayLap, TongTien, MaNV FROM HoaDon";
            return db.GetData(query);
        }

        public DataTable GetHoaDonByMaKH(string maKH)
        {
            string query = "SELECT MaHD, MaKH, NgayLap, TongTien FROM HoaDon WHERE MaKH LIKE @MaKH";
            SqlParameter[] parameters = { new SqlParameter("@MaKH", "%" + maKH + "%") };
            return db.GetData(query, parameters);
        }

        public void InsertHoaDon(string maKH, DateTime ngayLap)
        {
            string query = "INSERT INTO HoaDon (MaKH, NgayLap, TongTien) VALUES (@MaKH, @NgayLap, 0)";
            SqlParameter[] parameters = {
                new SqlParameter("@MaKH", maKH),
                new SqlParameter("@NgayLap", ngayLap)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        public void UpdateHoaDon(string maHD, string maKH, DateTime ngayLap)
        {
            string query = "UPDATE HoaDon SET MaKH=@MaKH, NgayLap=@NgayLap WHERE MaHD=@MaHD";
            SqlParameter[] parameters = {
                new SqlParameter("@MaHD", maHD),
                new SqlParameter("@MaKH", maKH),
                new SqlParameter("@NgayLap", ngayLap)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        public void DeleteHoaDon(string maHD)
        {
            db.OpenConnect();
            SqlTransaction transaction = db.SqlCon.BeginTransaction();
            try
            {
                string queryChiTiet = "DELETE FROM ChiTietHoaDon WHERE MaHD=@MaHD";
                using (SqlCommand cmd = new SqlCommand(queryChiTiet, db.SqlCon, transaction))
                {
                    cmd.Parameters.AddWithValue("@MaHD", maHD);
                    cmd.ExecuteNonQuery();
                }

                string queryHD = "DELETE FROM HoaDon WHERE MaHD=@MaHD";
                using (SqlCommand cmd = new SqlCommand(queryHD, db.SqlCon, transaction))
                {
                    cmd.Parameters.AddWithValue("@MaHD", maHD);
                    cmd.ExecuteNonQuery();
                }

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

        // --- Chi tiết hóa đơn ---
        public DataTable GetChiTietHoaDon(string maHD)
        {
            string query = "SELECT MaHD, MaXe, SoLuong, DonGia FROM ChiTietHoaDon WHERE MaHD=@MaHD";
            SqlParameter[] parameters = { new SqlParameter("@MaHD", maHD) };
            return db.GetData(query, parameters);
        }

        public void InsertChiTietHoaDon(string maHD, string maXe, int soLuong, decimal donGia)
        {
            string query = @"
        IF EXISTS (SELECT 1 FROM ChiTietHoaDon WHERE MaHD=@MaHD AND MaXe=@MaXe)
            UPDATE ChiTietHoaDon 
            SET SoLuong = SoLuong + @SoLuong
            WHERE MaHD=@MaHD AND MaXe=@MaXe
        ELSE
            INSERT INTO ChiTietHoaDon (MaHD, MaXe, SoLuong, DonGia)
            VALUES (@MaHD, @MaXe, @SoLuong, @DonGia)";
            SqlParameter[] parameters = {
        new SqlParameter("@MaHD", maHD),
        new SqlParameter("@MaXe", maXe),
        new SqlParameter("@SoLuong", soLuong),
        new SqlParameter("@DonGia", donGia)
    };
            db.ExecuteNonQuery(query, parameters);
        }
        public void UpdateTongTienHoaDon(string maHD, decimal tongTien)
        {
            string query = "UPDATE HoaDon SET TongTien=@TongTien WHERE MaHD=@MaHD";
            SqlParameter[] parameters = {
        new SqlParameter("@MaHD", maHD),
        new SqlParameter("@TongTien", tongTien)
    };
            db.ExecuteNonQuery(query, parameters);
        }

        public void UpdateChiTietHoaDon(string maHD, string oldMaXe, string newMaXe, int soLuong)
        {
            string query = "UPDATE ChiTietHoaDon SET MaXe=@NewMaXe, SoLuong=@SoLuong WHERE MaHD=@MaHD AND MaXe=@OldMaXe";
            SqlParameter[] parameters = {
                new SqlParameter("@MaHD", maHD),
                new SqlParameter("@OldMaXe", oldMaXe),
                new SqlParameter("@NewMaXe", newMaXe),
                new SqlParameter("@SoLuong", soLuong)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        public void DeleteChiTietHoaDon(string maHD, string maXe)
        {
            string query = "DELETE FROM ChiTietHoaDon WHERE MaHD=@MaHD AND MaXe=@MaXe";
            SqlParameter[] parameters = {
                new SqlParameter("@MaHD", maHD),
                new SqlParameter("@MaXe", maXe)
            };
            db.ExecuteNonQuery(query, parameters);
        }
        public void InsertHoaDon(string maHD, string maKH, DateTime ngayLap)
        {
            string query = "INSERT INTO HoaDon (MaHD, MaKH, NgayLap, TongTien) VALUES (@MaHD, @MaKH, @NgayLap, 0)";
            SqlParameter[] parameters = {
        new SqlParameter("@MaHD", maHD),
        new SqlParameter("@MaKH", maKH),
        new SqlParameter("@NgayLap", ngayLap)
    };
            db.ExecuteNonQuery(query, parameters);
        }
        public void CapNhatTongTien(string maHD)
        {
            string query = @"UPDATE HoaDon
                             SET TongTien = ISNULL((SELECT SUM(SoLuong * DonGia) FROM ChiTietHoaDon WHERE MaHD=@MaHD), 0)
                             WHERE MaHD=@MaHD";
            SqlParameter[] parameters = { new SqlParameter("@MaHD", maHD) };
            db.ExecuteNonQuery(query, parameters);
        }

        // --- Xe ---
        public DataTable GetAllXe()
        {
            string query = "SELECT MaXe, GiaBan FROM Xe";
            return db.GetData(query);
        }

        public decimal GetGiaXe(string maXe)
        {
            string query = "SELECT GiaBan FROM Xe WHERE MaXe=@MaXe";
            SqlParameter[] parameters = { new SqlParameter("@MaXe", maXe) };
            object result = db.ExecuteScalar(query, parameters);
            return result != null && result != DBNull.Value ? Convert.ToDecimal(result) : 0;
        }
    }
}
