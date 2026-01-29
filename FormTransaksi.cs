using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Globalization;
using AplikasiKasirKantinSekolah.Theme;

namespace AplikasiKasirKantinSekolah
{
    public partial class FormTransaksi : Form
    {
        private DataTable cartDataTable = new DataTable();
        private long totalAmount = 0;

        public FormTransaksi()
        {
            InitializeComponent();
            ThemeManager.ApplyTransactionLayout(this);
        }

        private void FormTransaksi_Load(object sender, EventArgs e)
        {
            LoadMenuOptions();

            cartDataTable.Columns.Add("ID Menu");
            cartDataTable.Columns.Add("Nama Menu");
            cartDataTable.Columns.Add("Harga", typeof(long));
            cartDataTable.Columns.Add("Jumlah", typeof(int));
            cartDataTable.Columns.Add("Subtotal", typeof(long));

            dgvKeranjang.DataSource = cartDataTable;
            dgvKeranjang.Columns["Harga"].DefaultCellStyle.Format = "C0";
            dgvKeranjang.Columns["Harga"].DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("id-ID");
            dgvKeranjang.Columns["Subtotal"].DefaultCellStyle.Format = "C0";
            dgvKeranjang.Columns["Subtotal"].DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("id-ID");

            lblTotalBayar.Text = "Rp 0";
        }

        private void LoadMenuOptions()
        {
            try
            {
                DatabaseConnection dbConn = new DatabaseConnection();
                using (SqlConnection conn = dbConn.GetConn())
                {
                    conn.Open();

                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT Id, NamaMenu FROM Menu WHERE Stok > 0", conn);
                    DataTable menuTable = new DataTable();
                    adapter.Fill(menuTable);

                    cbMenu.DataSource = menuTable;
                    cbMenu.DisplayMember = "NamaMenu";
                    cbMenu.ValueMember = "Id";
                    cbMenu.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal ambil menu: " + ex.Message);
            }
        }

        private void cbMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbMenu.SelectedIndex != -1)
            {
                try
                {
                    DatabaseConnection dbConn = new DatabaseConnection();
                    using (SqlConnection conn = dbConn.GetConn())
                    {
                        conn.Open();

                        string menuId = cbMenu.SelectedValue.ToString();
                        SqlCommand cmd = new SqlCommand("SELECT Harga FROM Menu WHERE Id = @id", conn);
                        cmd.Parameters.AddWithValue("@id", menuId);

                        object result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            long price = Convert.ToInt64(result);
                            txtHarga.Text = string.Format(CultureInfo.GetCultureInfo("id-ID"), "{0:C0}", price);
                        }
                    }

                    txtJumlah.Text = "1";
                    txtJumlah.Focus();
                }
                catch { }
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (cbMenu.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtHarga.Text))
            {
                MessageBox.Show("Pilih menu yang bener dulu Bang!");
                return;
            }

            try
            {
                string menuId = cbMenu.SelectedValue.ToString();
                string menuName = cbMenu.Text;

                string cleanPrice = System.Text.RegularExpressions.Regex.Replace(txtHarga.Text, "[^0-9]", "");
                long price = Convert.ToInt64(cleanPrice);

                int quantity = Convert.ToInt32(txtJumlah.Text);
                long subtotal = price * quantity;

                DatabaseConnection dbConn = new DatabaseConnection();
                using (SqlConnection conn = dbConn.GetConn())
                {
                    conn.Open();
                    SqlCommand cmdStock = new SqlCommand("SELECT Stok FROM Menu WHERE Id = @id", conn);
                    cmdStock.Parameters.AddWithValue("@id", menuId);
                    int availableStock = Convert.ToInt32(cmdStock.ExecuteScalar());

                    if (quantity > availableStock)
                    {
                        MessageBox.Show("Stok kurang Bang! Sisa: " + availableStock);
                        return;
                    }
                }

                cartDataTable.Rows.Add(menuId, menuName, price, quantity, subtotal);
                CalculateTotal();

                cbMenu.SelectedIndex = -1;
                txtHarga.Text = "";
                txtJumlah.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Tambah: " + ex.Message);
            }
        }

        private void CalculateTotal()
        {
            totalAmount = 0;
            foreach (DataRow row in cartDataTable.Rows)
            {
                totalAmount += Convert.ToInt64(row["Subtotal"]);
            }
            lblTotalBayar.Text = string.Format(CultureInfo.GetCultureInfo("id-ID"), "{0:C0}", totalAmount);
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (cartDataTable.Rows.Count < 1)
            {
                MessageBox.Show("Keranjang kosong Bang!");
                return;
            }

            try
            {
                DatabaseConnection dbConn = new DatabaseConnection();
                using (SqlConnection conn = dbConn.GetConn())
                {
                    conn.Open();

                    string headerSql = "INSERT INTO Transaksi (TotalHarga, TanggalWaktu) VALUES (@total, @tgl); SELECT SCOPE_IDENTITY();";
                    SqlCommand cmdHeader = new SqlCommand(headerSql, conn);
                    cmdHeader.Parameters.AddWithValue("@total", totalAmount);
                    cmdHeader.Parameters.AddWithValue("@tgl", DateTime.Now);
                    int newTransactionId = Convert.ToInt32(cmdHeader.ExecuteScalar());

                    foreach (DataRow row in cartDataTable.Rows)
                    {
                        int menuId = Convert.ToInt32(row["ID Menu"]);
                        int quantity = Convert.ToInt32(row["Jumlah"]);
                        long priceAtTime = Convert.ToInt64(row["Harga"]);
                        long subtotal = Convert.ToInt64(row["Subtotal"]);

                        string detailSql = "INSERT INTO DetailTransaksi (TransaksiId, MenuId, Jumlah, HargaSaatItu, Subtotal) VALUES (@tid, @mid, @jml, @hrg, @sub)";
                        SqlCommand cmdDetail = new SqlCommand(detailSql, conn);
                        cmdDetail.Parameters.AddWithValue("@tid", newTransactionId);
                        cmdDetail.Parameters.AddWithValue("@mid", menuId);
                        cmdDetail.Parameters.AddWithValue("@jml", quantity);
                        cmdDetail.Parameters.AddWithValue("@hrg", priceAtTime);
                        cmdDetail.Parameters.AddWithValue("@sub", subtotal);
                        cmdDetail.ExecuteNonQuery();

                        string updateStockSql = "UPDATE Menu SET Stok = Stok - @jml WHERE Id = @mid";
                        SqlCommand cmdStock = new SqlCommand(updateStockSql, conn);
                        cmdStock.Parameters.AddWithValue("@jml", quantity);
                        cmdStock.Parameters.AddWithValue("@mid", menuId);
                        cmdStock.ExecuteNonQuery();
                    }

                    MessageBox.Show("Transaksi Sukses!");

                    cartDataTable.Clear();
                    lblTotalBayar.Text = "Rp 0";
                    totalAmount = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal Transaksi: " + ex.Message);
            }
        }

        void IsiComboMenu()
        {
            LoadMenuOptions();
        }

        void HitungTotalBayar()
        {
            CalculateTotal();
        }
    }
}
