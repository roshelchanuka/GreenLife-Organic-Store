using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static GreenLife_Organic_Store.registeradmin;

namespace GreenLife_Organic_Store
{
    public partial class adminlog : Form
    {
        public adminlog()
        {
            InitializeComponent();
        }

        private void btnloginadmin_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtuseradmin.Text;
                string password = txtpassadmin.Text;

                if (username == "" || password == "")
                {
                    MessageBox.Show("Please enter username and password");
                    return;
                }

                // Hash the entered password
                string enteredPasswordHash = PasswordHelper.HashPassword(password);

                SqlConnection con = new SqlConnection(
                    @"Data Source=MSI\SQLEXPRESS;
              Initial Catalog=GreenLifeOrganicStore;
              Integrated Security=True;
              TrustServerCertificate=True");

                string query = @"SELECT * FROM ADMINS 
                         WHERE Username = @Username 
                         AND PasswordHash = @PasswordHash";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@PasswordHash", enteredPasswordHash);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    MessageBox.Show("Admin Login successful 🎉");

                    Admindashboard Admindashboard = new Admindashboard();
                    Admindashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password ❌");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnbacladminlog_Click(object sender, EventArgs e)
        {
            login login = new login();  
            login.Show();

              this.Hide();
        }
    }
}
