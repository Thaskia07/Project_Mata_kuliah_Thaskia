using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_Mata_kuliah_Thaskia
{
    public partial class FormTransaksi : Form
    {
        public FormTransaksi()
        {
            InitializeComponent();
            LoadMataKuliah();
        }
        private void LoadMataKuliah()
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "SELECT KodeMataKuliah, NamaMataKuliah FROM MataKuliah";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDosendanMataKuliah.DataSource = dt;
            }
            dgvDosendanMataKuliah.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDosendanMataKuliah.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDosendanMataKuliah.MultiSelect = true; 
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            string kodeDosen = txtKodeDosen.Text.Trim();
            string namaDosen = txtNamaDosen.Text.Trim();
            string tahunPensiun = txtTahunPensiun.Text.Trim();

            if (string.IsNullOrWhiteSpace(kodeDosen) || string.IsNullOrWhiteSpace(namaDosen) || string.IsNullOrWhiteSpace(tahunPensiun))
            {
                MessageBox.Show("Lengkapi semua data dosen terlebih dahulu!");
                return;
            }

            if (dgvDosendanMataKuliah.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih dulu mata kuliah yang diajar dosen!");
                return;
            }

            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();

                string checkQuery = "SELECT COUNT(*) FROM Dosen WHERE KodeDosen = @Kode";
                SqlCommand cmdCheck = new SqlCommand(checkQuery, conn);
                cmdCheck.Parameters.AddWithValue("@Kode", kodeDosen);
                int count = (int)cmdCheck.ExecuteScalar();

                if (count == 0)
                {
                    string queryDosen = "INSERT INTO Dosen (KodeDosen, NamaDosen, TahunPensiun) VALUES (@Kode, @Nama, @Tahun)";
                    SqlCommand cmd = new SqlCommand(queryDosen, conn);
                    cmd.Parameters.AddWithValue("@Kode", kodeDosen);
                    cmd.Parameters.AddWithValue("@Nama", namaDosen);
                    cmd.Parameters.AddWithValue("@Tahun", tahunPensiun);
                    cmd.ExecuteNonQuery();
                }

                foreach (DataGridViewRow row in dgvDosendanMataKuliah.SelectedRows)
                {
                    string kodeMK = row.Cells["KodeMataKuliah"].Value.ToString().Trim();

                    string checkRelasi = "SELECT COUNT(*) FROM DosenMataKuliah WHERE KodeDosen=@KodeDosen AND KodeMataKuliah=@KodeMK";
                    SqlCommand cmdCheckRelasi = new SqlCommand(checkRelasi, conn);
                    cmdCheckRelasi.Parameters.AddWithValue("@KodeDosen", kodeDosen);
                    cmdCheckRelasi.Parameters.AddWithValue("@KodeMK", kodeMK);
                    int relasiCount = (int)cmdCheckRelasi.ExecuteScalar();

                    if (relasiCount == 0) 
                    {
                        string queryRelasi = "INSERT INTO DosenMataKuliah (KodeDosen, KodeMataKuliah) VALUES (@KodeDosen, @KodeMK)";
                        SqlCommand cmdRelasi = new SqlCommand(queryRelasi, conn);
                        cmdRelasi.Parameters.AddWithValue("@KodeDosen", kodeDosen);
                        cmdRelasi.Parameters.AddWithValue("@KodeMK", kodeMK);
                        cmdRelasi.ExecuteNonQuery();
                    }
                }
            }

            MessageBox.Show("✅ Data Dosen dan relasi Mata Kuliah berhasil disimpan!");

            txtKodeDosen.Clear();
            txtNamaDosen.Clear();
            txtTahunPensiun.Clear();

            dgvDosendanMataKuliah.ClearSelection();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvDosendanMataKuliah_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dgvDosendanMataKuliah.Rows[e.RowIndex].Selected = true;
            }
        }

    }
}
