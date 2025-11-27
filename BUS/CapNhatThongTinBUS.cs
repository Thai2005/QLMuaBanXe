using System;
using System.Data;
using QLMuaBanXe.DAL;

namespace QLMuaBanXe.BUS
{
    public class CapNhatThongTinBUS
    {
        private readonly CapNhatThongTinDAL dal = new CapNhatThongTinDAL();

        public DataTable LoadThongTin(string maTK)
        {
            return dal.GetThongTinByMaTK(maTK);
        }

        public bool ValidateInputs(string tenKH, string queQuan, string sdt, string diaChi, DateTime ngaySinh, out string errorMsg)
        {
            errorMsg = "";
            bool valid = true;

            if (string.IsNullOrWhiteSpace(tenKH))
            {
                errorMsg += "- Họ tên không được để trống.\n";
                valid = false;
            }

            if (ngaySinh > DateTime.Now)
            {
                errorMsg += "- Ngày sinh không hợp lệ.\n";
                valid = false;
            }

            if (sdt.Length < 9 || sdt.Length > 11 || !long.TryParse(sdt, out _))
            {
                errorMsg += "- Số điện thoại phải là 9-11 chữ số.\n";
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(queQuan))
            {
                errorMsg += "- Quê quán không được để trống.\n";
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(diaChi))
            {
                errorMsg += "- Địa chỉ không được để trống.\n";
                valid = false;
            }

            return valid;
        }

        public string CapNhatThongTin(string maTK, string tenKH, string queQuan, DateTime ngaySinh,
                                      string sdt, string diaChi)
        {
            bool tonTai = dal.KhachHangTonTai(maTK);

            if (!tonTai)
            {
                return dal.InsertKhachHang(maTK, tenKH, queQuan, ngaySinh, sdt, diaChi);
            }
            else
            {
                dal.UpdateKhachHang(maTK, tenKH, queQuan, ngaySinh, sdt, diaChi);
                return dal.GetMaKH(maTK);
            }
        }
    }
}
