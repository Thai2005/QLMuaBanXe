using System;
using System.Data;
using System.Data.SqlClient;

namespace QLMuaBanXe.DAL
{
    public class QLKhoDAL
    {
        private readonly Database db = new Database();

        public DataTable LoadAll()
        {
            string query = "SELECT MaXe, TenXe, HangXe, GiaBan, NamSX, SoLuong, TinhTrang, Anh FROM Xe";
            return db.GetData(query);
        }

        public void Them(string tenXe, string hangXe, string namSX, decimal giaBan, int soLuong, string anh)
        {
            // 1️⃣ Lấy MaXe mới
            string maXeMoi;
            string queryMaXe = "SELECT MAX(MaXe) FROM Xe";
            object result = db.ExecuteScalar(queryMaXe);
            if (result == null || result == DBNull.Value)
                maXeMoi = "XE001";
            else
            {
                string maxMa = result.ToString(); // ví dụ "XE012"
                int num = int.Parse(maxMa.Substring(2)) + 1; // lấy số và cộng 1
                maXeMoi = "XE" + num.ToString("D3"); // "XE013"
            }

            // 2️⃣ Thêm vào DB (TinhTrang tự default 'Moi')
            string query = @"INSERT INTO Xe (MaXe, TenXe, HangXe, NamSX, GiaBan, SoLuong, Anh) 
                     VALUES (@MaXe, @TenXe, @HangXe, @NamSX, @GiaBan, @SoLuong, @Anh)";

            SqlParameter[] parameters = {
        new SqlParameter("@MaXe", maXeMoi),
        new SqlParameter("@TenXe", tenXe),
        new SqlParameter("@HangXe", hangXe),
        new SqlParameter("@NamSX", namSX),
        new SqlParameter("@GiaBan", giaBan),
        new SqlParameter("@SoLuong", soLuong),
        new SqlParameter("@Anh", anh)
    };

            db.ExecuteNonQuery(query, parameters);
        }


        public void Sua(string maXe, string tenXe, string hangXe, string namSX, decimal giaBan, int soLuong, string anh)
        {
            string query = @"UPDATE Xe 
                             SET TenXe=@TenXe, HangXe=@HangXe, NamSX=@NamSX, GiaBan=@GiaBan, SoLuong=@SoLuong, Anh=@Anh 
                             WHERE MaXe=@MaXe";
            SqlParameter[] parameters = {
                new SqlParameter("@TenXe", tenXe),
                new SqlParameter("@HangXe", hangXe),
                new SqlParameter("@NamSX", namSX),
                new SqlParameter("@GiaBan", giaBan),
                new SqlParameter("@SoLuong", soLuong),
                new SqlParameter("@Anh", anh),
                new SqlParameter("@MaXe", maXe)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        public void Xoa(string maXe)
        {
            string query = "DELETE FROM Xe WHERE MaXe=@MaXe";
            SqlParameter[] parameters = { new SqlParameter("@MaXe", maXe) };
            db.ExecuteNonQuery(query, parameters);
        }

        public DataTable TimKiem(string tenXe, string hangXe)
        {
            string query = @"
                SELECT MaXe, TenXe, HangXe, GiaBan, NamSX, SoLuong, TinhTrang, Anh
                FROM Xe
                WHERE (@TenXe = '' OR TenXe LIKE @TenXeLike)
                  AND (@HangXe = '' OR HangXe LIKE @HangXeLike)";
            SqlParameter[] parameters = {
                new SqlParameter("@TenXe", tenXe),
                new SqlParameter("@TenXeLike", "%" + tenXe + "%"),
                new SqlParameter("@HangXe", hangXe),
                new SqlParameter("@HangXeLike", "%" + hangXe + "%")
            };
            return db.GetData(query, parameters);
        }
    }
}
