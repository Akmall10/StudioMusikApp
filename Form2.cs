using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace StudioMusikApp
{
    public partial class Form2 : Form
    {
        string connStr = "Data Source=LAPTOP-15DMI21A\\AKMALPRSANJAY;" +
                         "Initial Catalog=StudioMusikDB;Integrated Security=True";

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
        }

        private void btnDaftar_Click(object sender, EventArgs e)
        {
            string nama = txtNama.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string konfirm = txtKonfirmasi.Text.Trim();

            // Validasi kosong
            if (string.IsNullOrEmpty(nama) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(password) || string.IsNullOrEmpty(konfirm))
            {
                MessageBox.Show("Semua field harus diisi!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validasi email
            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Format email tidak valid!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validasi panjang password
            if (password.Length < 6)
            {
                MessageBox.Show("Password minimal 6 karakter!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validasi konfirmasi password
            if (password != konfirm)
            {
                MessageBox.Show("Password dan konfirmasi tidak cocok!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // Cek email sudah terdaftar
                    string cekEmail = "SELECT COUNT(*) FROM tbl_users WHERE email = @Email";
                    using (SqlCommand cmdCek = new SqlCommand(cekEmail, conn))
                    {
                        cmdCek.Parameters.AddWithValue("@Email", email);
                        int jumlah = (int)cmdCek.ExecuteScalar();
                        if (jumlah > 0)
                        {
                            MessageBox.Show("Email sudah terdaftar!", "Peringatan",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    // Insert user baru
                    string query = "INSERT INTO tbl_users (nama, email, password, role) " +
                                   "VALUES (@Nama, @Email, @Password, @Role)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Nama", nama);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.Parameters.AddWithValue("@Role", "pelanggan");
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Registrasi berhasil! Silakan login.", "Sukses",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Form1 formLogin = new Form1();
                formLogin.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKembali_Click(object sender, EventArgs e)
        {
            Form1 formLogin = new Form1();
            formLogin.Show();
            this.Close();
        }
    }
}