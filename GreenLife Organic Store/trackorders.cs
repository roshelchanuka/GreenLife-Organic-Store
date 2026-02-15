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
    public partial class trackorders : Form
    {

        SqlConnection con = new SqlConnection(
            @"Data Source=MSI\SQLEXPRESS;Initial Catalog=GreenLifeOrganicStore;Integrated Security=True;TrustServerCertificate=True"
        );

        DataTable orderTable = new DataTable();
        int currentImageIndex = 0;

        public trackorders()
        {
            InitializeComponent();

            dataGridViewtrackorder.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewtrackorder.MultiSelect = false;
            pictureBoxtrackorder.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void btnbackTMO_Click(object sender, EventArgs e)
        {
            searchproducts searchproducts = new searchproducts();
            searchproducts.Show();
            this.Hide();
        }

        private int GetCurrentUserID()
        {
             int userId = -1;
             try
             {
                 string username = login.CurrentSessionUser ?? GreenLife_Organic_Store.Properties.Settings.Default.Username;
                 if (string.IsNullOrEmpty(username)) return -1;

                 if (con.State == ConnectionState.Closed) con.Open();
                 SqlCommand cmd = new SqlCommand("SELECT UserID FROM Users WHERE Username = @Username", con);
                 cmd.Parameters.AddWithValue("@Username", username);
                 object result = cmd.ExecuteScalar();
                 if (result != null) userId = Convert.ToInt32(result);
                 con.Close();
             }
             catch (Exception ex) 
             {
                 MessageBox.Show("Error getting user: " + ex.Message);
                 if (con.State == ConnectionState.Open) con.Close();
             }
             return userId;
        }

        private void btntrackorder_Click(object sender, EventArgs e)
        {
            try
            {
                int currentUserId = GetCurrentUserID();
                if (currentUserId == -1)
                {
                    MessageBox.Show("Please login to track orders.");
                    return;
                }

                orderTable.Clear();

                

                string searchValue = txtsearchtrackorder.Text.Trim();
                string query = @"SELECT o.OrderID, o.UserID, u.UserName, oi.ProductID, p.ProductName, oi.Quantity, oi.Price, 
                                 (oi.Quantity * oi.Price) AS TotalPrice, p.ProductImage, o.Status
                                 FROM Orders o
                                 INNER JOIN OrderItems oi ON o.OrderID = oi.OrderID
                                 INNER JOIN Products p ON oi.ProductID = p.ProductID
                                 INNER JOIN Users u ON o.UserID = u.UserID
                                 WHERE o.UserID = @CurrentUserID";

                if (!string.IsNullOrEmpty(searchValue))
                {
                    
                    query += " AND (CAST(o.OrderID AS VARCHAR) LIKE @Search OR p.ProductName LIKE @Search)";
                }

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@CurrentUserID", currentUserId);
                if (!string.IsNullOrEmpty(searchValue))
                {
                    da.SelectCommand.Parameters.AddWithValue("@Search", "%" + searchValue + "%");
                }

                da.Fill(orderTable);

                dataGridViewtrackorder.DataSource = orderTable;

                if (orderTable.Rows.Count > 0)
                {
                    currentImageIndex = 0;
                    ShowImage(currentImageIndex);
                }
                else
                {
                    pictureBoxtrackorder.Image = null;
                    MessageBox.Show("No orders found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching orders: " + ex.Message);
            }
        }

        void ShowImage(int index)
        {
            if (orderTable.Rows.Count == 0) return;

            string imagePath = orderTable.Rows[index]["ProductImage"].ToString();

            if (!string.IsNullOrEmpty(imagePath) && System.IO.File.Exists(imagePath))
                pictureBoxtrackorder.Image = Image.FromFile(imagePath);
            else
                pictureBoxtrackorder.Image = null;
        }


        private void dataGridViewtrackorder_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewtrackorder.SelectedRows.Count > 0)
            {
                currentImageIndex = dataGridViewtrackorder.SelectedRows[0].Index;
                ShowImage(currentImageIndex);
            }
        }

        private void labeltrackorderinput_Click(object sender, EventArgs e)
        {

        }

        private void pictureBoxtrackorder_Click(object sender, EventArgs e)
        {

        }

        private void btnPreviousImagetrackorder_Click(object sender, EventArgs e)
        {
            if (orderTable.Rows.Count == 0) return;

            currentImageIndex--;

            if (currentImageIndex < 0)
                currentImageIndex = orderTable.Rows.Count - 1;

            ShowImage(currentImageIndex);
        }

        private void btnNextImagetrackorder_Click(object sender, EventArgs e)
        {
            if (orderTable.Rows.Count == 0) return;

            currentImageIndex++;

            if (currentImageIndex >= orderTable.Rows.Count)
                currentImageIndex = 0;

            ShowImage(currentImageIndex);
        }
    }
}
