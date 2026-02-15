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


    public partial class updatecustomers : Form
    {
        // SQL CONNECTION
        SqlConnection con = new SqlConnection(
            @"Data Source=MSI\SQLEXPRESS;
              Initial Catalog=GreenLifeOrganicStore;
              Integrated Security=True;
              Encrypt=True;
              TrustServerCertificate=True");

        public updatecustomers()
        {
            InitializeComponent();
        }

        // PASSWORD HASH METHOD
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void addProductDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            addproduct addproduct = new addproduct();
            addproduct.Show();
            this.Hide();
        }

        private void updateProductDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateproducts updateproducts = new updateproducts();   
            updateproducts.Show();
            this.Hide();
        }

        private void deleteProductDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageProductDetails ManageProductDetails = new ManageProductDetails();
            ManageProductDetails.Show();
            this.Hide();
        }

        private void viewAndUpdateCustomerInformationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            managecustomerdetails managecustomerdetails = new managecustomerdetails();
            managecustomerdetails.Show();
            this.Hide();
        }

        private void btnviewcus_Click(object sender, EventArgs e)
        {
            string searchText = txtsearchupdatecus.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show("Please enter User ID or Full Name");
                return;
            }

            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT UserID, FullName, Email, PhoneNumber, Address, Username " +
                    "FROM Users " +
                    "WHERE FullName LIKE @name OR UserID = TRY_CONVERT(INT, @id)", con);

                cmd.Parameters.AddWithValue("@name", "%" + searchText + "%");
                cmd.Parameters.AddWithValue("@id", searchText);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewupdateuser.AutoGenerateColumns = true;
                dataGridViewupdateuser.DataSource = dt;

                if (dt.Rows.Count == 0)
                    MessageBox.Show("No user found");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void updatecustomers_Load(object sender, EventArgs e)
        {
            
        }

        private void btnbackupdate_Click(object sender, EventArgs e)
        {
            Admindashboard Admindashboard = new Admindashboard();
            Admindashboard.Show();
            this.Hide();
        }

        private void dataGridViewupdateuser_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewupdateuser.Rows[e.RowIndex];

                txtfullnameupdate.Text = row.Cells["FullName"].Value.ToString();
                txtupdateemail.Text = row.Cells["Email"].Value.ToString();
                txtphonumupdate.Text = row.Cells["PhoneNumber"].Value.ToString();
                txtaddressup.Text = row.Cells["Address"].Value.ToString();
                txtusernup.Text = row.Cells["Username"].Value.ToString();
            }
        }

        private void btnupadtecustomer_Click(object sender, EventArgs e)
        {
            if (dataGridViewupdateuser.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to update");
                return;
            }

            int userId = Convert.ToInt32(
                dataGridViewupdateuser.SelectedRows[0].Cells["UserID"].Value);

            try
            {
                con.Open();

                SqlCommand cmd;

                //Update WITH password
                if (!string.IsNullOrWhiteSpace(txtpasssup.Text))
                {
                    string hashedPassword = HashPassword(txtpasssup.Text);

                    cmd = new SqlCommand(
                        "UPDATE Users SET " +
                        "FullName=@FullName, Email=@Email, PhoneNumber=@Phone, " +
                        "Address=@Address, Username=@Username, PasswordHash=@PasswordHash " +
                        "WHERE UserID=@UserID", con);

                    cmd.Parameters.AddWithValue("@PasswordHash", hashedPassword);
                }
                //Update WITHOUT password
                else
                {
                    cmd = new SqlCommand(
                        "UPDATE Users SET " +
                        "FullName=@FullName, Email=@Email, PhoneNumber=@Phone, " +
                        "Address=@Address, Username=@Username " +
                        "WHERE UserID=@UserID", con);
                }

                cmd.Parameters.AddWithValue("@FullName", txtfullnameupdate.Text);
                cmd.Parameters.AddWithValue("@Email", txtupdateemail.Text);
                cmd.Parameters.AddWithValue("@Phone", txtphonumupdate.Text);
                cmd.Parameters.AddWithValue("@Address", txtaddressup.Text);
                cmd.Parameters.AddWithValue("@Username", txtusernup.Text);
                cmd.Parameters.AddWithValue("@UserID", userId);

                cmd.ExecuteNonQuery();

                MessageBox.Show("User updated successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }
}
