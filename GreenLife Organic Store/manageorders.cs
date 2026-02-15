using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GreenLife_Organic_Store
{
    public partial class manageorders : Form
    {
        SqlConnection con = new SqlConnection(
    @"Data Source=MSI\SQLEXPRESS;Initial Catalog=GreenLifeOrganicStore;Integrated Security=True;TrustServerCertificate=True"
);

        DataTable ordersTable = new DataTable();
        DataTable orderItemsTable = new DataTable();
        int currentImageIndex = 0;


        public manageorders()
        {
            InitializeComponent();
            LoadComboBox();
            LoadAllOrders();
        }

        private void LoadComboBox()
        {
            comboBoxupdateorder.Items.Clear();
            comboBoxupdateorder.Items.Add("Pending");
            comboBoxupdateorder.Items.Add("Shipped");
            comboBoxupdateorder.Items.Add("Delivered");
        }

        private void LoadAllOrders()
        {
            try
            {
                con.Open();
                string query = @"SELECT o.OrderID, o.UserID, u.Username, o.OrderDate, o.Status, o.TotalAmount
                                 FROM Orders o
                                 INNER JOIN Users u ON o.UserID = u.UserID";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                ordersTable.Clear();
                da.Fill(ordersTable);
                dataGridViewmo.DataSource = ordersTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { con.Close(); }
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
            updatecustomers updatecustomers = new updatecustomers();
            updatecustomers.Show();
            this.Hide();
        }

        private void manageOrdersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            manageorders manageorders = new manageorders();
            manageorders.Show();
            this.Hide();
        }

        private void btnViewallorders_Click(object sender, EventArgs e)
        {
            LoadAllOrders();
        }





        private void btnbacknmo_Click(object sender, EventArgs e)
        {
            Admindashboard Admindashboard = new Admindashboard();
            Admindashboard.Show();
            this.Hide();
        }

        private void btnuporderstatus_Click(object sender, EventArgs e)
        {
            if (dataGridViewmo.CurrentRow != null)
            {
                int orderId = Convert.ToInt32(dataGridViewmo.CurrentRow.Cells["OrderID"].Value);
                string newStatus = comboBoxupdateorder.SelectedItem?.ToString();

                if (string.IsNullOrEmpty(newStatus))
                {
                    MessageBox.Show("Please select a status to update.");
                    return;
                }

                try
                {
                    con.Open();
                    string query = "UPDATE Orders SET Status=@Status WHERE OrderID=@OrderID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@OrderID", orderId);
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                        MessageBox.Show("Order status updated successfully!");

                    LoadAllOrders();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally { con.Close(); }
            }
        }

        private void btnPreviousImagemanageorders_Click(object sender, EventArgs e)
        {
            if (currentImageIndex > 0)
            {
                currentImageIndex--;
                ShowImage();
            }
        }

        private void btnsearchorder_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                string query = @"SELECT o.OrderID, o.UserID, u.Username, o.OrderDate, o.Status, o.TotalAmount
                                 FROM Orders o
                                 INNER JOIN Users u ON o.UserID = u.UserID
                                 WHERE o.OrderID LIKE @search OR o.UserID LIKE @search OR u.Username LIKE @search";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@search", "%" + txtupdateorderstatus.Text + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewmo.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { con.Close(); }
        }

        private void dataGridViewmo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
              
                LoadOrderImages(Convert.ToInt32(dataGridViewmo.Rows[e.RowIndex].Cells["OrderID"].Value));
            }
        }

        private void LoadOrderImages(int orderId)
        {
            try
            {
                con.Open();
                string query = @"SELECT p.ProductImage FROM OrderItems oi
                         INNER JOIN Products p ON oi.ProductID = p.ProductID
                         WHERE oi.OrderID=@OrderID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@OrderID", orderId);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                orderItemsTable.Clear();
                da.Fill(orderItemsTable);

                if (orderItemsTable.Rows.Count > 0)
                {
                    currentImageIndex = 0;
                    ShowImage();
                }
                else
                {
                    pictureBoxmanageorders.Image = null; 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { con.Close(); }
        }



        private void ShowImage()
        {
            
            if (pictureBoxmanageorders.Image != null)
            {
                pictureBoxmanageorders.Image.Dispose();
                pictureBoxmanageorders.Image = null;
            }

            if (orderItemsTable.Rows.Count == 0) return;

            
            string imagePath = orderItemsTable.Rows[currentImageIndex]["ProductImage"].ToString();


            if (File.Exists(imagePath))
            {
       
                using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                {
                    pictureBoxmanageorders.Image = Image.FromStream(fs);
                }

                
                pictureBoxmanageorders.SizeMode = PictureBoxSizeMode.Zoom; 
            }
            else
            {
                pictureBoxmanageorders.Image = null;
                MessageBox.Show("Image not found:\n" + imagePath);
            }
        }

        private void pictureBoxmanageorders_Click(object sender, EventArgs e)
        {

        }

        private void btnNextImagemanageproduct_Click(object sender, EventArgs e)
        {
            if (currentImageIndex < orderItemsTable.Rows.Count - 1)
            {
                currentImageIndex++;
                ShowImage();
            }
        }

        private void comboBoxupdateorder_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void manageCustomerDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            managecustomerdetails managecustomerdetails = new managecustomerdetails();
            managecustomerdetails.Show();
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
