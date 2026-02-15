using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;




namespace GreenLife_Organic_Store
{
    public partial class login : Form
    {
        public static string CurrentSessionUser;

        public login()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            register register = new register();
            register.Show();

            this.Hide();
        }

        private void btnbacklog_Click(object sender, EventArgs e)
        {
            Form1 Form1 = new Form1();
            Form1.Show();


            this.Hide();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            if (txtuser.Text == "" || txtpass.Text == "")
            {
                MessageBox.Show("Please enter username and password ❗");
                return;
            }

            string connectionString = @"Data Source=MSI\SQLEXPRESS;
                                        Initial Catalog=GreenLifeOrganicStore;
                                        Integrated Security=True;
                                        TrustServerCertificate=True";

            string hashedPassword = HashPassword(txtpass.Text);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"SELECT COUNT(*) FROM Users 
                                 WHERE Username=@Username AND PasswordHash=@PasswordHash";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", txtuser.Text.Trim());
                cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);

                try
                {
                    con.Open();
                    int count = (int)cmd.ExecuteScalar();

                    if (count == 1)
                    {
                      
                        if (checkBoxremember.Checked)
                        {
                            Properties.Settings.Default.Username = txtuser.Text;
                            Properties.Settings.Default.Password = txtpass.Text;
                            Properties.Settings.Default.RememberMe = true;
                            Properties.Settings.Default.Save();
                        }
                        else
                        {
                            Properties.Settings.Default.Username = "";
                            Properties.Settings.Default.Password = "";
                            Properties.Settings.Default.RememberMe = false;
                            Properties.Settings.Default.Save();
                        }

                        MessageBox.Show("Login successful 🎉");

                        // Store the username in a static variable for the session
                        CurrentSessionUser = txtuser.Text.Trim();

                        // ===== OPEN ADMIN DASHBOARD =====
                        dashboard dashboard = new dashboard();
                        dashboard.Show();
                        this.Hide(); 
                    }
                    else
                    {
                        MessageBox.Show("Invalid username or password ❌");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void checkBoxremember_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxremember.Checked)
            {
                // Save current username and password 
                Properties.Settings.Default.Username = txtuser.Text;
                Properties.Settings.Default.Password = txtpass.Text;
                Properties.Settings.Default.RememberMe = true;
                Properties.Settings.Default.Save();
            }
            else
            {
                //  saved username and password
                Properties.Settings.Default.Username = "";
                Properties.Settings.Default.Password = "";
                Properties.Settings.Default.RememberMe = false;
                Properties.Settings.Default.Save();
            }

            
            txtpass.UseSystemPasswordChar = !checkBoxremember.Checked;
        }

        // ✅ HASH METHOD 
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(
                    Encoding.UTF8.GetBytes(password));

                StringBuilder sb = new StringBuilder();

                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }

                return sb.ToString();
            }




        }

        private void btnadminlog_Click(object sender, EventArgs e)
        {
            adminlog adminlog = new adminlog();

            adminlog.Show();
            this.Hide();
        }
    }
}
