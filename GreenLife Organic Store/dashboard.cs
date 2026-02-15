using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GreenLife_Organic_Store
{
    public partial class dashboard : Form
    {
        public dashboard()
        {
            InitializeComponent();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void btnlogoutcusdash_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
        "Are you sure you want to log out?",
        "Confirm Logout",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                login login = new login();
                login.Show();
                this.Hide();
            }
        }

        private void btncussearchpro_Click(object sender, EventArgs e)
        {
            searchproducts searchproducts = new searchproducts();
            searchproducts.Show();
            this.Hide();
        }

        private void btnratings_Click(object sender, EventArgs e)
        {
            ratings ratings = new ratings();
            ratings.Show();
            this.Hide();
        }

        private void btnplaceorder_Click(object sender, EventArgs e)
        {
            searchproducts searchproducts = new searchproducts();
            searchproducts.Show();
            this.Hide();
        }

        private void btntrckorder_Click(object sender, EventArgs e)
        {
            trackorders trackorders = new trackorders();
            trackorders.Show();
            this.Hide();
        }

        private void btnaccount_Click(object sender, EventArgs e)
        {
            manageaccount manageaccount = new manageaccount();  
            manageaccount.Show();
            this.Hide();
        }
    }
}
