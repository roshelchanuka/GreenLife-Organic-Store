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
    public partial class Admindashboard : Form
    {

        SqlConnection con = new SqlConnection(
        "Data Source=MSI\\SQLEXPRESS;Initial Catalog=GreenLifeOrganicStore;Integrated Security=True"
    );
        void LoadOrders()
        {
            try
            {
                string query = "SELECT * FROM Orders";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewadmindash.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        public Admindashboard()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void btnadminregister_Click(object sender, EventArgs e)
        {
            registeradmin registeradmin = new registeradmin();
            registeradmin.Show();
            this.Hide();
        }

        private void btnmanagePD_Click(object sender, EventArgs e)
        {
            addproduct addproduct = new addproduct();
                addproduct.Show();
            this.Hide();
        }

        private void btnadminlogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Are you sure you want to log out?",
        "Confirm Logout",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                adminlog adminlog = new adminlog();
                adminlog.Show();
                this.Hide();
            }
        }

        private void btnmanageCD_Click(object sender, EventArgs e)
        {
            managecustomerdetails managecustomerdetails = new managecustomerdetails();
            managecustomerdetails.Show();
            this.Hide();
        }

        private void btnManageO_Click(object sender, EventArgs e)
        {
            manageorders manageorders = new manageorders();
            manageorders.Show();
            this.Hide();
        }

        private void btngenerateR_Click(object sender, EventArgs e)
        {
            genreport genreport = new genreport();
            genreport.Show();
            this.Hide();
        }

        private void dataGridViewadmindash_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnviewstocks_Click(object sender, EventArgs e)
        {
            alert alert = new alert();
            alert.Show();
            this.Hide();
        }

        private void btnadminviewrating_Click(object sender, EventArgs e)
        {
            ratings ratings = new ratings();
            ratings.Show();
            this.Hide();
        }
    }
}
