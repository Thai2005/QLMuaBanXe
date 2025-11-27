using System;
using System.Data;
using System.Data.SqlClient;

namespace QLMuaBanXe.DAL
{
    public class TaiKhoanDAL
    {
        private readonly Database db = new Database();

        public DataTable LayDanhSachKhachHang()
        {
            string query = "SELECT MaTK, TenDN, MatKhau, VaiTro FROM TaiKhoan";
            return db.GetData(query);
        }

        public bool ThemTaiKhoan(string tenDN, string matKhau, string vaiTro)
        {
            string query = "INSERT INTO TaiKhoan (TenDN, MatKhau, VaiTro) VALUES (@TenDN, @MatKhau, @VaiTro)";
            SqlParameter[] parameters = {
                new SqlParameter("@TenDN", tenDN),
                new SqlParameter("@MatKhau", matKhau),
                new SqlParameter("@VaiTro", vaiTro)
            };
            return db.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool CapNhatTaiKhoan(string maTK, string tenDN, string matKhau, string vaiTro)
        {
            string query = "UPDATE TaiKhoan SET TenDN=@TenDN, MatKhau=@MatKhau, VaiTro=@VaiTro WHERE MaTK=@MaTK";
            SqlParameter[] parameters = {
                new SqlParameter("@MaTK", maTK),
                new SqlParameter("@TenDN", tenDN),
                new SqlParameter("@MatKhau", matKhau),
                new SqlParameter("@VaiTro", vaiTro)
            };
            return db.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool XoaTaiKhoan(string maTK)
        {
            db.OpenConnect();
            SqlTransaction tran = db.SqlCon.BeginTransaction();
            try
            {
                // 1️⃣ Xóa Khách hàng liên quan
                string queryKH = "DELETE FROM KhachHang WHERE MaTK = @MaTK";
                using (SqlCommand cmdKH = new SqlCommand(queryKH, db.SqlCon, tran))
                {
                    cmdKH.Parameters.AddWithValue("@MaTK", maTK);
                    cmdKH.ExecuteNonQuery();
                }

                // 2️⃣ Xóa TaiKhoan
                string queryTK = "DELETE FROM TaiKhoan WHERE MaTK = @MaTK";
                using (SqlCommand cmdTK = new SqlCommand(queryTK, db.SqlCon, tran))
                {
                    cmdTK.Parameters.AddWithValue("@MaTK", maTK);
                    cmdTK.ExecuteNonQuery();
                }

                tran.Commit();
                return true;
            }
            catch
            {
                tran.Rollback();
                throw; // hoặc return false nếu muốn
            }
            finally
            {
                db.CloseConnect();
            }
        }


        public DataTable TimKiem(string tenDN, string matKhau, string vaiTro)
        {
            string query = @"
                SELECT MaTK, TenDN, MatKhau, VaiTro 
                FROM TaiKhoan
                WHERE (@TenDN = '' OR TenDN LIKE @TenDNLike)
                  AND (@MatKhau = '' OR MatKhau LIKE @MatKhauLike)
                  AND (@VaiTro = '' OR VaiTro LIKE @VaiTroLike)
                  ";

            SqlParameter[] parameters = {
                new SqlParameter("@TenDN", tenDN),
                new SqlParameter("@TenDNLike", "%" + tenDN + "%"),
                new SqlParameter("@MatKhau", matKhau),
                new SqlParameter("@MatKhauLike", "%" + matKhau + "%"),
                new SqlParameter("@VaiTro", vaiTro),
                new SqlParameter("@VaiTroLike", "%" + vaiTro + "%")
            };

            return db.GetData(query, parameters);
        }
    }
}
