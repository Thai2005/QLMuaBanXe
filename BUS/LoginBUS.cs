using System;
using System.Data.SqlClient;
using QLMuaBanXe.DAL;

namespace QLMuaBanXe.BUS
{
    public class LoginBUS
    {
        private readonly LoginDAL dal = new LoginDAL();

        public bool DangNhap(string tenDN, string matKhau, out string maTK, out string vaiTro)
        {
            maTK = null;
            vaiTro = null;

            if (string.IsNullOrWhiteSpace(tenDN) || string.IsNullOrWhiteSpace(matKhau))
                throw new Exception("Tên đăng nhập hoặc mật khẩu không được để trống.");

            // Nếu muốn thêm validate nâng cao
            if (tenDN.Length < 4)
                throw new Exception("Tên đăng nhập phải có ít nhất 4 ký tự.");

            try
            {
                return dal.DangNhap(tenDN, matKhau, out maTK, out vaiTro);
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi cơ sở dữ liệu: " + ex.Message);
            }
        }

        public string LayMaKH(string maTK)
        {
            if (string.IsNullOrWhiteSpace(maTK))
                return null;

            try
            {
                return dal.GetMaKH(maTK);
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi truy vấn mã khách hàng: " + ex.Message);
            }
        }
    }
}
