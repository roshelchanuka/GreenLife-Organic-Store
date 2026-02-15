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
using System.IO;



namespace GreenLife_Organic_Store
{
    public partial class addproduct : Form
    {
        public addproduct()
        {
            InitializeComponent();
        }

        private void manageOrdersToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuStripMPD_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void addProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            addproduct addproduct = new addproduct();
            addproduct.Show();
            this.Hide();
        }

        private void deleteProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageProductDetails ManageProductDetails = new ManageProductDetails();
            ManageProductDetails.Show();
            this.Hide();
        }

         private void updToolStripMenuItem_Click(object sender, EventArgs e)
        {
            updateproducts updateproducts = new updateproducts();
            updateproducts.Show();
            this.Hide();
        }

        private void btnbackaddproduct_Click(object sender, EventArgs e)
        {
            Admindashboard Admindashboard = new Admindashboard();
            Admindashboard.Show();
            this.Hide();
        }

        private void btnaddproducts_Click(object sender, EventArgs e)
        {
            try
            {
                decimal price;
                int stock;
                decimal discount;

                if (!decimal.TryParse(txtprice.Text, out price))
                {
                    MessageBox.Show("Please enter a valid price.");
                    return;
                }

                if (!int.TryParse(txtStock.Text, out stock))
                {
                    MessageBox.Show("Please enter a valid stock quantity.");
                    return;
                }

                
                if (string.IsNullOrWhiteSpace(txtDiscount.Text))
                {
                    discount = 0;
                }
                else if (!decimal.TryParse(txtDiscount.Text, out discount))
                {
                    MessageBox.Show("Please enter a valid discount.");
                    return;
                }

                string imagePath = "";
                if (pictureBox1.Image != null && pictureBox1.Tag != null)
                {
                    imagePath = pictureBox1.Tag.ToString();
                }

                SqlConnection con = new SqlConnection(
                    @"Data Source=MSI\SQLEXPRESS;
              Initial Catalog=GreenLifeOrganicStore;
              Integrated Security=True;
              TrustServerCertificate=True");

                string query = @"INSERT INTO Products
                        (ProductName, Category, Price, Stock, Supplier, Discount, ProductImage)
                         VALUES
                        (@ProductName, @Category, @Price, @Stock, @Supplier, @Discount, @ProductImage)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ProductName", textproductname.Text);
                cmd.Parameters.AddWithValue("@Category", txtcategory.Text);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@Stock", stock);
                cmd.Parameters.AddWithValue("@Supplier", txtSupplier.Text);
                cmd.Parameters.AddWithValue("@Discount", discount);
                cmd.Parameters.AddWithValue("@ProductImage", imagePath);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Product added successfully ✅");

                textproductname.Clear();
                txtcategory.Clear();
                txtprice.Clear();
                txtStock.Clear();
                txtSupplier.Clear();
                txtDiscount.Clear();
                pictureBox1.Image = null;
                pictureBox1.Tag = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
          
        }

        private void btnaddimage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(ofd.FileName);
                pictureBox1.SizeMode = PictureBoxSizeMode.Zoom; 
                pictureBox1.Tag = ofd.FileName; 
            }
        }

        private void generateReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            managecustomerdetails managecustomerdetails = new managecustomerdetails();
            managecustomerdetails.Show();
            this.Hide();
        }

        private void manageOrdersToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            manageorders manageorders = new manageorders();
            manageorders.Show();
            this.Hide();
        }

        private void generateReportsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            genreport genreport = new genreport();
            genreport.Show();
            this.Hide();
        }

        private void dashboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
             Admindashboard Admindashboard = new Admindashboard();
             Admindashboard.Show();
             this.Hide();
        }
    }
}
