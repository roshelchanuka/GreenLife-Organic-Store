namespace GreenLife_Organic_Store
{
    partial class Admindashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Admindashboard));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridViewadmindash = new System.Windows.Forms.DataGridView();
            this.btnmanagePD = new System.Windows.Forms.Button();
            this.btnmanageCD = new System.Windows.Forms.Button();
            this.btnManageO = new System.Windows.Forms.Button();
            this.btngenerateR = new System.Windows.Forms.Button();
            this.btnadminregister = new System.Windows.Forms.Button();
            this.btnadminlogout = new System.Windows.Forms.Button();
            this.btnviewstocks = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewadmindash)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::GreenLife_Organic_Store.Properties.Resources.logo;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(3, 1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(124, 110);
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(341, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(408, 37);
            this.label2.TabIndex = 6;
            this.label2.Text = "    GreenLife Organic Store ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(484, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(195, 25);
            this.label1.TabIndex = 24;
            this.label1.Text = "Admin Dashboard";
            // 
            // dataGridViewadmindash
            // 
            this.dataGridViewadmindash.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewadmindash.Location = new System.Drawing.Point(324, 220);
            this.dataGridViewadmindash.Name = "dataGridViewadmindash";
            this.dataGridViewadmindash.RowHeadersWidth = 51;
            this.dataGridViewadmindash.RowTemplate.Height = 24;
            this.dataGridViewadmindash.Size = new System.Drawing.Size(728, 368);
            this.dataGridViewadmindash.TabIndex = 25;
            this.dataGridViewadmindash.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewadmindash_CellContentClick);
            // 
            // btnmanagePD
            // 
            this.btnmanagePD.BackColor = System.Drawing.Color.Black;
            this.btnmanagePD.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmanagePD.ForeColor = System.Drawing.Color.Transparent;
            this.btnmanagePD.Location = new System.Drawing.Point(12, 126);
            this.btnmanagePD.Name = "btnmanagePD";
            this.btnmanagePD.Size = new System.Drawing.Size(269, 49);
            this.btnmanagePD.TabIndex = 27;
            this.btnmanagePD.Text = "Manage Product Details ";
            this.btnmanagePD.UseVisualStyleBackColor = false;
            this.btnmanagePD.Click += new System.EventHandler(this.btnmanagePD_Click);
            // 
            // btnmanageCD
            // 
            this.btnmanageCD.BackColor = System.Drawing.Color.Black;
            this.btnmanageCD.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmanageCD.ForeColor = System.Drawing.Color.Transparent;
            this.btnmanageCD.Location = new System.Drawing.Point(12, 202);
            this.btnmanageCD.Name = "btnmanageCD";
            this.btnmanageCD.Size = new System.Drawing.Size(269, 49);
            this.btnmanageCD.TabIndex = 28;
            this.btnmanageCD.Text = "Manage Customer Details ";
            this.btnmanageCD.UseVisualStyleBackColor = false;
            this.btnmanageCD.Click += new System.EventHandler(this.btnmanageCD_Click);
            // 
            // btnManageO
            // 
            this.btnManageO.BackColor = System.Drawing.Color.Black;
            this.btnManageO.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageO.ForeColor = System.Drawing.Color.Transparent;
            this.btnManageO.Location = new System.Drawing.Point(12, 279);
            this.btnManageO.Name = "btnManageO";
            this.btnManageO.Size = new System.Drawing.Size(269, 49);
            this.btnManageO.TabIndex = 29;
            this.btnManageO.Text = "Manage Orders ";
            this.btnManageO.UseVisualStyleBackColor = false;
            this.btnManageO.Click += new System.EventHandler(this.btnManageO_Click);
            // 
            // btngenerateR
            // 
            this.btngenerateR.BackColor = System.Drawing.Color.Black;
            this.btngenerateR.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btngenerateR.ForeColor = System.Drawing.Color.Transparent;
            this.btngenerateR.Location = new System.Drawing.Point(12, 372);
            this.btngenerateR.Name = "btngenerateR";
            this.btngenerateR.Size = new System.Drawing.Size(269, 49);
            this.btngenerateR.TabIndex = 30;
            this.btngenerateR.Text = "Generate Reports ";
            this.btngenerateR.UseVisualStyleBackColor = false;
            this.btngenerateR.Click += new System.EventHandler(this.btngenerateR_Click);
            // 
            // btnadminregister
            // 
            this.btnadminregister.BackColor = System.Drawing.Color.Black;
            this.btnadminregister.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnadminregister.ForeColor = System.Drawing.Color.Transparent;
            this.btnadminregister.Location = new System.Drawing.Point(12, 571);
            this.btnadminregister.Name = "btnadminregister";
            this.btnadminregister.Size = new System.Drawing.Size(269, 49);
            this.btnadminregister.TabIndex = 31;
            this.btnadminregister.Text = "Register Admin";
            this.btnadminregister.UseVisualStyleBackColor = false;
            this.btnadminregister.Click += new System.EventHandler(this.btnadminregister_Click);
            // 
            // btnadminlogout
            // 
            this.btnadminlogout.BackColor = System.Drawing.Color.Black;
            this.btnadminlogout.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnadminlogout.ForeColor = System.Drawing.Color.Transparent;
            this.btnadminlogout.Location = new System.Drawing.Point(700, 656);
            this.btnadminlogout.Name = "btnadminlogout";
            this.btnadminlogout.Size = new System.Drawing.Size(269, 49);
            this.btnadminlogout.TabIndex = 32;
            this.btnadminlogout.Text = "LOG OUT";
            this.btnadminlogout.UseVisualStyleBackColor = false;
            this.btnadminlogout.Click += new System.EventHandler(this.btnadminlogout_Click);
            // 
            // btnviewstocks
            // 
            this.btnviewstocks.BackColor = System.Drawing.Color.Black;
            this.btnviewstocks.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnviewstocks.ForeColor = System.Drawing.Color.Transparent;
            this.btnviewstocks.Location = new System.Drawing.Point(12, 456);
            this.btnviewstocks.Name = "btnviewstocks";
            this.btnviewstocks.Size = new System.Drawing.Size(269, 49);
            this.btnviewstocks.TabIndex = 33;
            this.btnviewstocks.Text = "View Stocks";
            this.btnviewstocks.UseVisualStyleBackColor = false;
            this.btnviewstocks.Click += new System.EventHandler(this.btnviewstocks_Click);
            // 
            // Admindashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1064, 743);
            this.Controls.Add(this.btnviewstocks);
            this.Controls.Add(this.btnadminlogout);
            this.Controls.Add(this.btnadminregister);
            this.Controls.Add(this.btngenerateR);
            this.Controls.Add(this.btnManageO);
            this.Controls.Add(this.btnmanageCD);
            this.Controls.Add(this.btnmanagePD);
            this.Controls.Add(this.dataGridViewadmindash);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Admindashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admindashboard";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewadmindash)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridViewadmindash;
        private System.Windows.Forms.Button btnmanagePD;
        private System.Windows.Forms.Button btnmanageCD;
        private System.Windows.Forms.Button btnManageO;
        private System.Windows.Forms.Button btngenerateR;
        private System.Windows.Forms.Button btnadminregister;
        private System.Windows.Forms.Button btnadminlogout;
        private System.Windows.Forms.Button btnviewstocks;
    }
}