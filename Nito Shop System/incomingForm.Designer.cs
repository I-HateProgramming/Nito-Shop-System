namespace Nito_Shop_System
{
    partial class incomingForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(incomingForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.backBtn = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.addOrderBtn = new System.Windows.Forms.Button();
            this.addArtisanBtn = new System.Windows.Forms.Button();
            this.changeStatusBtn = new System.Windows.Forms.Button();
            this.showOrderDetailsBtn = new System.Windows.Forms.Button();
            this.showAllBtn = new System.Windows.Forms.Button();
            this.deleteBtn = new System.Windows.Forms.Button();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.dgvIncoming = new System.Windows.Forms.DataGridView();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colExpected = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colArtisan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIncoming)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Tan;
            this.panel1.Controls.Add(this.backBtn);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Location = new System.Drawing.Point(0, -2);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1609, 70);
            this.panel1.TabIndex = 60;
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
            this.backBtn.Location = new System.Drawing.Point(0, 2);
            this.backBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.backBtn.Name = "backBtn";
            this.backBtn.Size = new System.Drawing.Size(67, 68);
            this.backBtn.TabIndex = 19;
            this.backBtn.UseVisualStyleBackColor = false;
            this.backBtn.Click += new System.EventHandler(this.backBtn_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label9.Location = new System.Drawing.Point(75, 22);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(205, 29);
            this.label9.TabIndex = 18;
            this.label9.Text = "Incoming Orders";
            // 
            // addOrderBtn
            // 
            this.addOrderBtn.BackColor = System.Drawing.Color.SaddleBrown;
            this.addOrderBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addOrderBtn.ForeColor = System.Drawing.Color.Ivory;
            this.addOrderBtn.Location = new System.Drawing.Point(1006, 122);
            this.addOrderBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.addOrderBtn.Name = "addOrderBtn";
            this.addOrderBtn.Size = new System.Drawing.Size(196, 39);
            this.addOrderBtn.TabIndex = 61;
            this.addOrderBtn.Text = "Add Order";
            this.addOrderBtn.UseVisualStyleBackColor = false;
            this.addOrderBtn.Click += new System.EventHandler(this.addOrderBtn_Click);
            // 
            // addArtisanBtn
            // 
            this.addArtisanBtn.BackColor = System.Drawing.Color.SaddleBrown;
            this.addArtisanBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addArtisanBtn.ForeColor = System.Drawing.Color.Ivory;
            this.addArtisanBtn.Location = new System.Drawing.Point(791, 122);
            this.addArtisanBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.addArtisanBtn.Name = "addArtisanBtn";
            this.addArtisanBtn.Size = new System.Drawing.Size(196, 39);
            this.addArtisanBtn.TabIndex = 62;
            this.addArtisanBtn.Text = "Add Artisan";
            this.addArtisanBtn.UseVisualStyleBackColor = false;
            this.addArtisanBtn.Click += new System.EventHandler(this.addArtisanBtn_Click);
            // 
            // changeStatusBtn
            // 
            this.changeStatusBtn.BackColor = System.Drawing.Color.SaddleBrown;
            this.changeStatusBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.changeStatusBtn.ForeColor = System.Drawing.Color.Ivory;
            this.changeStatusBtn.Location = new System.Drawing.Point(248, 122);
            this.changeStatusBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.changeStatusBtn.Name = "changeStatusBtn";
            this.changeStatusBtn.Size = new System.Drawing.Size(220, 39);
            this.changeStatusBtn.TabIndex = 63;
            this.changeStatusBtn.Text = "Change Status";
            this.changeStatusBtn.UseVisualStyleBackColor = false;
            this.changeStatusBtn.Click += new System.EventHandler(this.changeStatusBtn_Click);
            // 
            // showOrderDetailsBtn
            // 
            this.showOrderDetailsBtn.BackColor = System.Drawing.Color.SaddleBrown;
            this.showOrderDetailsBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.showOrderDetailsBtn.ForeColor = System.Drawing.Color.Ivory;
            this.showOrderDetailsBtn.Location = new System.Drawing.Point(248, 593);
            this.showOrderDetailsBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.showOrderDetailsBtn.Name = "showOrderDetailsBtn";
            this.showOrderDetailsBtn.Size = new System.Drawing.Size(278, 39);
            this.showOrderDetailsBtn.TabIndex = 64;
            this.showOrderDetailsBtn.Text = "Show Order Details";
            this.showOrderDetailsBtn.UseVisualStyleBackColor = false;
            this.showOrderDetailsBtn.Click += new System.EventHandler(this.showOrderDetailsBtn_Click);
            // 
            // showAllBtn
            // 
            this.showAllBtn.BackColor = System.Drawing.Color.SaddleBrown;
            this.showAllBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.showAllBtn.ForeColor = System.Drawing.Color.Ivory;
            this.showAllBtn.Location = new System.Drawing.Point(23, 593);
            this.showAllBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.showAllBtn.Name = "showAllBtn";
            this.showAllBtn.Size = new System.Drawing.Size(213, 39);
            this.showAllBtn.TabIndex = 65;
            this.showAllBtn.Text = "Show All";
            this.showAllBtn.UseVisualStyleBackColor = false;
            this.showAllBtn.Click += new System.EventHandler(this.showAllBtn_Click);
            // 
            // deleteBtn
            // 
            this.deleteBtn.BackColor = System.Drawing.Color.SaddleBrown;
            this.deleteBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteBtn.ForeColor = System.Drawing.Color.Ivory;
            this.deleteBtn.Location = new System.Drawing.Point(538, 593);
            this.deleteBtn.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.deleteBtn.Name = "deleteBtn";
            this.deleteBtn.Size = new System.Drawing.Size(200, 39);
            this.deleteBtn.TabIndex = 67;
            this.deleteBtn.Text = "Delete Order";
            this.deleteBtn.UseVisualStyleBackColor = false;
            this.deleteBtn.Click += new System.EventHandler(this.deleteBtn_Click);
            // 
            // cmbStatus
            // 
            this.cmbStatus.BackColor = System.Drawing.Color.Linen;
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbStatus.ForeColor = System.Drawing.Color.SaddleBrown;
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "Pending",
            "Received",
            "Cancelled"});
            this.cmbStatus.Location = new System.Drawing.Point(23, 122);
            this.cmbStatus.Margin = new System.Windows.Forms.Padding(4);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(213, 38);
            this.cmbStatus.TabIndex = 68;
            // 
            // dgvIncoming
            // 
            this.dgvIncoming.AllowUserToAddRows = false;
            this.dgvIncoming.AllowUserToDeleteRows = false;
            this.dgvIncoming.AllowUserToResizeColumns = false;
            this.dgvIncoming.AllowUserToResizeRows = false;
            this.dgvIncoming.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvIncoming.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.dgvIncoming.BackgroundColor = System.Drawing.Color.OldLace;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Ivory;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvIncoming.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvIncoming.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIncoming.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colOrderNo,
            this.colArtisan,
            this.colOrderDate,
            this.colExpected,
            this.colQuantity,
            this.colAmount,
            this.colStatus});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.Tan;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvIncoming.DefaultCellStyle = dataGridViewCellStyle9;
            this.dgvIncoming.Location = new System.Drawing.Point(23, 179);
            this.dgvIncoming.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgvIncoming.Name = "dgvIncoming";
            this.dgvIncoming.ReadOnly = true;
            this.dgvIncoming.RowHeadersWidth = 51;
            this.dgvIncoming.RowTemplate.Height = 30;
            this.dgvIncoming.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvIncoming.Size = new System.Drawing.Size(1179, 389);
            this.dgvIncoming.TabIndex = 66;
            // 
            // colStatus
            // 
            this.colStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colStatus.DataPropertyName = "Status";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colStatus.DefaultCellStyle = dataGridViewCellStyle8;
            this.colStatus.FillWeight = 100.1776F;
            this.colStatus.HeaderText = "Status";
            this.colStatus.MinimumWidth = 6;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // colAmount
            // 
            this.colAmount.DataPropertyName = "TotalAmount";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.Format = "C2";
            dataGridViewCellStyle7.NullValue = "₱0.00";
            this.colAmount.DefaultCellStyle = dataGridViewCellStyle7;
            this.colAmount.FillWeight = 98.30702F;
            this.colAmount.HeaderText = "Amount";
            this.colAmount.MinimumWidth = 6;
            this.colAmount.Name = "colAmount";
            this.colAmount.ReadOnly = true;
            // 
            // colQuantity
            // 
            this.colQuantity.DataPropertyName = "TotalQuantity";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colQuantity.DefaultCellStyle = dataGridViewCellStyle6;
            this.colQuantity.FillWeight = 104.5558F;
            this.colQuantity.HeaderText = "Total Quantity";
            this.colQuantity.MinimumWidth = 6;
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.ReadOnly = true;
            // 
            // colExpected
            // 
            this.colExpected.DataPropertyName = "ExpectedDate";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle5.Format = "MMM dd, yyyy";
            dataGridViewCellStyle5.NullValue = null;
            this.colExpected.DefaultCellStyle = dataGridViewCellStyle5;
            this.colExpected.FillWeight = 92.6338F;
            this.colExpected.HeaderText = "Expected Arrival Date";
            this.colExpected.MinimumWidth = 6;
            this.colExpected.Name = "colExpected";
            this.colExpected.ReadOnly = true;
            // 
            // colOrderDate
            // 
            this.colOrderDate.DataPropertyName = "OrderDate";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.Format = "MMM dd, yyyy";
            dataGridViewCellStyle4.NullValue = null;
            this.colOrderDate.DefaultCellStyle = dataGridViewCellStyle4;
            this.colOrderDate.HeaderText = "Order Date";
            this.colOrderDate.MinimumWidth = 6;
            this.colOrderDate.Name = "colOrderDate";
            this.colOrderDate.ReadOnly = true;
            // 
            // colArtisan
            // 
            this.colArtisan.DataPropertyName = "ArtisanName";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colArtisan.DefaultCellStyle = dataGridViewCellStyle3;
            this.colArtisan.FillWeight = 105.1528F;
            this.colArtisan.HeaderText = "Artisan";
            this.colArtisan.MinimumWidth = 6;
            this.colArtisan.Name = "colArtisan";
            this.colArtisan.ReadOnly = true;
            // 
            // colOrderNo
            // 
            this.colOrderNo.DataPropertyName = "PurchaseOrderID";
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colOrderNo.DefaultCellStyle = dataGridViewCellStyle2;
            this.colOrderNo.FillWeight = 99.17308F;
            this.colOrderNo.HeaderText = "Product Order No.";
            this.colOrderNo.MinimumWidth = 6;
            this.colOrderNo.Name = "colOrderNo";
            this.colOrderNo.ReadOnly = true;
            // 
            // incomingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Ivory;
            this.ClientSize = new System.Drawing.Size(1255, 678);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.deleteBtn);
            this.Controls.Add(this.dgvIncoming);
            this.Controls.Add(this.showAllBtn);
            this.Controls.Add(this.showOrderDetailsBtn);
            this.Controls.Add(this.changeStatusBtn);
            this.Controls.Add(this.addArtisanBtn);
            this.Controls.Add(this.addOrderBtn);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.Name = "incomingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nito Warehouse Management System";
            this.Load += new System.EventHandler(this.incomingForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIncoming)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button backBtn;
        private System.Windows.Forms.Button addOrderBtn;
        private System.Windows.Forms.Button addArtisanBtn;
        private System.Windows.Forms.Button changeStatusBtn;
        private System.Windows.Forms.Button showOrderDetailsBtn;
        private System.Windows.Forms.Button showAllBtn;
        private System.Windows.Forms.Button deleteBtn;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.DataGridView dgvIncoming;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colArtisan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colExpected;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    }
}