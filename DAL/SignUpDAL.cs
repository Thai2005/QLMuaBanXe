using System;
using System.Data.SqlClient;

namespace QLMuaBanXe.DAL
{
    public class SignUpDAL
    {
        private readonly Database db = new Database();

        public bool InsertTaiKhoan(string tenDN, string matKhau)
        {
            try
            {
                db.OpenConnect();
                string query = "INSERT INTO TaiKhoan(TenDN, MatKhau) VALUES (@TenDN, @MatKhau)";

                using (SqlCommand cmd = new SqlCommand(query, db.SqlCon))
                {
                    cmd.Parameters.AddWithValue("@TenDN", tenDN);
                    cmd.Parameters.AddWithValue("@MatKhau", matKhau);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException)
            {
                throw;
            }
            finally
            {
                db.CloseConnect();
            }
        }
    }
}
