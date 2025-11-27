using System.Data;
using QLMuaBanXe.DAL;

namespace QLMuaBanXe.BUS
{
    public class TaiKhoanBUS
    {
        private readonly TaiKhoanDAL dal = new TaiKhoanDAL();

        public DataTable LayDanhSachKhachHang() => dal.LayDanhSachKhachHang();

        public bool ThemTaiKhoan(string tenDN, string matKhau, string vaiTro)
        {
            if (string.IsNullOrWhiteSpace(tenDN) || string.IsNullOrWhiteSpace(matKhau))
                return false;
            return dal.ThemTaiKhoan(tenDN, matKhau, vaiTro);
        }

        public bool CapNhatTaiKhoan(string maTK, string tenDN, string matKhau, string vaiTro)
        {
            if (string.IsNullOrWhiteSpace(maTK)) return false;
            return dal.CapNhatTaiKhoan(maTK, tenDN, matKhau, vaiTro);
        }

        public bool XoaTaiKhoan(string maTK)
        {
            if (string.IsNullOrWhiteSpace(maTK)) return false;
            return dal.XoaTaiKhoan(maTK);
        }

        public DataTable TimKiem(string tenDN, string matKhau, string vaiTro)
            => dal.TimKiem(tenDN, matKhau, vaiTro);
    }
}
