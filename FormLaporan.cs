using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Globalization;
using System.Drawing;
using System.Drawing.Printing;
using AplikasiKasirKantinSekolah.Theme;

namespace AplikasiKasirKantinSekolah
{
    public partial class FormLaporan : Form
    {
        private DataTable printDataTable;
        private int printRowIndex = 0;
        private long printTotalAmount = 0;

        public FormLaporan()
        {
            InitializeComponent();
            ThemeManager.ApplyReportLayout(this);
        }

        private void FormLaporan_Load(object sender, EventArgs e)
        {
            cbFilter.Items.Clear();
            cbFilter.Items.Add("Hari Ini");
            cbFilter.Items.Add("Bulan Ini");
            cbFilter.Items.Add("Semua Data");
            cbFilter.Items.Add("Rentang Tanggal");

            dtpDari.Format = DateTimePickerFormat.Custom;
            dtpDari.CustomFormat = "dd MMM yyyy";
            dtpSampai.Format = DateTimePickerFormat.Custom;
            dtpSampai.CustomFormat = "dd MMM yyyy";

            cbFilter.SelectedIndex = 2;
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilter.Text == "Rentang Tanggal")
            {
                dtpDari.Enabled = true;
                dtpSampai.Enabled = true;
            }
            else
            {
                dtpDari.Enabled = false;
                dtpSampai.Enabled = false;
            }
            DisplayReport();
        }

        private void dtpDari_ValueChanged(object sender, EventArgs e)
        {
            if (cbFilter.Text == "Rentang Tanggal") DisplayReport();
        }

        private void dtpSampai_ValueChanged(object sender, EventArgs e)
        {
            if (cbFilter.Text == "Rentang Tanggal") DisplayReport();
        }

        private void DisplayReport()
        {
            try
            {
                DatabaseConnection dbConn = new DatabaseConnection();
                using (SqlConnection conn = dbConn.GetConn())
                {
                    conn.Open();

                    string sql = "SELECT Id, TanggalWaktu, TotalHarga FROM Transaksi ";

                    if (cbFilter.Text == "Hari Ini")
                        sql += " WHERE CAST(TanggalWaktu AS DATE) = CAST(GETDATE() AS DATE)";
                    else if (cbFilter.Text == "Bulan Ini")
                        sql += " WHERE MONTH(TanggalWaktu) = MONTH(GETDATE()) AND YEAR(TanggalWaktu) = YEAR(GETDATE())";
                    else if (cbFilter.Text == "Rentang Tanggal")
                    {
                        string dateFrom = dtpDari.Value.ToString("yyyy-MM-dd");
                        string dateTo = dtpSampai.Value.ToString("yyyy-MM-dd");
                        sql += $" WHERE CAST(TanggalWaktu AS DATE) BETWEEN '{dateFrom}' AND '{dateTo}'";
                    }

                    sql += " ORDER BY TanggalWaktu ASC";

                    SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                    printDataTable = new DataTable();
                    adapter.Fill(printDataTable);

                    dgvLaporan.DataSource = printDataTable;

                    if (dgvLaporan.Columns["TanggalWaktu"] != null)
                        dgvLaporan.Columns["TanggalWaktu"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                    if (dgvLaporan.Columns["TotalHarga"] != null)
                    {
                        dgvLaporan.Columns["TotalHarga"].DefaultCellStyle.Format = "C0";
                        dgvLaporan.Columns["TotalHarga"].DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("id-ID");
                    }

                    if (chart1.Series.Count > 0)
                    {
                        chart1.Series[0].Points.Clear();
                        chart1.Series[0].Name = "Omset";
                        long totalRevenue = 0;

                        foreach (DataRow row in printDataTable.Rows)
                        {
                            DateTime date = Convert.ToDateTime(row["TanggalWaktu"]);
                            long amount = Convert.ToInt64(row["TotalHarga"]);
                            string labelX = (cbFilter.Text == "Hari Ini") ? date.ToString("HH:mm") : date.ToString("dd/MM");
                            chart1.Series[0].Points.AddXY(labelX, amount);
                            totalRevenue += amount;
                        }

                        lblTotal.Text = "Total Penjualan: " + string.Format(CultureInfo.GetCultureInfo("id-ID"), "{0:C0}", totalRevenue);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal tarik laporan: " + ex.Message);
            }
        }

        private void btnCetak_Click(object sender, EventArgs e)
        {
            if (printDataTable == null || printDataTable.Rows.Count == 0)
            {
                MessageBox.Show("Data kosong Bang, gak ada yang bisa dicetak.");
                return;
            }

            printRowIndex = 0;
            printTotalAmount = 0;

            printDocument1.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169);
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font titleFont = new Font("Arial", 14, FontStyle.Bold);
            Font headerFont = new Font("Arial", 10, FontStyle.Bold);
            Font contentFont = new Font("Arial", 10, FontStyle.Regular);

            int marginX = 50;
            int marginY = 50;
            int rowHeight = 25;
            int bottomBound = e.MarginBounds.Bottom;

            e.Graphics.DrawString("LAPORAN PENJUALAN KANTIN", titleFont, Brushes.Black, new Point(marginX, marginY));
            marginY += 30;

            string period = cbFilter.Text;
            if (period == "Rentang Tanggal")
                period += $" ({dtpDari.Value.ToString("dd/MM")} - {dtpSampai.Value.ToString("dd/MM")})";

            e.Graphics.DrawString("Periode: " + period, headerFont, Brushes.Black, new Point(marginX, marginY));
            marginY += 30;

            e.Graphics.DrawLine(Pens.Black, marginX, marginY, 750, marginY);
            marginY += 5;
            e.Graphics.DrawString("NO", headerFont, Brushes.Black, new Point(marginX, marginY));
            e.Graphics.DrawString("TANGGAL", headerFont, Brushes.Black, new Point(marginX + 50, marginY));
            e.Graphics.DrawString("TOTAL", headerFont, Brushes.Black, new Point(marginX + 350, marginY));
            marginY += 20;
            e.Graphics.DrawLine(Pens.Black, marginX, marginY, 750, marginY);
            marginY += 10;

            while (printRowIndex < printDataTable.Rows.Count)
            {
                if (marginY + rowHeight > bottomBound)
                {
                    e.HasMorePages = true;
                    return;
                }

                DataRow row = printDataTable.Rows[printRowIndex];
                string dateTime = Convert.ToDateTime(row["TanggalWaktu"]).ToString("dd/MM/yyyy HH:mm");
                long total = Convert.ToInt64(row["TotalHarga"]);
                string totalFormatted = string.Format(CultureInfo.GetCultureInfo("id-ID"), "{0:C0}", total);

                e.Graphics.DrawString((printRowIndex + 1).ToString(), contentFont, Brushes.Black, new Point(marginX, marginY));
                e.Graphics.DrawString(dateTime, contentFont, Brushes.Black, new Point(marginX + 50, marginY));
                e.Graphics.DrawString(totalFormatted, contentFont, Brushes.Black, new Point(marginX + 350, marginY));

                printTotalAmount += total;
                marginY += rowHeight;
                printRowIndex++;
            }

            if (printRowIndex >= printDataTable.Rows.Count)
            {
                marginY += 10;
                e.Graphics.DrawLine(Pens.Black, marginX, marginY, 750, marginY);
                marginY += 10;
                e.Graphics.DrawString("TOTAL OMSET: ", headerFont, Brushes.Black, new Point(marginX + 200, marginY));
                e.Graphics.DrawString(string.Format(CultureInfo.GetCultureInfo("id-ID"), "{0:C0}", printTotalAmount),
                    titleFont, Brushes.Black, new Point(marginX + 350, marginY));

                e.HasMorePages = false;
            }
        }

        void TampilkanLaporan()
        {
            DisplayReport();
        }
    }
}