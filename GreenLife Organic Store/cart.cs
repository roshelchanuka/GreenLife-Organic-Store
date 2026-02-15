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
    public partial class cart : Form
    {

        SqlConnection con = new SqlConnection(
             @"Data Source=MSI\SQLEXPRESS;Initial Catalog=GreenLifeOrganicStore;Integrated Security=True;TrustServerCertificate=True"
          );


        DataTable cartTable = new DataTable();
        int currentImageIndex = 0;
        decimal totalAmount = 0;

        public cart()
        {
            InitializeComponent();

            dataGridViewcart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewcart.MultiSelect = false;
            pictureBoxcart.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void cart_Load(object sender, EventArgs e)
        {
            LoadCart();
        }

        private int GetCurrentUserID()
        {
            int userId = -1;
            try
            {
                // Fallback if session is null (e.g. debugging without login)
                string username = login.CurrentSessionUser ?? GreenLife_Organic_Store.Properties.Settings.Default.Username;

                if (string.IsNullOrEmpty(username)) return -1;

                if (con.State == ConnectionState.Closed) con.Open();
                
                SqlCommand cmd = new SqlCommand("SELECT UserID FROM Users WHERE Username = @Username", con);
                cmd.Parameters.AddWithValue("@Username", username);
                object result = cmd.ExecuteScalar();
                
                if (result != null)
                {
                    userId = Convert.ToInt32(result);
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error getting user ID: " + ex.Message);
                if (con.State == ConnectionState.Open) con.Close();
            }
            return userId;
        }
       
        void LoadCart()
        {
            try
            {
                int userId = GetCurrentUserID();
                if (userId == -1) 
                {
                    // MessageBox.Show("Please login to view cart.");
                    return;
                }

                cartTable.Clear();  

                string query = @"SELECT oi.OrderItemID, 
                        oi.ProductID,
                        p.ProductName,
                        oi.Quantity,
                        oi.Price,
                        (oi.Quantity * oi.Price) AS TotalPrice,
                        p.ProductImage
                 FROM OrderItems oi
                 INNER JOIN Orders o ON oi.OrderID = o.OrderID
                 LEFT JOIN Products p ON oi.ProductID = p.ProductID
                 WHERE o.UserID = @UserID 
                 AND o.Status = 'Pending'";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@UserID", userId);

                da.Fill(cartTable);  

                dataGridViewcart.DataSource = cartTable;

                if (dataGridViewcart.Columns.Contains("TotalPrice"))
                    dataGridViewcart.Columns["TotalPrice"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleRight;

                CalculateTotal();

                if (cartTable.Rows.Count > 0)
                    ShowImage(0);
                else
                    pictureBoxcart.Image = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading cart: " + ex.Message);
            }
        }


 
        void CalculateTotal()
        {
            totalAmount = 0m;

            foreach (DataRow row in cartTable.Rows)
            {
                int qty = Convert.ToInt32(row["Quantity"]);
                decimal price = Convert.ToDecimal(row["Price"]);
                totalAmount += qty * price;
            }

            UpdateOrderTotal();   

            // MessageBox.Show("Total Amount : Rs. " + totalAmount.ToString("0.00"));
        }


  
        void ShowImage(int index)
        {
            if (cartTable.Rows.Count == 0) return;

            if (index < 0 || index >= cartTable.Rows.Count) return;

            string imagePath = cartTable.Rows[index]["ProductImage"].ToString();

            if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
                pictureBoxcart.Image = Image.FromFile(imagePath);
            else
                pictureBoxcart.Image = null;
        }

        void UpdateOrderTotal()
        {
            try
            {
                int userId = GetCurrentUserID();
                if (userId == -1) return;

                con.Open();

                SqlCommand cmd = new SqlCommand(@"
            UPDATE Orders 
            SET TotalAmount = @Total 
            WHERE UserID = @UserID AND Status = 'Pending'
        ", con);

                cmd.Parameters.AddWithValue("@Total", totalAmount);
                cmd.Parameters.AddWithValue("@UserID", userId);

                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating total: " + ex.Message);
                if (con.State == ConnectionState.Open) con.Close();
            }
        }




        private void btnbackcart_Click(object sender, EventArgs e)
        {
            searchproducts searchproducts = new searchproducts();
            searchproducts.Show();
            this.Hide();
        }

        private void dataGridViewcart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewcart.SelectedRows.Count > 0)
            {
                currentImageIndex = dataGridViewcart.SelectedRows[0].Index;
                ShowImage(currentImageIndex);
            }

        }

        private void btnconform_Click(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count == 0)
            {
                MessageBox.Show("Cart is empty");
                return;
            }

            MessageBox.Show("Order Confirmed Successfully!");

            trackorders trackorders = new trackorders();
            trackorders.Show();
            this.Hide();
        }

        private void btnremoveoredercustomer_Click(object sender, EventArgs e)
        {
            if (dataGridViewcart.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an order to remove");
                return;
            }

            int orderItemID = Convert.ToInt32(
                dataGridViewcart.SelectedRows[0].Cells["OrderItemID"].Value
            );

            DialogResult result = MessageBox.Show(
                "Are you sure you want to remove this item?",
                "Confirm",
                MessageBoxButtons.YesNo
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM OrderItems WHERE OrderItemID=@id", con);
                    cmd.Parameters.AddWithValue("@id", orderItemID);
                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Item removed successfully");

                    LoadCart(); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting item: " + ex.Message);
                }
            }

        }

        private void pictureBoxcart_Click(object sender, EventArgs e)
        {

        }

        private void btnPreviousImagecart_Click(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count == 0) return;

            currentImageIndex--;

            if (currentImageIndex < 0)
                currentImageIndex = cartTable.Rows.Count - 1;

            ShowImage(currentImageIndex);
        }

        private void btnNextImagecart_Click(object sender, EventArgs e)
        {
            if (cartTable.Rows.Count == 0) return;

            currentImageIndex++;

            if (currentImageIndex >= cartTable.Rows.Count)
                currentImageIndex = 0;

            ShowImage(currentImageIndex);
        }



        private void btntrackodercart_Click(object sender, EventArgs e)
        {
            trackorders trackorders = new trackorders();
            trackorders.Show();
            this.Hide();
        }
    }
}
