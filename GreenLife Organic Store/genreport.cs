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
    public partial class genreport : Form
    {

        SqlConnection con = new SqlConnection(
          @"Data Source=MSI\SQLEXPRESS;
          Initial Catalog=GreenLifeOrganicStore;
          Integrated Security=True;
          TrustServerCertificate=True");

        DataTable dt = new DataTable();
        // Removed unused image variables

        public genreport()
        {
            InitializeComponent();
            dataGridViewhistory.DataSource = null;
            dataGridViewhistory.Columns.Clear();

            dataGridViewhistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewhistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewhistory.MultiSelect = false;
            dataGridViewhistory.ReadOnly = true;
            dataGridViewhistory.AllowUserToAddRows = false;
            dataGridViewhistory.AllowUserToDeleteRows = false;
            dataGridViewhistory.RowHeadersVisible = false;

            dataGridViewhistory.EnableHeadersVisualStyles = false;

            dataGridViewhistory.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkGreen;
            dataGridViewhistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridViewhistory.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dataGridViewhistory.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            dataGridViewhistory.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 255, 240);

            dataGridViewhistory.RowTemplate.Height = 45;

        }

        private void btnbackhistory_Click(object sender, EventArgs e)
        {
            Admindashboard Admindashboard = new Admindashboard();
            Admindashboard.Show();
            this.Hide();
        }

        private void btnviewreport_Click(object sender, EventArgs e)
        {
            LoadReport(txtupdateorderstatus.Text.Trim());
        }

        // LOAD REPORT METHOD
        private void LoadReport(string search = "")
        {
            try
            {
                if (comboBoxhistoryexport.SelectedItem == null)
                {
                    MessageBox.Show("Please select a report type.");
                    return;
                }

                // ✅ Reset DataGridView manually (no external method)
                dataGridViewhistory.DataSource = null;
                dataGridViewhistory.Columns.Clear();
                dataGridViewhistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridViewhistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridViewhistory.MultiSelect = false;
                dataGridViewhistory.ReadOnly = true;
                dataGridViewhistory.AllowUserToAddRows = false;
                dataGridViewhistory.AllowUserToDeleteRows = false;
                dataGridViewhistory.RowHeadersVisible = false;
                dataGridViewhistory.RowTemplate.Height = 45;

                string reportType = comboBoxhistoryexport.SelectedItem.ToString();
                string query = "";

                if (reportType == "Sales Report")
                {
                    query = @"SELECT OrderID, UserID, OrderDate, TotalAmount
                      FROM Orders
                      WHERE CAST(OrderID AS VARCHAR) LIKE @search
                      OR CAST(UserID AS VARCHAR) LIKE @search";
                }
                else if (reportType == "Stock Report")
                {
                    query = @"SELECT ProductID, ProductName, Category,
                      Price, Stock, Supplier
                      FROM Products
                      WHERE ProductName LIKE @search
                      OR Category LIKE @search";
                }
                else if (reportType == "Customer Order History")
                {
                    query = @"SELECT OrderID, UserID, OrderDate,
                      Status, TotalAmount
                      FROM Orders
                      WHERE CAST(OrderID AS VARCHAR) LIKE @search
                      OR CAST(UserID AS VARCHAR) LIKE @search";
                }

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable newDt = new DataTable();
                    da.Fill(newDt);

                    dataGridViewhistory.DataSource = newDt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        
        private void btnexportreport_Click(object sender, EventArgs e)
        {
            ExportToCSV();
        }

        private void btnhistoryexport_Click(object sender, EventArgs e)
        {
            // "View" button should probably just load/refresh the report
            LoadReport(txtupdateorderstatus.Text.Trim());
        }

        private void ExportToCSV()
        {
            if (dataGridViewhistory.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv";
                sfd.FileName = (comboBoxhistoryexport.SelectedItem?.ToString() ?? "Report") + "_Report.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                     
                        for (int i = 0; i < dataGridViewhistory.Columns.Count; i++)
                        {
                            sw.Write(dataGridViewhistory.Columns[i].HeaderText);
                            if (i < dataGridViewhistory.Columns.Count - 1)
                                sw.Write(",");
                        }
                        sw.WriteLine();

                      
                        foreach (DataGridViewRow row in dataGridViewhistory.Rows)
                        {
                            for (int i = 0; i < dataGridViewhistory.Columns.Count; i++)
                            {
                                sw.Write(row.Cells[i].Value?.ToString());
                                if (i < dataGridViewhistory.Columns.Count - 1)
                                    sw.Write(",");
                            }
                            sw.WriteLine();
                        }
                    }

                    MessageBox.Show("CSV Exported Successfully!");
                }
            }
        }


        private void ExportToCSV(DataTable table)
        {
            if (table.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "CSV file|*.csv", FileName = "Report.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        // Write headers
                        sw.WriteLine(string.Join(",", table.Columns.Cast<DataColumn>().Select(c => c.ColumnName)));

                        // Write rows
                        foreach (DataRow row in table.Rows)
                        {
                            sw.WriteLine(string.Join(",", row.ItemArray.Select(f => f.ToString().Replace(",", ";"))));
                        }
                    }
                    MessageBox.Show("Exported successfully.");
                }
            }
        }


        private void dataGridViewhistory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBoxhistoryex_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxhistoryexport_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtupdateorderstatus.Clear();
            LoadReport();
        }

        private void txtupdateorderstatus_TextChanged(object sender, EventArgs e)
        {
            LoadReport(txtupdateorderstatus.Text.Trim());
        }

        private void genreport_Load(object sender, EventArgs e)
        {

        }
    }
}
