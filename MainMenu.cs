using System;
using System.Windows.Forms;
using AplikasiKasirKantinSekolah.Theme;

namespace AplikasiKasirKantinSekolah
{
    public partial class MainMenu : Form
    {
        public string UserDisplayName { get; set; }

        public MainMenu()
        {
            InitializeComponent();
            ThemeManager.ApplyDashboardLayout(this);
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            FormMenu menuForm = new FormMenu();
            menuForm.ShowDialog();
        }

        private void btnKategori_Click(object sender, EventArgs e)
        {
            FormKategori categoryForm = new FormKategori();
            categoryForm.ShowDialog();
        }

        private void btnTransaksi_Click(object sender, EventArgs e)
        {
            FormTransaksi transactionForm = new FormTransaksi();
            transactionForm.ShowDialog();
        }

        private void btnLaporan_Click(object sender, EventArgs e)
        {
            FormLaporan reportForm = new FormLaporan();
            reportForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FormLogin loginForm = new FormLogin();
            loginForm.Show();
            this.Close();
        }

        private void lblSapaan_Click(object sender, EventArgs e)
        {
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {
            lblSapaan.Text = "Halo, " + UserDisplayName + "!";
        }
    }
}
