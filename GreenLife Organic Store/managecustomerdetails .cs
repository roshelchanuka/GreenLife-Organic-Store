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
    public partial class managecustomerdetails : Form
    {
        
        string connectionString = @"Data Source=MSI\SQLEXPRESS;Initial Catalog=GreenLifeOrganicStore;Integrated Security=True;TrustServerCertificate=True";


        public managecustomerdetails()
        {
            InitializeComponent();
        }
        private void managecustomerdetails_Load(object sender, EventArgs e)
        {

        }

        private void menuStripmanagecus_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void addProductDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            addproduct addproduct = new addproduct();
            addproduct.Show();
            this.Hide();
        }

        private void deleteProductDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageProductDetails ManageProductDetails = new ManageProductDetails();
            ManageProductDetails.Show();
            this.Hide();
        }

        private void viewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            btnviewcus_Click(sender, e);
        }

        private void manageCustomerDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void btnviewcus_Click(object sender, EventArgs e)
        {
            try
            {
                
                string query = "SELECT UserID, FullName, Email, PhoneNumber, Address, Username, CreatedAt FROM Users";

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);  

                     
                        dataGridViewmanagecd.DataSource = dt;

                       
                        dataGridViewmanagecd.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customer data: " + ex.Message);
            }
        }

        private void dataGridViewmanagecd_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btndeletecus_Click(object sender, EventArgs e)
        {
            try
            {
               
                if (dataGridViewmanagecd.SelectedRows.Count > 0)
                {
                   
                    int userID = Convert.ToInt32(dataGridViewmanagecd.SelectedRows[0].Cells["UserID"].Value);

                 
                    DialogResult result = MessageBox.Show("Are you sure you want to delete this customer?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                       
                        string query = "DELETE FROM Users WHERE UserID = @UserID";

                        using (SqlConnection con = new SqlConnection(connectionString))
                        {
                            using (SqlCommand cmd = new SqlCommand(query, con))
                            {
                                cmd.Parameters.AddWithValue("@UserID", userID);
                                con.Open();
                                int rowsAffected = cmd.ExecuteNonQuery();
                                con.Close();

                                if (rowsAffected > 0)
                                {
                                    MessageBox.Show("Customer deleted successfully!", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                   
                                    dataGridViewmanagecd.Rows.RemoveAt(dataGridViewmanagecd.SelectedRows[0].Index);
                                }
                                else
                                {
                                    MessageBox.Show("Failed to delete customer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select a customer to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void bnbaclMCD_Click(object sender, EventArgs e)
        {
            Admindashboard Admindashboard = new Admindashboard();
            Admindashboard.Show();
            this.Hide();
        }

        private void updateCustomerDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updatecustomers updatecustomers = new updatecustomers();    
            updatecustomers.Show();
            this.Hide();
        }

        private void btnupadtecus_Click(object sender, EventArgs e)
        {
            updatecustomers updatecustomers = new updatecustomers();
            updatecustomers.Show();
            this.Hide();
        }

        private void updateProductDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateproducts updateproducts = new updateproducts();
            updateproducts.Show();
            this.Hide();
        }
    }
}
