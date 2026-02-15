namespace GreenLife_Organic_Store
{
    partial class ratings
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ratings));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.richTextBoxratings = new System.Windows.Forms.RichTextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnaddrating = new System.Windows.Forms.Button();
            this.btnbackratings = new System.Windows.Forms.Button();
            this.linkLabelratings = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::GreenLife_Organic_Store.Properties.Resources.logo;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(0, -1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(124, 110);
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(321, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(408, 37);
            this.label2.TabIndex = 8;
            this.label2.Text = "    GreenLife Organic Store ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(371, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(307, 25);
            this.label1.TabIndex = 26;
            this.label1.Text = "Product Ratings and Reviews";
            // 
            // richTextBoxratings
            // 
            this.richTextBoxratings.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.richTextBoxratings.Location = new System.Drawing.Point(100, 272);
            this.richTextBoxratings.Name = "richTextBoxratings";
            this.richTextBoxratings.Size = new System.Drawing.Size(888, 283);
            this.richTextBoxratings.TabIndex = 27;
            this.richTextBoxratings.Text = "";
            this.richTextBoxratings.TextChanged += new System.EventHandler(this.richTextBoxratings_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(115, 147);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(943, 92);
            this.label3.TabIndex = 28;
            this.label3.Text = resources.GetString("label3.Text");
            // 
            // btnaddrating
            // 
            this.btnaddrating.BackColor = System.Drawing.Color.Transparent;
            this.btnaddrating.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnaddrating.Location = new System.Drawing.Point(413, 607);
            this.btnaddrating.Name = "btnaddrating";
            this.btnaddrating.Size = new System.Drawing.Size(219, 53);
            this.btnaddrating.TabIndex = 55;
            this.btnaddrating.Text = "Add your Rating";
            this.btnaddrating.UseVisualStyleBackColor = false;
            this.btnaddrating.Click += new System.EventHandler(this.btnaddrating_Click);
            // 
            // btnbackratings
            // 
            this.btnbackratings.BackColor = System.Drawing.Color.Transparent;
            this.btnbackratings.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnbackratings.Location = new System.Drawing.Point(874, 690);
            this.btnbackratings.Name = "btnbackratings";
            this.btnbackratings.Size = new System.Drawing.Size(163, 41);
            this.btnbackratings.TabIndex = 56;
            this.btnbackratings.Text = "Back";
            this.btnbackratings.UseVisualStyleBackColor = false;
            this.btnbackratings.Click += new System.EventHandler(this.btnbackratings_Click);
            // 
            // linkLabelratings
            // 
            this.linkLabelratings.AutoSize = true;
            this.linkLabelratings.BackColor = System.Drawing.Color.Transparent;
            this.linkLabelratings.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabelratings.Location = new System.Drawing.Point(453, 663);
            this.linkLabelratings.Name = "linkLabelratings";
            this.linkLabelratings.Size = new System.Drawing.Size(142, 25);
            this.linkLabelratings.TabIndex = 57;
            this.linkLabelratings.TabStop = true;
            this.linkLabelratings.Text = "View Ratings";
            this.linkLabelratings.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabelratings_LinkClicked);
            // 
            // ratings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1076, 743);
            this.Controls.Add(this.linkLabelratings);
            this.Controls.Add(this.btnbackratings);
            this.Controls.Add(this.btnaddrating);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.richTextBoxratings);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.DoubleBuffered = true;
            this.Name = "ratings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ratings";
            this.Load += new System.EventHandler(this.ratings_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RichTextBox richTextBoxratings;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnaddrating;
        private System.Windows.Forms.Button btnbackratings;
        private System.Windows.Forms.LinkLabel linkLabelratings;
    }
}