using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Globalization;
using System.Text.RegularExpressions;
using AplikasiKasirKantinSekolah.Theme;

namespace AplikasiKasirKantinSekolah
{
    public partial class FormMenu : Form
    {
        private string selectedMenuId = "";

        public FormMenu()
        {
            InitializeComponent();
            ThemeManager.ApplyMenuLayout(this);
        }

        private void FormMenu_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadGrid();
        }

        private void LoadCategories()
        {
            try
            {
                DatabaseConnection dbConn = new DatabaseConnection();
                using (SqlConnection conn = dbConn.GetConn())
                {
                    conn.Open();

                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT Id, NamaKategori FROM Kategori", conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    cbKategori.DataSource = table;
                    cbKategori.DisplayMember = "NamaKategori";
                    cbKategori.ValueMember = "Id";
                    cbKategori.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal ambil kategori: " + ex.Message);
            }
        }

        private void LoadGrid()
        {
            try
            {
                DatabaseConnection dbConn = new DatabaseConnection();
                using (SqlConnection conn = dbConn.GetConn())
                {
                    conn.Open();

                    string sql = @"SELECT m.Id, m.NamaMenu, m.Harga, m.Stok, k.NamaKategori, m.KategoriId 
                                   FROM Menu m 
                                   JOIN Kategori k ON m.KategoriId = k.Id";

                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dataGridView1.DataSource = table;

                    if (dataGridView1.Columns["KategoriId"] != null)
                        dataGridView1.Columns["KategoriId"].Visible = false;

                    if (dataGridView1.Columns["Harga"] != null)
                    {
                        dataGridView1.Columns["Harga"].DefaultCellStyle.Format = "C0";
                        dataGridView1.Columns["Harga"].DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("id-ID");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Tampil Data: " + ex.Message);
            }
        }

        private void txtHarga_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtHarga.Text))
            {
                try
                {
                    string cleanNumber = Regex.Replace(txtHarga.Text, "[^0-9]", "");

                    if (!string.IsNullOrWhiteSpace(cleanNumber))
                    {
                        double price = Convert.ToDouble(cleanNumber);
                        txtHarga.Text = string.Format(CultureInfo.GetCultureInfo("id-ID"), "{0:C0}", price);
                    }
                }
                catch { }
            }
        }

        private void txtHarga_Enter(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtHarga.Text))
            {
                txtHarga.Text = Regex.Replace(txtHarga.Text, "[^0-9]", "");
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNama.Text) || string.IsNullOrWhiteSpace(txtHarga.Text) || cbKategori.SelectedValue == null)
            {
                MessageBox.Show("Lengkapi data dulu bang!");
                return;
            }

            try
            {
                DatabaseConnection dbConn = new DatabaseConnection();
                using (SqlConnection conn = dbConn.GetConn())
                {
                    conn.Open();

                    string cleanPrice = Regex.Replace(txtHarga.Text, "[^0-9]", "");

                    string sql = "INSERT INTO Menu (NamaMenu, Harga, Stok, KategoriId) VALUES (@nama, @harga, @stok, @katId)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                    cmd.Parameters.AddWithValue("@harga", Convert.ToInt64(cleanPrice));
                    cmd.Parameters.AddWithValue("@stok", Convert.ToInt32(txtStok.Text));
                    cmd.Parameters.AddWithValue("@katId", cbKategori.SelectedValue);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Menu Berhasil Ditambah!");
                }

                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Tambah: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMenuId))
            {
                MessageBox.Show("Pilih menu yg mau diedit dulu!");
                return;
            }

            try
            {
                DatabaseConnection dbConn = new DatabaseConnection();
                using (SqlConnection conn = dbConn.GetConn())
                {
                    conn.Open();

                    string cleanPrice = Regex.Replace(txtHarga.Text, "[^0-9]", "");

                    string sql = "UPDATE Menu SET NamaMenu=@nama, Harga=@harga, Stok=@stok, KategoriId=@katId WHERE Id=@id";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                    cmd.Parameters.AddWithValue("@harga", Convert.ToInt64(cleanPrice));
                    cmd.Parameters.AddWithValue("@stok", Convert.ToInt32(txtStok.Text));
                    cmd.Parameters.AddWithValue("@katId", cbKategori.SelectedValue);
                    cmd.Parameters.AddWithValue("@id", selectedMenuId);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Menu Berhasil Diupdate!");
                }

                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Edit: " + ex.Message);
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedMenuId))
            {
                MessageBox.Show("Pilih menu dulu!");
                return;
            }

            if (MessageBox.Show("Yakin hapus menu ini?", "Warning", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    DatabaseConnection dbConn = new DatabaseConnection();
                    using (SqlConnection conn = dbConn.GetConn())
                    {
                        conn.Open();

                        string sql = "DELETE FROM Menu WHERE Id=@id";
                        SqlCommand cmd = new SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@id", selectedMenuId);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Menu Dihapus!");
                    }

                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error Hapus: " + ex.Message);
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                selectedMenuId = row.Cells["Id"].Value.ToString();
                txtNama.Text = row.Cells["NamaMenu"].Value.ToString();

                string priceRaw = row.Cells["Harga"].Value.ToString();
                double priceDouble = Convert.ToDouble(priceRaw);
                txtHarga.Text = string.Format(CultureInfo.GetCultureInfo("id-ID"), "{0:C0}", priceDouble);

                txtStok.Text = row.Cells["Stok"].Value.ToString();
                cbKategori.SelectedValue = row.Cells["KategoriId"].Value;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            txtNama.Text = "";
            txtHarga.Text = "";
            txtStok.Text = "";
            cbKategori.SelectedIndex = -1;
            selectedMenuId = "";
            LoadGrid();
        }

        void IsiComboKategori()
        {
            LoadCategories();
        }

        void TampilData()
        {
            LoadGrid();
        }
    }
}