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

namespace GreenLife_Organic_Store
{
    public partial class manageaccount : Form
    {
        string connectionString = @"Data Source=MSI\SQLEXPRESS;Initial Catalog=GreenLifeOrganicStore;Integrated Security=True;TrustServerCertificate=True";

        public manageaccount()
        {
            InitializeComponent();
        }

        private void btnmanaccviewdetails_Click_1(object sender, EventArgs e)
        {
            LoadUserDetails();
        }

      
        private bool isDataLoaded = false;

        private void btnupdatemanacc_Click(object sender, EventArgs e)
        {
            if (!isDataLoaded)
            {
                LoadUserDetails();
                return;
            }

     
            string usernameToUse = login.CurrentSessionUser;

      
            if (string.IsNullOrEmpty(usernameToUse))
            {
                if (Properties.Settings.Default.RememberMe && !string.IsNullOrEmpty(Properties.Settings.Default.Username))
                {
                    usernameToUse = Properties.Settings.Default.Username;
                }
            }

            if (string.IsNullOrEmpty(usernameToUse))
            {
                MessageBox.Show("No user logged in. Please log in first.");
                return;
            }

            DialogResult result = MessageBox.Show("ypu need upade your data", "Update Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string query = @"UPDATE Users 
                                         SET FullName = @FullName, 
                                             Email = @Email, 
                                             PhoneNumber = @PhoneNumber, 
                                             Address = @Address";

                      
                        bool updatePassword = !string.IsNullOrWhiteSpace(txtpassmanacc.Text);
                        if (updatePassword)
                        {
                            query += ", PasswordHash = @PasswordHash";
                        }

                        query += " WHERE Username = @Username";

                        SqlCommand cmd = new SqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@FullName", textBoxnamemanaccount.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtemailmanaccount.Text.Trim());
                        cmd.Parameters.AddWithValue("@PhoneNumber", txtmanaacount.Text.Trim());
                        cmd.Parameters.AddWithValue("@Address", txtmanaccount.Text.Trim());
                        cmd.Parameters.AddWithValue("@Username", usernameToUse);

                        if (updatePassword)
                        {
                            string hashedPassword = HashPassword(txtpassmanacc.Text.Trim());
                            cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                        }

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Details updated successfully!");
                            txtpassmanacc.Text = "";
                        }
                        else
                        {
                            MessageBox.Show("Update failed. User not found.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating details: " + ex.Message);
                }
            }
            else
            {
               
            }
        }

        private void LoadUserDetails()
        {
            string usernameToUse = login.CurrentSessionUser;

            
            if (string.IsNullOrEmpty(usernameToUse))
            {
                if (Properties.Settings.Default.RememberMe && !string.IsNullOrEmpty(Properties.Settings.Default.Username))
                {
                    usernameToUse = Properties.Settings.Default.Username;
                }
            }

            if (string.IsNullOrEmpty(usernameToUse))
            {
                MessageBox.Show("No user logged in. Please log in first.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT FullName, Email, PhoneNumber, Address FROM Users WHERE Username = @Username";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Username", usernameToUse);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            textBoxnamemanaccount.Text = reader["FullName"].ToString();
                            txtemailmanaccount.Text = reader["Email"].ToString();
                            txtmanaacount.Text = reader["PhoneNumber"].ToString();
                            txtmanaccount.Text = reader["Address"].ToString();
                            txtpassmanacc.Text = ""; 
                            
                            
                            isDataLoaded = true;
                        }
                        else
                        {
                            MessageBox.Show("User details not found for: " + usernameToUse);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading details: " + ex.Message);
            }
        }

        private void btnbackmanacc_Click(object sender, EventArgs e)
        {
            
            dashboard dashboard = new dashboard();
            dashboard.Show();
            this.Close();
        }


        private string HashPassword(string password)
        {
            using (System.Security.Cryptography.SHA256 sha256 = System.Security.Cryptography.SHA256.Create())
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


    }
}
