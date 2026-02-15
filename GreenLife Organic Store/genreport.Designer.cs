namespace GreenLife_Organic_Store
{
    partial class genreport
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
            this.label2 = new System.Windows.Forms.Label();
            this.labelorderhis = new System.Windows.Forms.Label();
            this.comboBoxhistoryexport = new System.Windows.Forms.ComboBox();
            this.btnviewreport = new System.Windows.Forms.Button();
            this.txtupdateorderstatus = new System.Windows.Forms.TextBox();
            this.dataGridViewhistory = new System.Windows.Forms.DataGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnhistoryexport = new System.Windows.Forms.Button();
            this.btnbackhistory = new System.Windows.Forms.Button();
            this.btnexportreport = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewhistory)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(372, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(408, 37);
            this.label2.TabIndex = 39;
            this.label2.Text = "    GreenLife Organic Store ";
            // 
            // labelorderhis
            // 
            this.labelorderhis.AutoSize = true;
            this.labelorderhis.BackColor = System.Drawing.Color.Transparent;
            this.labelorderhis.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelorderhis.Location = new System.Drawing.Point(467, 46);
            this.labelorderhis.Name = "labelorderhis";
            this.labelorderhis.Size = new System.Drawing.Size(234, 25);
            this.labelorderhis.TabIndex = 40;
            this.labelorderhis.Text = "Order History Export ";
            // 
            // comboBoxhistoryexport
            // 
            this.comboBoxhistoryexport.FormattingEnabled = true;
            this.comboBoxhistoryexport.Items.AddRange(new object[] {
            "Sales Report",
            "Stock Report",
            "Customer Order History"});
            this.comboBoxhistoryexport.Location = new System.Drawing.Point(12, 141);
            this.comboBoxhistoryexport.Name = "comboBoxhistoryexport";
            this.comboBoxhistoryexport.Size = new System.Drawing.Size(206, 24);
            this.comboBoxhistoryexport.TabIndex = 41;
            this.comboBoxhistoryexport.SelectedIndexChanged += new System.EventHandler(this.comboBoxhistoryexport_SelectedIndexChanged);
            // 
            // btnviewreport
            // 
            this.btnviewreport.BackColor = System.Drawing.Color.Transparent;
            this.btnviewreport.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnviewreport.Location = new System.Drawing.Point(472, 96);
            this.btnviewreport.Name = "btnviewreport";
            this.btnviewreport.Size = new System.Drawing.Size(101, 32);
            this.btnviewreport.TabIndex = 50;
            this.btnviewreport.Text = "Search";
            this.btnviewreport.UseVisualStyleBackColor = false;
            this.btnviewreport.Click += new System.EventHandler(this.btnviewreport_Click);
            // 
            // txtupdateorderstatus
            // 
            this.txtupdateorderstatus.Location = new System.Drawing.Point(593, 102);
            this.txtupdateorderstatus.Name = "txtupdateorderstatus";
            this.txtupdateorderstatus.Size = new System.Drawing.Size(493, 22);
            this.txtupdateorderstatus.TabIndex = 51;
            this.txtupdateorderstatus.TextChanged += new System.EventHandler(this.txtupdateorderstatus_TextChanged);
            // 
            // dataGridViewhistory
            // 
            this.dataGridViewhistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewhistory.Location = new System.Drawing.Point(74, 194);
            this.dataGridViewhistory.Name = "dataGridViewhistory";
            this.dataGridViewhistory.RowHeadersWidth = 51;
            this.dataGridViewhistory.RowTemplate.Height = 24;
            this.dataGridViewhistory.Size = new System.Drawing.Size(972, 220);
            this.dataGridViewhistory.TabIndex = 52;
            this.dataGridViewhistory.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewhistory_CellContentClick);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::GreenLife_Organic_Store.Properties.Resources.logo;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(-2, 1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(124, 110);
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // btnhistoryexport
            // 
            this.btnhistoryexport.BackColor = System.Drawing.Color.Transparent;
            this.btnhistoryexport.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnhistoryexport.Location = new System.Drawing.Point(495, 420);
            this.btnhistoryexport.Name = "btnhistoryexport";
            this.btnhistoryexport.Size = new System.Drawing.Size(106, 35);
            this.btnhistoryexport.TabIndex = 53;
            this.btnhistoryexport.Text = "View ";
            this.btnhistoryexport.UseVisualStyleBackColor = false;
            this.btnhistoryexport.Click += new System.EventHandler(this.btnhistoryexport_Click);
            // 
            // btnbackhistory
            // 
            this.btnbackhistory.BackColor = System.Drawing.Color.Transparent;
            this.btnbackhistory.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnbackhistory.Location = new System.Drawing.Point(945, 532);
            this.btnbackhistory.Name = "btnbackhistory";
            this.btnbackhistory.Size = new System.Drawing.Size(119, 47);
            this.btnbackhistory.TabIndex = 54;
            this.btnbackhistory.Text = "Back";
            this.btnbackhistory.UseVisualStyleBackColor = false;
            this.btnbackhistory.Click += new System.EventHandler(this.btnbackhistory_Click);
            // 
            // btnexportreport
            // 
            this.btnexportreport.BackColor = System.Drawing.Color.Transparent;
            this.btnexportreport.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnexportreport.Location = new System.Drawing.Point(950, 141);
            this.btnexportreport.Name = "btnexportreport";
            this.btnexportreport.Size = new System.Drawing.Size(114, 35);
            this.btnexportreport.TabIndex = 55;
            this.btnexportreport.Text = "Export";
            this.btnexportreport.UseVisualStyleBackColor = false;
            this.btnexportreport.Click += new System.EventHandler(this.btnexportreport_Click);
            // 
            // genreport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1098, 611);
            this.Controls.Add(this.btnexportreport);
            this.Controls.Add(this.btnbackhistory);
            this.Controls.Add(this.btnhistoryexport);
            this.Controls.Add(this.dataGridViewhistory);
            this.Controls.Add(this.txtupdateorderstatus);
            this.Controls.Add(this.btnviewreport);
            this.Controls.Add(this.comboBoxhistoryexport);
            this.Controls.Add(this.labelorderhis);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Name = "genreport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "genreport";
            this.Load += new System.EventHandler(this.genreport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewhistory)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelorderhis;
        private System.Windows.Forms.ComboBox comboBoxhistoryexport;
        private System.Windows.Forms.Button btnviewreport;
        private System.Windows.Forms.TextBox txtupdateorderstatus;
        private System.Windows.Forms.DataGridView dataGridViewhistory;
        private System.Windows.Forms.Button btnhistoryexport;
        private System.Windows.Forms.Button btnbackhistory;
        private System.Windows.Forms.Button btnexportreport;
    }
}