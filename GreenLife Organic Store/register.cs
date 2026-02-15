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
    public partial class register : Form
    {
        public register()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnregister_Click(object sender, EventArgs e)
        {
            if (textBoxname.Text == "" ||
       textBoxemail.Text == "" ||
       textBoxnumber.Text == "" ||
       textBoxusename.Text == "" ||
       textBoxpassword.Text == "")
            {
                MessageBox.Show("Please fill all required fields ❗");
                return;
            }

            string connectionString = @"Data Source=MSI\SQLEXPRESS;
                                Initial Catalog=GreenLifeOrganicStore;
                                Integrated Security=True;
                                TrustServerCertificate=True";

           
            string hashedPassword = HashPassword(textBoxpassword.Text);

            SqlConnection con = new SqlConnection(connectionString);

            string query = @"INSERT INTO Users
                    (FullName, Email, PhoneNumber, Address, Username, PasswordHash)
                    VALUES
                    (@FullName, @Email, @PhoneNumber, @Address, @Username, @PasswordHash)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@FullName", textBoxname.Text.Trim());
            cmd.Parameters.AddWithValue("@Email", textBoxemail.Text.Trim());
            cmd.Parameters.AddWithValue("@PhoneNumber", textBoxnumber.Text.Trim());
            cmd.Parameters.AddWithValue("@Address", textBoxaddress.Text.Trim());
            cmd.Parameters.AddWithValue("@Username", textBoxusename.Text.Trim());

            
            cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Registration successful 🎉");

                textBoxname.Clear();
                textBoxemail.Clear();
                textBoxnumber.Clear();
                textBoxaddress.Clear();
                textBoxusename.Clear();
                textBoxpassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }


        // password hash code
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();

                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }

                return sb.ToString();
            }
        }

        private void btnbackregister_Click(object sender, EventArgs e)
        {
            login login = new login();  
            login.Show();
            this.Hide();
        }
    }
}



