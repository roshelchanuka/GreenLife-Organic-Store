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
    public partial class registeradmin : Form
    {
        public registeradmin()
        {
            InitializeComponent();
        }

        private void btnregister_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(
                    @"Data Source=MSI\SQLEXPRESS;
              Initial Catalog=GreenLifeOrganicStore;
              Integrated Security=True;
              TrustServerCertificate=True");

                string adminName = txtadminname.Text;
                string email = txtemailadmin.Text;
                string phoneNo = txtadmin.Text;
                string address = txtaddadmin.Text;
                string username = txtusernameadmin.Text;
                string password = txtpassadmin.Text;
                string role = txtrole.Text;

                if (adminName == "" || email == "" || phoneNo == "" || address == "" || username == "" || password == "")
                {
                    MessageBox.Show("Please fill all fields");
                    return;
                }

                string hashedPassword = PasswordHelper.HashPassword(password);

                string query = @"INSERT INTO Admins
                        (FullName, Email, Username, PasswordHash, Role)
                        VALUES
                        (@FullName, @Email, @Username, @PasswordHash, @Role)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@FullName", adminName);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                cmd.Parameters.AddWithValue("@Role", role);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Registration Successful!");

                // Clear textboxes after success
                txtadminname.Clear();
                txtemailadmin.Clear();
                txtadmin.Clear();
                txtaddadmin.Clear();
                txtusernameadmin.Clear();
                txtpassadmin.Clear();
                txtrole.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }



        }

        public class PasswordHelper
        {
            public static string HashPassword(string password)
            {
                using (SHA256 sha256 = SHA256.Create())
                {
                    byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                    return Convert.ToBase64String(bytes);
                }
            }
        }

        private void btnbackadminregister_Click(object sender, EventArgs e)
        {
           Admindashboard   Admindashboard = new Admindashboard();
            Admindashboard.Show();
            this.Hide();
        }
    }
}
