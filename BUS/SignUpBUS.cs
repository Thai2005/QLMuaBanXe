using QLMuaBanXe.DAL;
using System;
using System.Data.SqlClient;

namespace QLMuaBanXe.BUS
{
    public class SignUpBUS
    {
        private readonly SignUpDAL dal = new SignUpDAL();

        public bool DangKyTaiKhoan(string tenDN, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDN) || string.IsNullOrWhiteSpace(matKhau))
                throw new Exception("Tên đăng nhập và mật khẩu không được để trống.");

            // Kiểm tra độ dài hợp lệ
            if (tenDN.Length < 4)
                throw new Exception("Tên đăng nhập phải có ít nhất 4 ký tự.");
            if (matKhau.Length < 4)
                throw new Exception("Mật khẩu phải có ít nhất 4 ký tự.");

            try
            {
                bool result = dal.InsertTaiKhoan(tenDN, matKhau);
                return result;
            }
            catch (SqlException ex)
            {
                // 2627 và 2601 = lỗi trùng UNIQUE KEY hoặc trùng INDEX
                if (ex.Number == 2627 || ex.Number == 2601)
                    throw new Exception("Tên đăng nhập đã tồn tại!");

                throw new Exception("Lỗi hệ thống: " + ex.Message);
            }
        }
    }
}
