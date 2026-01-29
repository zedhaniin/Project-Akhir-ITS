using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using AplikasiKasirKantinSekolah.Theme;

namespace AplikasiKasirKantinSekolah
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            ThemeManager.ApplyLoginLayout(this);
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Username atau Password gak boleh kosong, Bang!");
                return;
            }

            try
            {
                DatabaseConnection dbConn = new DatabaseConnection();
                using (SqlConnection conn = dbConn.GetConn())
                {
                    conn.Open();

                    string query = "SELECT * FROM Users WHERE Username = @user AND Password = @pass";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@user", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        MessageBox.Show("Login Berhasil!");
                        MainMenu dashboard = new MainMenu();
                        dashboard.UserDisplayName = reader["NamaLengkap"].ToString();
                        dashboard.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Username atau Password Salah, coba inget-inget lagi!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
