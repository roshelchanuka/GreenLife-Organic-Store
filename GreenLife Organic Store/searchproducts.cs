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


    public partial class searchproducts : Form
    {
        // SQL connection
        SqlConnection con = new SqlConnection(
    "Data Source=MSI\\SQLEXPRESS;Initial Catalog=GreenLifeOrganicStore;Integrated Security=True"
);


        DataTable productTable = new DataTable();
        int currentImageIndex = 0;

      
        public searchproducts()
        {
            InitializeComponent();
            pictureBoxsearchpro.SizeMode = PictureBoxSizeMode.Zoom;

           
            pictureBoxsearchpro.SizeMode = PictureBoxSizeMode.Zoom;
            LoadProducts();
        }

        void LoadProducts()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Products", con);

                productTable.Clear();
                da.Fill(productTable);

                dataGridViewsearchpro.DataSource = productTable;

                if (productTable.Rows.Count > 0)
                {
                    currentImageIndex = 0;
                    ShowImage(0);
                }
                else
                {
                    pictureBoxsearchpro.Image = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        private void btnbackseacrhpro_Click(object sender, EventArgs e)
        {
            dashboard dashboard = new dashboard();
            dashboard.Show();
            this.Hide();
        }

        private void btnsearchorder_Click(object sender, EventArgs e)
        {
            try
            {
                string search = txtsearchpro.Text.Trim();
                if (string.IsNullOrEmpty(search))
                {
                    LoadProducts(); 
                    return;
                }

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM Products WHERE ProductName LIKE @search OR Category LIKE @search OR CAST(ProductID AS VARCHAR) LIKE @search",
                    con
                );
                da.SelectCommand.Parameters.AddWithValue("@search", "%" + search + "%");

                productTable = new DataTable();
                da.Fill(productTable);

                dataGridViewsearchpro.DataSource = productTable;
                currentImageIndex = 0;

                if (productTable.Rows.Count > 0)
                {
                    ShowImage(0);
                }
                else
                {
                    pictureBoxsearchpro.Image = null;
                    MessageBox.Show("No products found!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search Error: " + ex.Message);
            }
        }

   

        private void dataGridViewsearchpro_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewsearchpro.SelectedRows.Count > 0)
            {
                int rowIndex = dataGridViewsearchpro.SelectedRows[0].Index;
                currentImageIndex = rowIndex;
                ShowImage(currentImageIndex);
            }
        }

     
        void ShowImage(int index)
        {
            if (productTable == null || productTable.Rows.Count == 0)
    {
        pictureBoxsearchpro.Image = null;
        return;
    }

              string imagePath = productTable.Rows[index]["ProductImage"].ToString();

                if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
             {
                      using (var img = Image.FromFile(imagePath))
                {
                         pictureBoxsearchpro.Image = new Bitmap(img);
                }
    }
    else
    {
        pictureBoxsearchpro.Image = null;
    }
        }

        private void pictureBoxsearchpro_Click(object sender, EventArgs e)
        {

        }

        private void btnPreviousImagecus_Click(object sender, EventArgs e)
        {
            if (productTable.Rows.Count == 0) return;

            currentImageIndex--;

            if (currentImageIndex < 0)
                currentImageIndex = productTable.Rows.Count - 1;

            ShowImage(currentImageIndex);
        }

        private void btnNextImagecus_Click(object sender, EventArgs e)
        {
            if (productTable.Rows.Count == 0) return;

            currentImageIndex++;

            if (currentImageIndex >= productTable.Rows.Count)
                currentImageIndex = 0;

            ShowImage(currentImageIndex);
        }

        private void btnplaceoredercustomer_Click(object sender, EventArgs e)
        {
            if (dataGridViewsearchpro.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a product");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtquantity.Text))
            {
                MessageBox.Show("Please enter quantity (Example: 1KG or 500G)");
                return;
            }

            try
            {
                string input = txtquantity.Text.Trim().ToUpper();

                decimal enteredQty = 0;

                // Detect KG
                if (input.EndsWith("KG"))
                {
                    input = input.Replace("KG", "");
                    enteredQty = Convert.ToDecimal(input);
                }
                // Detect G
                else if (input.EndsWith("G"))
                {
                    input = input.Replace("G", "");
                    enteredQty = Convert.ToDecimal(input) / 1000; 
                }
                else
                {
                    MessageBox.Show("Please enter quantity with KG or G (Example: 1KG or 500G)");
                    return;
                }

                if (enteredQty <= 0)
                {
                    MessageBox.Show("Quantity must be greater than 0");
                    return;
                }

                int productID = Convert.ToInt32(
                    dataGridViewsearchpro.SelectedRows[0].Cells["ProductID"].Value
                );

                decimal price = Convert.ToDecimal(
                    dataGridViewsearchpro.SelectedRows[0].Cells["Price"].Value
                );

                decimal stock = Convert.ToDecimal(
                    dataGridViewsearchpro.SelectedRows[0].Cells["Stock"].Value
                );

                if (enteredQty > stock)
                {
                    MessageBox.Show("Not enough stock available!");
                    return;
                }

                con.Open();

     
                SqlCommand createOrder = new SqlCommand(
                    "INSERT INTO Orders (UserID, TotalAmount) OUTPUT INSERTED.OrderID VALUES (@UserID, 0)",
                    con
                );

                createOrder.Parameters.AddWithValue("@UserID", 1);
                int orderID = (int)createOrder.ExecuteScalar();

           
                SqlCommand insertItem = new SqlCommand(
                    "INSERT INTO OrderItems (OrderID, ProductID, Quantity, Price) VALUES (@OrderID, @ProductID, @Quantity, @Price)",
                    con
                );

                insertItem.Parameters.AddWithValue("@OrderID", orderID);
                insertItem.Parameters.AddWithValue("@ProductID", productID);
                insertItem.Parameters.AddWithValue("@Quantity", enteredQty);
                insertItem.Parameters.AddWithValue("@Price", price);

                insertItem.ExecuteNonQuery();

                
                SqlCommand updateStock = new SqlCommand(
                    "UPDATE Products SET Stock = Stock - @Qty WHERE ProductID = @ProductID",
                    con
                );

                updateStock.Parameters.AddWithValue("@Qty", enteredQty);
                updateStock.Parameters.AddWithValue("@ProductID", productID);
                updateStock.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Product added to cart successfully!");
                txtquantity.Clear();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        private void searchproductscus_Load(object sender, EventArgs e)
        {

        }

        private void btncartgo_Click(object sender, EventArgs e)
        {
            cart cart = new cart();
            cart.Show();
            this.Hide();
        }
    }
}
