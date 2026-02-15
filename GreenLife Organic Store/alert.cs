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
    public partial class alert : Form
    {

        private List<string> imageList = new List<string>();
        private int currentImageIndex = 0;


        private string connectionString =
           @"Data Source=MSI\SQLEXPRESS;Initial Catalog=GreenLifeOrganicStore;Integrated Security=True;TrustServerCertificate=True";

        public alert()
        {
            InitializeComponent();
            LoadStockAlerts();
        }


        private void LoadStockAlerts()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                   
                    string query = "SELECT ProductID, ProductName, Stock as CurrentStock FROM Products WHERE Stock <= 5";
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridViewvsn.DataSource = dt;

                    
                    dataGridViewvsn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dataGridViewvsn.RowTemplate.Height = 30;
                }
                LoadImagesFromAlerts();


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading stock alerts: " + ex.Message);
            }
        }

        private void LoadImagesFromAlerts()
        {
            imageList.Clear();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"
        SELECT p.ProductImage
        FROM StockAlerts sa
        JOIN Products p ON sa.ProductID = p.ProductID";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (!reader.IsDBNull(0))
                        imageList.Add(reader.GetString(0));
                }
            }

            if (imageList.Count > 0)
            {
                currentImageIndex = 0;
                ShowImage();
            }
        }


        private void ShowImage()
        {
            if (imageList.Count == 0) return;

            string path = imageList[currentImageIndex];

            if (System.IO.File.Exists(path))
            {
                pictureBoxstocknotfy.Image = Image.FromFile(path);
                pictureBoxstocknotfy.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }


        private void dataGridViewvsn_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void alert_Load(object sender, EventArgs e)
        {

        }

        private void btnbackvsn_Click(object sender, EventArgs e)
        {
            Admindashboard Admindashboard = new Admindashboard();
            Admindashboard.Show();
            this.Hide();
        }

        private void pictureBoxaleart_Click(object sender, EventArgs e)
        {

        }

        private void btnPreviousImagaleart_Click(object sender, EventArgs e)
        {

        }

        private void btnPreviousImagestocknotify_Click(object sender, EventArgs e)
        {
            if (imageList.Count == 0) return;

            currentImageIndex--;

            if (currentImageIndex < 0)
                currentImageIndex = imageList.Count - 1;

            ShowImage();
        }

        private void btnNextImagestoknotify_Click(object sender, EventArgs e)
        {
            if (imageList.Count == 0) return;

            currentImageIndex++;

            if (currentImageIndex >= imageList.Count)
                currentImageIndex = 0;

            ShowImage();
        }
    }
}
