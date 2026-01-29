using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using AplikasiKasirKantinSekolah.Theme;

namespace AplikasiKasirKantinSekolah
{
    public partial class FormKategori : Form
    {
        private string selectedCategoryId = "";

        public FormKategori()
        {
            InitializeComponent();
            ThemeManager.ApplyCategoryLayout(this);
        }

        private void FormKategori_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void LoadGrid()
        {
            try
            {
                DatabaseConnection dbConn = new DatabaseConnection();
                using (SqlConnection conn = dbConn.GetConn())
                {
                    conn.Open();

                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Kategori", conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dataGridView1.DataSource = table;

                    dataGridView1.Columns["Id"].Width = 50;
                    dataGridView1.Columns["NamaKategori"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal Tampil Data: " + ex.Message);
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNama.Text))
            {
                MessageBox.Show("Nama Kategori gak boleh kosong, Bang!");
                return;
            }

            try
            {
                DatabaseConnection dbConn = new DatabaseConnection();
                using (SqlConnection conn = dbConn.GetConn())
                {
                    conn.Open();
                    SqlCommand cmd;

                    if (string.IsNullOrEmpty(selectedCategoryId))
                    {
                        string sql = "INSERT INTO Kategori (NamaKategori) VALUES (@nama)";
                        cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                    }
                    else
                    {
                        string sql = "UPDATE Kategori SET NamaKategori = @nama WHERE Id = @id";
                        cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                        cmd.Parameters.AddWithValue("@id", selectedCategoryId);
                    }

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data Berhasil Disimpan!");
                }

                ResetForm();
                LoadGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Simpan: " + ex.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                selectedCategoryId = row.Cells["Id"].Value.ToString();
                txtNama.Text = row.Cells["NamaKategori"].Value.ToString();

                btnSimpan.Text = "Update";
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedCategoryId))
            {
                MessageBox.Show("Pilih dulu data yang mau dihapus dari tabel, Bang!");
                return;
            }

            if (MessageBox.Show("Yakin mau hapus kategori ini?", "Konfirmasi", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    DatabaseConnection dbConn = new DatabaseConnection();
                    using (SqlConnection conn = dbConn.GetConn())
                    {
                        conn.Open();

                        string sql = "DELETE FROM Kategori WHERE Id = @id";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@id", selectedCategoryId);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Data Berhasil Dihapus!");
                    }

                    ResetForm();
                    LoadGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal Hapus (Mungkin kategori ini lagi dipake di Menu?): " + ex.Message);
                }
            }
        }

        private void ResetForm()
        {
            txtNama.Text = "";
            selectedCategoryId = "";
            btnSimpan.Text = "Simpan";
        }

        void TampilData()
        {
            LoadGrid();
        }
    }
}
