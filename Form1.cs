using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace StudioMusikApp
{
    public partial class Form1 : Form
    {
        string connStr = "Data Source=LAPTOP-15DMI21A\\AKMALPRSANJAY;" +
                         "Initial Catalog=StudioMusikDB;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Email dan password harus diisi!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    string query = "SELECT nama, role FROM tbl_users " +
                                   "WHERE email = @Email AND password = @Password";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Password", password);

                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            string nama = reader["nama"].ToString();
                            string role = reader["role"].ToString();

                            MessageBox.Show("Login berhasil! Selamat datang, " + nama,
                                "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Nanti buka form sesuai role
                            // if (role == "admin") { new FormAdmin().Show(); }
                            // else { new FormPelanggan().Show(); }
                            // this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Email atau password salah!", "Login Gagal",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nama method HARUS btnRegister_Click (sesuai designer)
        private void btnRegister_Click(object sender, EventArgs e)
        {
            Form2 formRegister = new Form2();
            formRegister.Show();
            this.Hide();
        }
    }
}