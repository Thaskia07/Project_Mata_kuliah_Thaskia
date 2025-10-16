using Microsoft.Data.SqlClient;

namespace Project_Mata_kuliah_Thaskia
{
    public partial class FormMataKuliah : Form
    {
        public FormMataKuliah()
        {
            InitializeComponent();
        }

        private void FormMataKuliah_Load(object sender, EventArgs e)
        {

        }

        private void lbkodeMk_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DatabaseConnection.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO MataKuliah (KodeMataKuliah, NamaMataKuliah) VALUES (@Kode, @Nama)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Kode", txtKodeMk.Text);
                cmd.Parameters.AddWithValue("@Nama", txtNamaMk.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Data Mata Kuliah berhasil disimpan!");
            }
            txtKodeMk.Clear();
            txtNamaMk.Clear();

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
