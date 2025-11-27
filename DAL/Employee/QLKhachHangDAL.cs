using System;
using System.Data;
using System.Data.SqlClient;

namespace QLMuaBanXe.DAL
{
    public class QLKhachHangDAL
    {
        private readonly Database db = new Database();

        public DataTable LoadAll()
        {
            string query = "SELECT MaKH, TenKH, NgaySinh, SDT, DiaChi, QueQuan FROM KhachHang";
            return db.GetData(query);
        }
        public void ThemKhachHangVaTaiKhoan(string tenKH, string queQuan, DateTime ngaySinh, string sdt, string diaChi)
        {
            db.OpenConnect();
            SqlTransaction tran = db.SqlCon.BeginTransaction();
            try
            {
                // 1️⃣ Thêm tài khoản
                string queryTaiKhoan = @"INSERT INTO TaiKhoan (TenDN, MatKhau)
                                 VALUES (@TenDN, @MatKhau);
                                 SELECT MaTK FROM TaiKhoan WHERE TenDN = @TenDN;";

                string maTK;
                using (SqlCommand cmd = new SqlCommand(queryTaiKhoan, db.SqlCon, tran))
                {
                    string tenDN = "user_" + DateTime.Now.Ticks; // username tạm
                    cmd.Parameters.AddWithValue("@TenDN", tenDN);
                    cmd.Parameters.AddWithValue("@MatKhau", "123");

                    // Lấy MaTK trực tiếp dưới dạng string
                    maTK = cmd.ExecuteScalar()?.ToString();
                    if (string.IsNullOrEmpty(maTK))
                        throw new Exception("Không lấy được MaTK từ bảng TaiKhoan");
                }

                // 2️⃣ Thêm khách hàng
                string queryKH = @"INSERT INTO KhachHang (MaTK, TenKH, QueQuan, NgaySinh, SDT, DiaChi)
                           VALUES (@MaTK, @TenKH, @QueQuan, @NgaySinh, @SDT, @DiaChi)";
                using (SqlCommand cmd = new SqlCommand(queryKH, db.SqlCon, tran))
                {
                    cmd.Parameters.AddWithValue("@MaTK", maTK);
                    cmd.Parameters.AddWithValue("@TenKH", tenKH);
                    cmd.Parameters.AddWithValue("@QueQuan", queQuan);
                    cmd.Parameters.AddWithValue("@NgaySinh", ngaySinh);
                    cmd.Parameters.AddWithValue("@SDT", sdt);
                    cmd.Parameters.AddWithValue("@DiaChi", diaChi);
                    cmd.ExecuteNonQuery();
                }

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
            finally
            {
                db.CloseConnect();
            }
        }




        public void Sua(string maKH, string tenKH, string queQuan, DateTime ngaySinh, string sdt, string diaChi)
        {
            string query = @"UPDATE KhachHang
                             SET TenKH=@TenKH, QueQuan=@QueQuan, NgaySinh=@NgaySinh, SDT=@SDT, DiaChi=@DiaChi
                             WHERE MaKH=@MaKH";
            SqlParameter[] parameters = {
                new SqlParameter("@TenKH", tenKH),
                new SqlParameter("@QueQuan", queQuan),
                new SqlParameter("@NgaySinh", ngaySinh),
                new SqlParameter("@SDT", sdt),
                new SqlParameter("@DiaChi", diaChi),
                new SqlParameter("@MaKH", maKH)
            };
            db.ExecuteNonQuery(query, parameters);
        }

        public void Xoa(string maKH)
        {
            db.OpenConnect();
            SqlTransaction tran = db.SqlCon.BeginTransaction();
            try
            {
                // Xóa KhachHang
                string queryXoaKH = "DELETE FROM KhachHang WHERE MaKH=@MaKH";
                using (SqlCommand cmd = new SqlCommand(queryXoaKH, db.SqlCon, tran))
                {
                    cmd.Parameters.AddWithValue("@MaKH", maKH);
                    cmd.ExecuteNonQuery();
                }

                // Xóa tài khoản liên quan (nếu có)
                string queryXoaTK = "DELETE FROM TaiKhoan WHERE MaTK=@MaKH";
                using (SqlCommand cmd = new SqlCommand(queryXoaTK, db.SqlCon, tran))
                {
                    cmd.Parameters.AddWithValue("@MaKH", maKH);
                    cmd.ExecuteNonQuery();
                }

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
            finally
            {
                db.CloseConnect();
            }
        }

        public DataTable TimKiem(string tenKH, string diaChi, string queQuan, string sdt)
        {
            string query = @"
                SELECT MaKH, TenKH, NgaySinh, SDT, DiaChi, QueQuan
                FROM KhachHang
                WHERE (@TenKH = '' OR TenKH LIKE @TenKHLike)
                  AND (@DiaChi = '' OR DiaChi LIKE @DiaChiLike)
                  AND (@QueQuan = '' OR QueQuan LIKE @QueQuanLike)
                  AND (@SDT = '' OR SDT LIKE @SDTLike)";

            SqlParameter[] parameters = {
                new SqlParameter("@TenKH", tenKH),
                new SqlParameter("@TenKHLike", "%" + tenKH + "%"),
                new SqlParameter("@DiaChi", diaChi),
                new SqlParameter("@DiaChiLike", "%" + diaChi + "%"),
                new SqlParameter("@QueQuan", queQuan),
                new SqlParameter("@QueQuanLike", "%" + queQuan + "%"),
                new SqlParameter("@SDT", sdt),
                new SqlParameter("@SDTLike", "%" + sdt + "%")
            };
            return db.GetData(query, parameters);
        }
    }
}
