using System;
using System.Data;
using System.Data.SqlClient;

namespace QLMuaBanXe.DAL
{
    public class CapNhatThongTinDAL
    {
        private readonly Database db = new Database();

        public DataTable GetThongTinByMaTK(string maTK)
        {
            string query = "SELECT * FROM KhachHang WHERE MaTK = @MaTK";
            SqlParameter[] param = { new SqlParameter("@MaTK", maTK) };
            return db.GetData(query, param);
        }

        public bool KhachHangTonTai(string maTK)
        {
            string query = "SELECT COUNT(*) FROM KhachHang WHERE MaTK = @MaTK";
            SqlParameter[] param = { new SqlParameter("@MaTK", maTK) };
            int result = (int)db.ExecuteScalar(query, param);
            return result > 0;
        }

        public string InsertKhachHang(string maTK, string tenKH, string queQuan, DateTime ngaySinh, string sdt, string diaChi)
        {
            string query = @"
                INSERT INTO KhachHang(MaTK, TenKH, QueQuan, NgaySinh, SDT, DiaChi)
                VALUES (@MaTK, @TenKH, @QueQuan, @NgaySinh, @SDT, @DiaChi);
                SELECT MaKH FROM KhachHang WHERE MaTK = @MaTK;
            ";

            SqlParameter[] param =
            {
                new SqlParameter("@MaTK", maTK),
                new SqlParameter("@TenKH", tenKH),
                new SqlParameter("@QueQuan", queQuan),
                new SqlParameter("@NgaySinh", ngaySinh),
                new SqlParameter("@SDT", sdt),
                new SqlParameter("@DiaChi", diaChi)
            };

            object result = db.ExecuteScalar(query, param);
            return result?.ToString();
        }

        public bool UpdateKhachHang(string maTK, string tenKH, string queQuan, DateTime ngaySinh, string sdt, string diaChi)
        {
            string query = @"
                UPDATE KhachHang SET
                    TenKH = @TenKH,
                    QueQuan = @QueQuan,
                    NgaySinh = @NgaySinh,
                    SDT = @SDT,
                    DiaChi = @DiaChi
                WHERE MaTK = @MaTK";

            SqlParameter[] param =
            {
                new SqlParameter("@MaTK", maTK),
                new SqlParameter("@TenKH", tenKH),
                new SqlParameter("@QueQuan", queQuan),
                new SqlParameter("@NgaySinh", ngaySinh),
                new SqlParameter("@SDT", sdt),
                new SqlParameter("@DiaChi", diaChi)
            };

            return db.ExecuteNonQuery(query, param) > 0;
        }

        public string GetMaKH(string maTK)
        {
            string query = "SELECT MaKH FROM KhachHang WHERE MaTK = @MaTK";
            SqlParameter[] param = { new SqlParameter("@MaTK", maTK) };
            object result = db.ExecuteScalar(query, param);
            return result?.ToString();
        }
    }
}
