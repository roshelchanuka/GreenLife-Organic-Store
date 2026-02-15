namespace GreenLife_Organic_Store
{
    partial class viewrating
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(viewrating));
            this.labelviewR = new System.Windows.Forms.Label();
            this.labelviewrating = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridViewviewrating = new System.Windows.Forms.DataGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnbackratingsview = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewviewrating)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // labelviewR
            // 
            this.labelviewR.AutoSize = true;
            this.labelviewR.BackColor = System.Drawing.Color.Transparent;
            this.labelviewR.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelviewR.Location = new System.Drawing.Point(340, 9);
            this.labelviewR.Name = "labelviewR";
            this.labelviewR.Size = new System.Drawing.Size(408, 37);
            this.labelviewR.TabIndex = 39;
            this.labelviewR.Text = "    GreenLife Organic Store ";
            // 
            // labelviewrating
            // 
            this.labelviewrating.AutoSize = true;
            this.labelviewrating.BackColor = System.Drawing.Color.Transparent;
            this.labelviewrating.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelviewrating.Location = new System.Drawing.Point(457, 59);
            this.labelviewrating.Name = "labelviewrating";
            this.labelviewrating.Size = new System.Drawing.Size(133, 25);
            this.labelviewrating.TabIndex = 40;
            this.labelviewrating.Text = "View Rating";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(124, 134);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(943, 104);
            this.label1.TabIndex = 41;
            this.label1.Text = resources.GetString("label1.Text");
            // 
            // dataGridViewviewrating
            // 
            this.dataGridViewviewrating.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewviewrating.Location = new System.Drawing.Point(12, 253);
            this.dataGridViewviewrating.Name = "dataGridViewviewrating";
            this.dataGridViewviewrating.RowHeadersWidth = 51;
            this.dataGridViewviewrating.RowTemplate.Height = 24;
            this.dataGridViewviewrating.Size = new System.Drawing.Size(1065, 381);
            this.dataGridViewviewrating.TabIndex = 42;
            this.dataGridViewviewrating.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewviewrating_CellContentClick);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::GreenLife_Organic_Store.Properties.Resources.logo;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(2, -1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(124, 110);
            this.pictureBox1.TabIndex = 38;
            this.pictureBox1.TabStop = false;
            // 
            // btnbackratingsview
            // 
            this.btnbackratingsview.BackColor = System.Drawing.Color.Transparent;
            this.btnbackratingsview.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnbackratingsview.Location = new System.Drawing.Point(887, 686);
            this.btnbackratingsview.Name = "btnbackratingsview";
            this.btnbackratingsview.Size = new System.Drawing.Size(163, 41);
            this.btnbackratingsview.TabIndex = 57;
            this.btnbackratingsview.Text = "Back";
            this.btnbackratingsview.UseVisualStyleBackColor = false;
            this.btnbackratingsview.Click += new System.EventHandler(this.btnbackratingsview_Click);
            // 
            // viewrating
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1079, 739);
            this.Controls.Add(this.btnbackratingsview);
            this.Controls.Add(this.dataGridViewviewrating);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.labelviewrating);
            this.Controls.Add(this.labelviewR);
            this.Controls.Add(this.pictureBox1);
            this.Name = "viewrating";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "viewrating";
            this.Load += new System.EventHandler(this.viewrating_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewviewrating)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label labelviewR;
        private System.Windows.Forms.Label labelviewrating;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridViewviewrating;
        private System.Windows.Forms.Button btnbackratingsview;
    }
}