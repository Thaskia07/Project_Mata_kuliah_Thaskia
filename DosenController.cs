using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Project_Mata_kuliah_Thaskia;

namespace KampusApp.Controllers
{
    public class DosenController
    {
        public static void TambahDosen(string kodeDosen, string namaDosen, int tahunPensiun)
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO Dosen (KodeDosen, NamaDosen, TahunPensiun) VALUES (@Kode, @Nama, @Tahun)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Kode", kodeDosen);
                cmd.Parameters.AddWithValue("@Nama", namaDosen);
                cmd.Parameters.AddWithValue("@Tahun", tahunPensiun);
                cmd.ExecuteNonQuery();
            }
        }

        public static void TambahDosenMataKuliah(string kodeDosen, string kodeMataKuliah)
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO DosenMataKuliah (KodeDosen, KodeMataKuliah) VALUES (@KodeDosen, @KodeMK)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@KodeDosen", kodeDosen);
                cmd.Parameters.AddWithValue("@KodeMK", kodeMataKuliah);
                cmd.ExecuteNonQuery();
            }
        }

        public static DataTable GetMataKuliah()
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT KodeMataKuliah, NamaMataKuliah FROM MataKuliah";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
