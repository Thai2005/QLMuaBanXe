using System;
using System.Data;
using QLMuaBanXe.DAL;

namespace QLMuaBanXe.BUS
{
    public class NhanVienBUS
    {
        private readonly NhanVienDAL dal = new NhanVienDAL();

        public DataTable LayDanhSachNhanVien()
        {
            return dal.GetAll();
        }

        public bool ThemNhanVien(string tenNV, DateTime ngaySinh, string sdt, string diaChi, string queQuan)
        {
            if (string.IsNullOrWhiteSpace(tenNV)) throw new Exception("Tên nhân viên không được để trống!");
            return dal.Insert(tenNV, ngaySinh, sdt, diaChi, queQuan) > 0;
        }

        public bool SuaNhanVien(string maNV, string tenNV, DateTime ngaySinh, string sdt, string diaChi, string queQuan)
        {
            if (string.IsNullOrWhiteSpace(maNV)) throw new Exception("Mã nhân viên không hợp lệ!");
            return dal.Update(maNV, tenNV, ngaySinh, sdt, diaChi, queQuan) > 0;
        }

        public bool XoaNhanVien(string maNV)
        {
            return dal.Delete(maNV) > 0;
        }

        public DataTable TimKiem(string tenNV, string sdt, string diaChi, string queQuan)
        {
            return dal.Search(tenNV, sdt, diaChi, queQuan);
        }
    }
}
