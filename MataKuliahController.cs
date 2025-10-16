using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Project_Mata_kuliah_Thaskia;

namespace KampusApp.Controllers
{
    public class MataKuliahController
    {
        public static void TambahMataKuliah(string kode, string nama)
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO MataKuliah (KodeMataKuliah, NamaMataKuliah) VALUES (@Kode, @Nama)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Kode", kode);
                cmd.Parameters.AddWithValue("@Nama", nama);
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable GetAllMataKuliah()
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM MataKuliah";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Hapus data berdasarkan kode
        public static void HapusMataKuliah(string kode)
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM MataKuliah WHERE KodeMataKuliah=@Kode";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Kode", kode);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
