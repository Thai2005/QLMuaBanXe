using System;
using System.Data;
using System.Data.SqlClient;

namespace QLMuaBanXe.DAL
{
    public class Database : IDisposable
    {
        private readonly string connectionString =
            "Data Source=ADMIN;Initial Catalog=QLMuaBanXe;Integrated Security=True";

        private SqlConnection connection;

        public Database()
        {
            connection = new SqlConnection(connectionString);
        }

        /// <summary>
        /// Property để DAL/BUS có thể tạo transaction
        /// </summary>
        public SqlConnection SqlCon => connection;

        /// <summary>
        /// Mở kết nối công khai
        /// </summary>
        public void OpenConnect()
        {
            if (connection.State == ConnectionState.Closed)
                connection.Open();
        }

        /// <summary>
        /// Đóng kết nối công khai
        /// </summary>
        public void CloseConnect()
        {
            if (connection.State == ConnectionState.Open)
                connection.Close();
        }

        /// <summary>
        /// SELECT – lấy dữ liệu
        /// </summary>
        public DataTable GetData(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                OpenConnect();
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy dữ liệu: " + ex.Message);
            }
            finally
            {
                CloseConnect();
            }
            return dt;
        }

        /// <summary>
        /// INSERT / UPDATE / DELETE – không trả về dữ liệu
        /// </summary>
        public int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            int rowsAffected = 0;
            try
            {
                OpenConnect();
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    rowsAffected = cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thực thi truy vấn: " + ex.Message);
            }
            finally
            {
                CloseConnect();
            }
            return rowsAffected;
        }

        /// <summary>
        /// Lấy giá trị đơn (COUNT, SUM, ...)
        /// </summary>
        public object ExecuteScalar(string query, SqlParameter[] parameters = null)
        {
            object result = null;
            try
            {
                OpenConnect();
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);
                    result = cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
            finally
            {
                CloseConnect();
            }
            return result;
        }

        /// <summary>
        /// Dispose kết nối
        /// </summary>
        public void Dispose()
        {
            if (connection != null)
            {
                if (connection.State != ConnectionState.Closed)
                    connection.Close();
                connection.Dispose();
                connection = null;
            }
        }
    }
}
