namespace Nito_Shop_System
{
    partial class salesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(salesForm));
            this.backBtn = new System.Windows.Forms.Button();
            this.headerLbl = new System.Windows.Forms.Label();
            this.fromLbl = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.toFrom = new System.Windows.Forms.DateTimePicker();
            this.toLbl = new System.Windows.Forms.Label();
            this.filterBtn = new System.Windows.Forms.Button();
            this.showAllBtn = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.totalSalesTextLbl = new System.Windows.Forms.Label();
            this.totalSalesLbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // backBtn
            // 
            this.backBtn.BackColor = System.Drawing.Color.Transparent;
            this.backBtn.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("backBtn.BackgroundImage")));
            this.backBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.backBtn.FlatAppearance.BorderSize = 0;
            this.backBtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.backBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Gray;
            this.backBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.backBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backBtn.Location = new System.Drawing.Point(12, 12);
            this.backBtn.Name = "backBtn";
            this.backBtn.Size = new System.Drawing.Size(66, 66);
            this.backBtn.TabIndex = 14;
            this.backBtn.UseVisualStyleBackColor = false;
            this.backBtn.Click += new System.EventHandler(this.backBtn_Click);
            // 
            // headerLbl
            // 
            this.headerLbl.AutoSize = true;
            this.headerLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.headerLbl.Location = new System.Drawing.Point(378, 32);
            this.headerLbl.Name = "headerLbl";
            this.headerLbl.Size = new System.Drawing.Size(294, 46);
            this.headerLbl.TabIndex = 15;
            this.headerLbl.Text = "Sales Records";
            // 
            // fromLbl
            // 
            this.fromLbl.AutoSize = true;
            this.fromLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fromLbl.Location = new System.Drawing.Point(12, 115);
            this.fromLbl.Name = "fromLbl";
            this.fromLbl.Size = new System.Drawing.Size(81, 29);
            this.fromLbl.TabIndex = 16;
            this.fromLbl.Text = "From:";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFrom.Location = new System.Drawing.Point(99, 115);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(401, 34);
            this.dtpFrom.TabIndex = 17;
            // 
            // toFrom
            // 
            this.toFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toFrom.Location = new System.Drawing.Point(584, 115);
            this.toFrom.Name = "toFrom";
            this.toFrom.Size = new System.Drawing.Size(401, 34);
            this.toFrom.TabIndex = 19;
            // 
            // toLbl
            // 
            this.toLbl.AutoSize = true;
            this.toLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toLbl.Location = new System.Drawing.Point(526, 115);
            this.toLbl.Name = "toLbl";
            this.toLbl.Size = new System.Drawing.Size(52, 29);
            this.toLbl.TabIndex = 18;
            this.toLbl.Text = "To:";
            // 
            // filterBtn
            // 
            this.filterBtn.BackColor = System.Drawing.Color.SaddleBrown;
            this.filterBtn.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.filterBtn.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.filterBtn.Location = new System.Drawing.Point(693, 164);
            this.filterBtn.Name = "filterBtn";
            this.filterBtn.Size = new System.Drawing.Size(143, 45);
            this.filterBtn.TabIndex = 20;
            this.filterBtn.Text = "Filter";
            this.filterBtn.UseVisualStyleBackColor = false;
            // 
            // showAllBtn
            // 
            this.showAllBtn.BackColor = System.Drawing.Color.SaddleBrown;
            this.showAllBtn.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.showAllBtn.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.showAllBtn.Location = new System.Drawing.Point(842, 164);
            this.showAllBtn.Name = "showAllBtn";
            this.showAllBtn.Size = new System.Drawing.Size(143, 45);
            this.showAllBtn.TabIndex = 21;
            this.showAllBtn.Text = "Show All";
            this.showAllBtn.UseVisualStyleBackColor = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(17, 226);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1033, 417);
            this.dataGridView1.TabIndex = 22;
            // 
            // totalSalesTextLbl
            // 
            this.totalSalesTextLbl.AutoSize = true;
            this.totalSalesTextLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalSalesTextLbl.Location = new System.Drawing.Point(12, 657);
            this.totalSalesTextLbl.Name = "totalSalesTextLbl";
            this.totalSalesTextLbl.Size = new System.Drawing.Size(153, 29);
            this.totalSalesTextLbl.TabIndex = 23;
            this.totalSalesTextLbl.Text = "Total Sales:";
            // 
            // totalSalesLbl
            // 
            this.totalSalesLbl.AutoSize = true;
            this.totalSalesLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalSalesLbl.Location = new System.Drawing.Point(171, 657);
            this.totalSalesLbl.Name = "totalSalesLbl";
            this.totalSalesLbl.Size = new System.Drawing.Size(85, 29);
            this.totalSalesLbl.TabIndex = 24;
            this.totalSalesLbl.Text = "₱ 0.00";
            // 
            // salesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Ivory;
            this.ClientSize = new System.Drawing.Size(1062, 728);
            this.Controls.Add(this.totalSalesLbl);
            this.Controls.Add(this.totalSalesTextLbl);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.showAllBtn);
            this.Controls.Add(this.filterBtn);
            this.Controls.Add(this.toFrom);
            this.Controls.Add(this.toLbl);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.fromLbl);
            this.Controls.Add(this.headerLbl);
            this.Controls.Add(this.backBtn);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "salesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sales";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button backBtn;
        private System.Windows.Forms.Label headerLbl;
        private System.Windows.Forms.Label fromLbl;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker toFrom;
        private System.Windows.Forms.Label toLbl;
        private System.Windows.Forms.Button filterBtn;
        private System.Windows.Forms.Button showAllBtn;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label totalSalesTextLbl;
        private System.Windows.Forms.Label totalSalesLbl;
    }
}