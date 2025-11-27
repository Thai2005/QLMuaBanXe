using System.Data;
using System.Data.SqlClient;

namespace QLMuaBanXe.DAL
{
    public class XeDAL
    {
        private readonly Database db = new Database();

        public DataTable GetAllXe()
        {
            string query = "SELECT TenXe, GiaBan, Anh FROM Xe";
            return db.GetData(query);
        }

        public object GetMaXeByTen(string tenXe)
        {
            string query = "SELECT MaXe FROM Xe WHERE TenXe=@TenXe";
            SqlParameter[] parameters = { new SqlParameter("@TenXe", tenXe) };
            return db.ExecuteScalar(query, parameters);
        }
    }
}
