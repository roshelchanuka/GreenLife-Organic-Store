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
    public partial class updateproducts : Form
    {

       
        SqlConnection con = new SqlConnection(
            @"Data Source=MSI\SQLEXPRESS;
              Initial Catalog=GreenLifeOrganicStore;
              Integrated Security=True;
              Encrypt=True;
              TrustServerCertificate=True");

        
        string imagePath = "";


        public updateproducts()
        {
            InitializeComponent();
        }

        private void addProductDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void addProductDetailsToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            addproduct addproduct = new addproduct();
            addproduct.Show();
            this.Hide();
        }

        private void updateProductDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateproducts updateproducts = new updateproducts();
            updateproducts.Show();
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

        private void btnbackupproduct_Click(object sender, EventArgs e)
        {
            ManageProductDetails ManageProductDetails = new ManageProductDetails();
            ManageProductDetails.Show();
            this.Hide();
        }

        private void btnviewproduct_Click(object sender, EventArgs e)
        {
            string searchText = txtsearchupdateproduct.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show("Please enter Product ID or Product Name");
                return;
            }

            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT ProductID, ProductName, Category, Price, Stock, Supplier, Discount, ProductImage " +
                    "FROM Products " +
                    "WHERE ProductName LIKE @name OR ProductID = TRY_CONVERT(INT, @id)", con);

                cmd.Parameters.AddWithValue("@name", "%" + searchText + "%");
                cmd.Parameters.AddWithValue("@id", searchText);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = dt;

                if (dt.Rows.Count == 0)
                    MessageBox.Show("No product found");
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

        private void pictureBoxupdateproduct_Click(object sender, EventArgs e)
        {
            btnaddimageup_Click(sender, e);
        }

        private void btnaddimageup_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                imagePath = ofd.FileName;
                pictureBoxupdateproduct.ImageLocation = imagePath;
            }
        }

        private void btnaddproductsup_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textproductnameup.Text = row.Cells["ProductName"].Value.ToString();
                txtcatup.Text = row.Cells["Category"].Value.ToString();
                txtpriceup.Text = row.Cells["Price"].Value.ToString();
                txtstockup.Text = row.Cells["Stock"].Value.ToString();
                txtsupup.Text = row.Cells["Supplier"].Value.ToString();
                txtdisup.Text = row.Cells["Discount"].Value.ToString();

                imagePath = row.Cells["ProductImage"].Value.ToString();

                if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
                {
                    pictureBoxupdateproduct.ImageLocation = imagePath;
                }
                else
                {
                    pictureBoxupdateproduct.Image = null;
                }
            }
        }

        private void btnupproduct_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product to update");
                return;
            }

            int productId = Convert.ToInt32(
                dataGridView1.SelectedRows[0].Cells["ProductID"].Value
            );

            try
            {
               
                string priceInput = txtpriceup.Text.Trim().ToUpper()
                                    .Replace("RS.", "")
                                    .Replace("RS", "")
                                    .Trim();

                decimal price = Convert.ToDecimal(priceInput);

             
                string stockInput = txtstockup.Text.Trim().ToUpper();

                decimal stock = 0;

                if (stockInput.EndsWith("KG"))
                {
                    stockInput = stockInput.Replace("KG", "");
                    stock = Convert.ToDecimal(stockInput);
                }
                else if (stockInput.EndsWith("G"))
                {
                    stockInput = stockInput.Replace("G", "");
                    stock = Convert.ToDecimal(stockInput) / 1000; 
                }
                else
                {
                    stock = Convert.ToDecimal(stockInput);
                }

                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Products SET " +
                    "ProductName=@ProductName, Category=@Category, Price=@Price, " +
                    "Stock=@Stock, Supplier=@Supplier, Discount=@Discount, ProductImage=@ProductImage " +
                    "WHERE ProductID=@ProductID", con);

                cmd.Parameters.AddWithValue("@ProductName", textproductnameup.Text);
                cmd.Parameters.AddWithValue("@Category", txtcatup.Text);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@Stock", stock);
                cmd.Parameters.AddWithValue("@Supplier", txtsupup.Text);
                cmd.Parameters.AddWithValue("@Discount", Convert.ToDecimal(txtdisup.Text));
                cmd.Parameters.AddWithValue("@ProductImage", imagePath);
                cmd.Parameters.AddWithValue("@ProductID", productId);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Product updated successfully");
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
    }
}
