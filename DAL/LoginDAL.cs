using System;
using System.Data.SqlClient;

namespace QLMuaBanXe.DAL
{
    public class LoginDAL
    {
        private readonly Database db = new Database();

        public bool DangNhap(string tenDN, string matKhau, out string maTK, out string vaiTro)
        {
            maTK = null;
            vaiTro = null;

            try
            {
                db.OpenConnect();
                string query = "SELECT MaTK, VaiTro FROM TaiKhoan WHERE TenDN=@TenDN AND MatKhau=@MatKhau";

                using (SqlCommand cmd = new SqlCommand(query, db.SqlCon))
                {
                    cmd.Parameters.Add("@TenDN", System.Data.SqlDbType.NVarChar, 30).Value = tenDN;
                    cmd.Parameters.Add("@MatKhau", System.Data.SqlDbType.NVarChar, 64).Value = matKhau;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            maTK = reader["MaTK"].ToString();
                            vaiTro = reader["VaiTro"].ToString();
                            return true;
                        }
                        return false;
                    }
                }
            }
            finally
            {
                db.CloseConnect();
            }
        }

        public string GetMaKH(string maTK)
        {
            try
            {
                db.OpenConnect();
                string query = "SELECT MaKH FROM KhachHang WHERE MaTK=@MaTK";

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
    }
}
