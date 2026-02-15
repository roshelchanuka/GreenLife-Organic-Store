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
    public partial class viewrating : Form
    {

        SqlConnection con = new SqlConnection(@"Data Source=MSI\SQLEXPRESS;Initial Catalog=GreenLifeOrganicStore;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");

        public viewrating()
        {
            InitializeComponent();
        }

        private void btnbackratingsview_Click(object sender, EventArgs e)
        {
            ratings ratings = new ratings();
            ratings.Show();
            this.Hide();
        }

        private void dataGridViewviewrating_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void viewrating_Load(object sender, EventArgs e)
        {
            LoadRatings();

            
            if (dataGridViewviewrating.Columns["Feedback"] != null)
            {
                dataGridViewviewrating.Columns["Feedback"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }

            
            dataGridViewviewrating.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

           
            dataGridViewviewrating.RowTemplate.Height = 50;

            
            dataGridViewviewrating.Columns["Feedback"].Width = 500; 
        }

        private void LoadRatings()
        {
            try
            {
                string selectQuery = "SELECT Feedback, RatingDate FROM CustomerRatings ORDER BY RatingDate DESC";
                SqlDataAdapter da = new SqlDataAdapter(selectQuery, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewviewrating.DataSource = dt;

               
                dataGridViewviewrating.Columns["Feedback"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                dataGridViewviewrating.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading ratings: " + ex.Message);
            }
        }
    }
}
