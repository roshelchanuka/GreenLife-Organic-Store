namespace GreenLife_Organic_Store
{
    partial class ManageProductDetails
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStripMPD = new System.Windows.Forms.MenuStrip();
            this.dashboardToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.registerAdminToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageCustomerDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manageOrdersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.generateReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.btnaddproduct = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pictureBoxMPD = new System.Windows.Forms.PictureBox();
            this.btnNextImage = new System.Windows.Forms.Button();
            this.btnPreviousImage = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnbackmpd = new System.Windows.Forms.Button();
            this.menuStripMPD.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMPD)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStripMPD
            // 
            this.menuStripMPD.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStripMPD.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dashboardToolStripMenuItem,
            this.registerAdminToolStripMenuItem,
            this.manageCustomerDetailsToolStripMenuItem,
            this.manageOrdersToolStripMenuItem,
            this.generateReportsToolStripMenuItem});
            this.menuStripMPD.Location = new System.Drawing.Point(0, 0);
            this.menuStripMPD.Name = "menuStripMPD";
            this.menuStripMPD.Size = new System.Drawing.Size(1081, 28);
            this.menuStripMPD.TabIndex = 0;
            this.menuStripMPD.Text = "menuStrip1";
            // 
            // dashboardToolStripMenuItem
            // 
            this.dashboardToolStripMenuItem.Name = "dashboardToolStripMenuItem";
            this.dashboardToolStripMenuItem.Size = new System.Drawing.Size(96, 24);
            this.dashboardToolStripMenuItem.Text = "Dashboard";
            this.dashboardToolStripMenuItem.Click += new System.EventHandler(this.dashboardToolStripMenuItem_Click);
            // 
            // registerAdminToolStripMenuItem
            // 
            this.registerAdminToolStripMenuItem.Name = "registerAdminToolStripMenuItem";
            this.registerAdminToolStripMenuItem.Size = new System.Drawing.Size(125, 24);
            this.registerAdminToolStripMenuItem.Text = "Register Admin";
            this.registerAdminToolStripMenuItem.Click += new System.EventHandler(this.registerAdminToolStripMenuItem_Click);
            // 
            // manageCustomerDetailsToolStripMenuItem
            // 
            this.manageCustomerDetailsToolStripMenuItem.Name = "manageCustomerDetailsToolStripMenuItem";
            this.manageCustomerDetailsToolStripMenuItem.Size = new System.Drawing.Size(198, 24);
            this.manageCustomerDetailsToolStripMenuItem.Text = "Manage Customer Details ";
            this.manageCustomerDetailsToolStripMenuItem.Click += new System.EventHandler(this.manageCustomerDetailsToolStripMenuItem_Click);
            // 
            // manageOrdersToolStripMenuItem
            // 
            this.manageOrdersToolStripMenuItem.Name = "manageOrdersToolStripMenuItem";
            this.manageOrdersToolStripMenuItem.Size = new System.Drawing.Size(129, 24);
            this.manageOrdersToolStripMenuItem.Text = "Manage Orders ";
            this.manageOrdersToolStripMenuItem.Click += new System.EventHandler(this.manageOrdersToolStripMenuItem_Click);
            // 
            // generateReportsToolStripMenuItem
            // 
            this.generateReportsToolStripMenuItem.Name = "generateReportsToolStripMenuItem";
            this.generateReportsToolStripMenuItem.Size = new System.Drawing.Size(142, 24);
            this.generateReportsToolStripMenuItem.Text = "Generate Reports ";
            this.generateReportsToolStripMenuItem.Click += new System.EventHandler(this.generateReportsToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(386, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(262, 25);
            this.label1.TabIndex = 25;
            this.label1.Text = "Manage Product Details ";
            // 
            // btnaddproduct
            // 
            this.btnaddproduct.BackColor = System.Drawing.Color.Transparent;
            this.btnaddproduct.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnaddproduct.Location = new System.Drawing.Point(12, 167);
            this.btnaddproduct.Name = "btnaddproduct";
            this.btnaddproduct.Size = new System.Drawing.Size(179, 51);
            this.btnaddproduct.TabIndex = 26;
            this.btnaddproduct.Text = "Add Products";
            this.btnaddproduct.UseVisualStyleBackColor = false;
            this.btnaddproduct.Click += new System.EventHandler(this.btnaddproduct_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.BackColor = System.Drawing.Color.Transparent;
            this.btnupdate.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdate.Location = new System.Drawing.Point(12, 273);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(192, 48);
            this.btnupdate.TabIndex = 27;
            this.btnupdate.Text = "Update Products";
            this.btnupdate.UseVisualStyleBackColor = false;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(279, 148);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(743, 226);
            this.dataGridView1.TabIndex = 29;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // pictureBoxMPD
            // 
            this.pictureBoxMPD.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBoxMPD.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBoxMPD.Location = new System.Drawing.Point(391, 385);
            this.pictureBoxMPD.Name = "pictureBoxMPD";
            this.pictureBoxMPD.Size = new System.Drawing.Size(595, 201);
            this.pictureBoxMPD.TabIndex = 30;
            this.pictureBoxMPD.TabStop = false;
            this.pictureBoxMPD.Click += new System.EventHandler(this.pictureBoxMPD_Click);
            // 
            // btnNextImage
            // 
            this.btnNextImage.BackColor = System.Drawing.Color.Transparent;
            this.btnNextImage.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNextImage.Location = new System.Drawing.Point(794, 592);
            this.btnNextImage.Name = "btnNextImage";
            this.btnNextImage.Size = new System.Drawing.Size(192, 48);
            this.btnNextImage.TabIndex = 31;
            this.btnNextImage.Text = "Next Image";
            this.btnNextImage.UseVisualStyleBackColor = false;
            this.btnNextImage.Click += new System.EventHandler(this.btnNextImage_Click);
            // 
            // btnPreviousImage
            // 
            this.btnPreviousImage.BackColor = System.Drawing.Color.Transparent;
            this.btnPreviousImage.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPreviousImage.Location = new System.Drawing.Point(391, 592);
            this.btnPreviousImage.Name = "btnPreviousImage";
            this.btnPreviousImage.Size = new System.Drawing.Size(192, 48);
            this.btnPreviousImage.TabIndex = 32;
            this.btnPreviousImage.Text = "Previous Image";
            this.btnPreviousImage.UseVisualStyleBackColor = false;
            this.btnPreviousImage.Click += new System.EventHandler(this.btnPreviousImage_Click);
            // 
            // btndelete
            // 
            this.btndelete.BackColor = System.Drawing.Color.Transparent;
            this.btndelete.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndelete.Location = new System.Drawing.Point(12, 385);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(192, 48);
            this.btndelete.TabIndex = 33;
            this.btndelete.Text = "Delete";
            this.btndelete.UseVisualStyleBackColor = false;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // btnbackmpd
            // 
            this.btnbackmpd.BackColor = System.Drawing.Color.Transparent;
            this.btnbackmpd.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnbackmpd.Location = new System.Drawing.Point(12, 592);
            this.btnbackmpd.Name = "btnbackmpd";
            this.btnbackmpd.Size = new System.Drawing.Size(192, 48);
            this.btnbackmpd.TabIndex = 34;
            this.btnbackmpd.Text = "Delete";
            this.btnbackmpd.UseVisualStyleBackColor = false;
            this.btnbackmpd.Click += new System.EventHandler(this.btnbackmpd_Click);
            // 
            // ManageProductDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1081, 647);
            this.Controls.Add(this.btnbackmpd);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.btnPreviousImage);
            this.Controls.Add(this.btnNextImage);
            this.Controls.Add(this.pictureBoxMPD);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.btnaddproduct);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menuStripMPD);
            this.MainMenuStrip = this.menuStripMPD;
            this.Name = "ManageProductDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.ManageProductDetails_Load);
            this.menuStripMPD.ResumeLayout(false);
            this.menuStripMPD.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMPD)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStripMPD;
        private System.Windows.Forms.ToolStripMenuItem dashboardToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem registerAdminToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageCustomerDetailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem manageOrdersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem generateReportsToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnaddproduct;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.PictureBox pictureBoxMPD;
        private System.Windows.Forms.Button btnNextImage;
        private System.Windows.Forms.Button btnPreviousImage;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnbackmpd;
    }
}