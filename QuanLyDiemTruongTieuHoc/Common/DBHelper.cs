using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyDiemTruongTieuHoc.Common
{
    public class DBHelper
    {
        static string connStr = @"Data Source=.\SQLEXPRESS;Initial Catalog=QLDTTH;Integrated Security=True;TrustServerCertificate=True";

        // =========================
        // 1. LOAD DATA (SELECT)
        // =========================
        public static DataTable LoadData(string sql)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi LoadData: " + ex.Message);
            }
        }

        // =========================
        // 2. EXECUTE (INSERT, UPDATE, DELETE)
        // =========================
        public static int Execute(string sql)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi Execute: " + ex.Message);
            }
        }

        public static object ExecuteScalar(string sql)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    return cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi ExecuteScalar: " + ex.Message);
            }
        }
    }
}
