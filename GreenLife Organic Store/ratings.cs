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
    public partial class ratings : Form
    {

   

        SqlConnection con = new SqlConnection(@"Data Source=MSI\SQLEXPRESS;Initial Catalog=GreenLifeOrganicStore;Integrated Security=True");

        public ratings()
        {
            InitializeComponent();
        }

        private void btnbackratings_Click(object sender, EventArgs e)
        {
            dashboard dashboard = new dashboard();
            dashboard.Show();
                this.Hide();
        }

        private void linkLabelratings_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            viewrating viewrating = new viewrating();
            viewrating.Show();
            this.Hide();
        }

        private void richTextBoxratings_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnaddrating_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(richTextBoxratings.Text))
                {
                    MessageBox.Show("Please enter your feedback before submitting.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string insertQuery = "INSERT INTO CustomerRatings (Feedback) VALUES (@Feedback)";
                SqlCommand cmd = new SqlCommand(insertQuery, con);
                cmd.Parameters.AddWithValue("@Feedback", richTextBoxratings.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Thank you for your feedback!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

               
                richTextBoxratings.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (con.State == ConnectionState.Open)
                    con.Close();
            }
        }

        private void ratings_Load(object sender, EventArgs e)
        {

        }
    }
}
