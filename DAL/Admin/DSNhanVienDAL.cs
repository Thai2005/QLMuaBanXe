using System;
using System.Data;
using System.Data.SqlClient;

namespace QLMuaBanXe.DAL
{
    public class NhanVienDAL
    {
        private readonly Database db = new Database();

        public DataTable GetAll()
        {
            string query = "SELECT MaNV, TenNV, NgaySinh, SDT, DiaChi, QueQuan, ChucVu, ThamNien FROM NhanVien";
            return db.GetData(query);
        }

        public int Insert(string tenNV, DateTime ngaySinh, string sdt, string diaChi, string queQuan)
        {
            string query = @"INSERT INTO NhanVien (TenNV, NgaySinh, SDT, DiaChi, QueQuan)
                             VALUES (@TenNV, @NgaySinh, @SDT, @DiaChi, @QueQuan)";
            SqlParameter[] prms =
            {
                new SqlParameter("@TenNV", tenNV),
                new SqlParameter("@NgaySinh", ngaySinh),
                new SqlParameter("@SDT", sdt),
                new SqlParameter("@DiaChi", diaChi),
                new SqlParameter("@QueQuan", queQuan)
            };
            return db.ExecuteNonQuery(query, prms);
        }

        public int Update(string maNV, string tenNV, DateTime ngaySinh, string sdt, string diaChi, string queQuan)
        {
            string query = @"UPDATE NhanVien
                             SET TenNV=@TenNV, NgaySinh=@NgaySinh, SDT=@SDT, DiaChi=@DiaChi, QueQuan=@QueQuan
                             WHERE MaNV=@MaNV";
            SqlParameter[] prms =
            {
                new SqlParameter("@TenNV", tenNV),
                new SqlParameter("@NgaySinh", ngaySinh),
                new SqlParameter("@SDT", sdt),
                new SqlParameter("@DiaChi", diaChi),
                new SqlParameter("@QueQuan", queQuan),
                new SqlParameter("@MaNV", maNV)
            };
            return db.ExecuteNonQuery(query, prms);
        }

        public int Delete(string maNV)
        {
            string query = "DELETE FROM NhanVien WHERE MaNV=@MaNV";
            SqlParameter[] prms = { new SqlParameter("@MaNV", maNV) };
            return db.ExecuteNonQuery(query, prms);
        }

        public DataTable Search(string tenNV, string sdt, string diaChi, string queQuan)
        {
            string query = @"
                SELECT MaNV, TenNV, NgaySinh, SDT, DiaChi, QueQuan, ChucVu, ThamNien
                FROM NhanVien
                WHERE (@TenNV = '' OR TenNV LIKE @TenNVLike)
                  AND (@SDT = '' OR SDT LIKE @SDTLike)
                  AND (@DiaChi = '' OR DiaChi LIKE @DiaChiLike)
                  AND (@QueQuan = '' OR QueQuan LIKE @QueQuanLike)";

            SqlParameter[] prms =
            {
                new SqlParameter("@TenNV", tenNV),
                new SqlParameter("@TenNVLike", "%" + tenNV + "%"),
                new SqlParameter("@SDT", sdt),
                new SqlParameter("@SDTLike", "%" + sdt + "%"),
                new SqlParameter("@DiaChi", diaChi),
                new SqlParameter("@DiaChiLike", "%" + diaChi + "%"),
                new SqlParameter("@QueQuan", queQuan),
                new SqlParameter("@QueQuanLike", "%" + queQuan + "%")
            };

            return db.GetData(query, prms);
        }
    }
}
