namespace GreenLife_Organic_Store
{
    partial class cart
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.labelcartcus = new System.Windows.Forms.Label();
            this.dataGridViewcart = new System.Windows.Forms.DataGridView();
            this.btnremoveoredercustomer = new System.Windows.Forms.Button();
            this.btnbackcart = new System.Windows.Forms.Button();
            this.btntrackodercart = new System.Windows.Forms.Button();
            this.btnconform = new System.Windows.Forms.Button();
            this.pictureBoxcart = new System.Windows.Forms.PictureBox();
            this.btnPreviousImagecart = new System.Windows.Forms.Button();
            this.btnNextImagecart = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewcart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxcart)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::GreenLife_Organic_Store.Properties.Resources.logo;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(-1, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(124, 110);
            this.pictureBox1.TabIndex = 37;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(317, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(408, 37);
            this.label2.TabIndex = 38;
            this.label2.Text = "    GreenLife Organic Store ";
            // 
            // labelcartcus
            // 
            this.labelcartcus.AutoSize = true;
            this.labelcartcus.BackColor = System.Drawing.Color.Transparent;
            this.labelcartcus.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelcartcus.Location = new System.Drawing.Point(494, 62);
            this.labelcartcus.Name = "labelcartcus";
            this.labelcartcus.Size = new System.Drawing.Size(59, 25);
            this.labelcartcus.TabIndex = 39;
            this.labelcartcus.Text = "Cart";
            // 
            // dataGridViewcart
            // 
            this.dataGridViewcart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewcart.Location = new System.Drawing.Point(64, 148);
            this.dataGridViewcart.Name = "dataGridViewcart";
            this.dataGridViewcart.RowHeadersWidth = 51;
            this.dataGridViewcart.RowTemplate.Height = 24;
            this.dataGridViewcart.Size = new System.Drawing.Size(976, 209);
            this.dataGridViewcart.TabIndex = 40;
            this.dataGridViewcart.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewcart_CellContentClick);
            // 
            // btnremoveoredercustomer
            // 
            this.btnremoveoredercustomer.BackColor = System.Drawing.Color.Transparent;
            this.btnremoveoredercustomer.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnremoveoredercustomer.Location = new System.Drawing.Point(921, 385);
            this.btnremoveoredercustomer.Name = "btnremoveoredercustomer";
            this.btnremoveoredercustomer.Size = new System.Drawing.Size(153, 40);
            this.btnremoveoredercustomer.TabIndex = 55;
            this.btnremoveoredercustomer.Text = "Remove Order";
            this.btnremoveoredercustomer.UseVisualStyleBackColor = false;
            this.btnremoveoredercustomer.Click += new System.EventHandler(this.btnremoveoredercustomer_Click);
            // 
            // btnbackcart
            // 
            this.btnbackcart.BackColor = System.Drawing.Color.Transparent;
            this.btnbackcart.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnbackcart.Location = new System.Drawing.Point(940, 616);
            this.btnbackcart.Name = "btnbackcart";
            this.btnbackcart.Size = new System.Drawing.Size(160, 51);
            this.btnbackcart.TabIndex = 58;
            this.btnbackcart.Text = "Back";
            this.btnbackcart.UseVisualStyleBackColor = false;
            this.btnbackcart.Click += new System.EventHandler(this.btnbackcart_Click);
            // 
            // btntrackodercart
            // 
            this.btntrackodercart.BackColor = System.Drawing.Color.Transparent;
            this.btntrackodercart.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btntrackodercart.Location = new System.Drawing.Point(900, 27);
            this.btntrackodercart.Name = "btntrackodercart";
            this.btntrackodercart.Size = new System.Drawing.Size(153, 60);
            this.btntrackodercart.TabIndex = 59;
            this.btntrackodercart.Text = "Track My Order";
            this.btntrackodercart.UseVisualStyleBackColor = false;
            this.btntrackodercart.Click += new System.EventHandler(this.btntrackodercart_Click);
            // 
            // btnconform
            // 
            this.btnconform.BackColor = System.Drawing.Color.Transparent;
            this.btnconform.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnconform.Location = new System.Drawing.Point(549, 385);
            this.btnconform.Name = "btnconform";
            this.btnconform.Size = new System.Drawing.Size(153, 40);
            this.btnconform.TabIndex = 60;
            this.btnconform.Text = "Conform Order";
            this.btnconform.UseVisualStyleBackColor = false;
            this.btnconform.Click += new System.EventHandler(this.btnconform_Click);
            // 
            // pictureBoxcart
            // 
            this.pictureBoxcart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBoxcart.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pictureBoxcart.Location = new System.Drawing.Point(40, 385);
            this.pictureBoxcart.Name = "pictureBoxcart";
            this.pictureBoxcart.Size = new System.Drawing.Size(330, 273);
            this.pictureBoxcart.TabIndex = 61;
            this.pictureBoxcart.TabStop = false;
            this.pictureBoxcart.Click += new System.EventHandler(this.pictureBoxcart_Click);
            // 
            // btnPreviousImagecart
            // 
            this.btnPreviousImagecart.BackColor = System.Drawing.Color.Transparent;
            this.btnPreviousImagecart.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPreviousImagecart.Location = new System.Drawing.Point(402, 478);
            this.btnPreviousImagecart.Name = "btnPreviousImagecart";
            this.btnPreviousImagecart.Size = new System.Drawing.Size(151, 41);
            this.btnPreviousImagecart.TabIndex = 62;
            this.btnPreviousImagecart.Text = "Previous Image";
            this.btnPreviousImagecart.UseVisualStyleBackColor = false;
            this.btnPreviousImagecart.Click += new System.EventHandler(this.btnPreviousImagecart_Click);
            // 
            // btnNextImagecart
            // 
            this.btnNextImagecart.BackColor = System.Drawing.Color.Transparent;
            this.btnNextImagecart.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNextImagecart.Location = new System.Drawing.Point(393, 559);
            this.btnNextImagecart.Name = "btnNextImagecart";
            this.btnNextImagecart.Size = new System.Drawing.Size(160, 33);
            this.btnNextImagecart.TabIndex = 63;
            this.btnNextImagecart.Text = "Next Image";
            this.btnNextImagecart.UseVisualStyleBackColor = false;
            this.btnNextImagecart.Click += new System.EventHandler(this.btnNextImagecart_Click);
            // 
            // cart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1112, 679);
            this.Controls.Add(this.btnNextImagecart);
            this.Controls.Add(this.btnPreviousImagecart);
            this.Controls.Add(this.pictureBoxcart);
            this.Controls.Add(this.btnconform);
            this.Controls.Add(this.btntrackodercart);
            this.Controls.Add(this.btnbackcart);
            this.Controls.Add(this.btnremoveoredercustomer);
            this.Controls.Add(this.dataGridViewcart);
            this.Controls.Add(this.labelcartcus);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Name = "cart";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "cart";
            this.Load += new System.EventHandler(this.cart_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewcart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxcart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelcartcus;
        private System.Windows.Forms.DataGridView dataGridViewcart;
        private System.Windows.Forms.Button btnremoveoredercustomer;
        private System.Windows.Forms.Button btnbackcart;
        private System.Windows.Forms.Button btntrackodercart;
        private System.Windows.Forms.Button btnconform;
        private System.Windows.Forms.PictureBox pictureBoxcart;
        private System.Windows.Forms.Button btnPreviousImagecart;
        private System.Windows.Forms.Button btnNextImagecart;
    }
}