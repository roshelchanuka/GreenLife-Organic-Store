using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GreenLife_Organic_Store
{
    public partial class ManageProductDetails : Form
    {

        List<string> imageList = new List<string>();
        int currentImageIndex = 0;
        public ManageProductDetails()
        {
            InitializeComponent();
        }

        private void manageCustomerDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            managecustomerdetails managecustomerdetails = new managecustomerdetails();
            managecustomerdetails.Show();
            this.Hide();
        }

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Admindashboard Admindashboard = new Admindashboard();
            Admindashboard.Show();
            this.Hide();
        }

        private void registerAdminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            registeradmin registeradmin = new registeradmin();
            registeradmin.Show();
            this.Hide();
        }

        private void btnaddproduct_Click(object sender, EventArgs e)
        {
            addproduct addproduct = new addproduct();
            addproduct.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void ManageProductDetails_Load(object sender, EventArgs e)
        {
            try
            {
               
                SqlConnection con = new SqlConnection(
                    @"Data Source=MSI\SQLEXPRESS;Initial Catalog=GreenLifeOrganicStore;Integrated Security=True;TrustServerCertificate=True");

              
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Products", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                
                dataGridView1.DataSource = dt;

            
                imageList.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    string imgPath = row["ProductImage"].ToString();
                    if (!string.IsNullOrEmpty(imgPath) && System.IO.File.Exists(imgPath))
                    {
                        imageList.Add(imgPath);
                    }
                }

                
                if (imageList.Count > 0)
                {
                    pictureBoxMPD.ImageLocation = imageList[0];
                    pictureBoxMPD.SizeMode = PictureBoxSizeMode.Zoom;
                    currentImageIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void pictureBoxMPD_Click(object sender, EventArgs e)
        {

        }

       
        private void btnPreviousImage_Click(object sender, EventArgs e)
        {
            if (imageList.Count == 0) return;

            currentImageIndex--;
            if (currentImageIndex < 0) currentImageIndex = imageList.Count - 1;

            pictureBoxMPD.ImageLocation = imageList[currentImageIndex];
            pictureBoxMPD.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void btnNextImage_Click(object sender, EventArgs e)
        {
            if (imageList.Count == 0) return;

            currentImageIndex++;
            if (currentImageIndex >= imageList.Count) currentImageIndex = 0;

            pictureBoxMPD.ImageLocation = imageList[currentImageIndex];
            pictureBoxMPD.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
           
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           
            int productId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ProductID"].Value);

           
            DialogResult result = MessageBox.Show("Are you sure you want to delete this product?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    string connectionString = @"Data Source=MSI\SQLEXPRESS;Initial Catalog=GreenLifeOrganicStore;Integrated Security=True;TrustServerCertificate=True";
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        string sql = "DELETE FROM Products WHERE ProductID = @ProductID";
                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        {
                            cmd.Parameters.AddWithValue("@ProductID", productId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Product deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);

                  
                    ManageProductDetails_Load(null, null);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            updateproducts updateproducts = new updateproducts();
            updateproducts.Show();
            this.Hide();
        }

        private void btnbackmpd_Click(object sender, EventArgs e)
        {
            Admindashboard Admindashboard = new Admindashboard();
            Admindashboard.Show();
            this.Hide();
        }

        private void manageOrdersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            manageorders manageorders = new manageorders();
            manageorders.Show();
            this.Hide();
        }

        private void generateReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            genreport genreport = new genreport();
            genreport.Show();
            this.Hide();
        }
    }
}
