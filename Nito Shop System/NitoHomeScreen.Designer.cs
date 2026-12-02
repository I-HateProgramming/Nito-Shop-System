namespace Nito_Shop_System
{
    partial class NitoHomeScreen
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
            this.homePageLbl = new System.Windows.Forms.Label();
            this.inboundBtn = new System.Windows.Forms.Button();
            this.outboundBtn = new System.Windows.Forms.Button();
            this.salesBtn = new System.Windows.Forms.Button();
            this.inventoryBtn = new System.Windows.Forms.Button();
            this.exitBtn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // homePageLbl
            // 
            this.homePageLbl.AutoSize = true;
            this.homePageLbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.homePageLbl.Location = new System.Drawing.Point(44, 21);
            this.homePageLbl.Name = "homePageLbl";
            this.homePageLbl.Size = new System.Drawing.Size(245, 36);
            this.homePageLbl.TabIndex = 1;
            this.homePageLbl.Text = "Nito Home Page";
            // 
            // inboundBtn
            // 
            this.inboundBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inboundBtn.Location = new System.Drawing.Point(12, 98);
            this.inboundBtn.Name = "inboundBtn";
            this.inboundBtn.Size = new System.Drawing.Size(150, 45);
            this.inboundBtn.TabIndex = 6;
            this.inboundBtn.Text = "Inbound";
            this.inboundBtn.UseVisualStyleBackColor = true;
            this.inboundBtn.Click += new System.EventHandler(this.inboundBtn_Click);
            // 
            // outboundBtn
            // 
            this.outboundBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.outboundBtn.Location = new System.Drawing.Point(175, 98);
            this.outboundBtn.Name = "outboundBtn";
            this.outboundBtn.Size = new System.Drawing.Size(150, 45);
            this.outboundBtn.TabIndex = 7;
            this.outboundBtn.Text = "Outbound";
            this.outboundBtn.UseVisualStyleBackColor = true;
            this.outboundBtn.Click += new System.EventHandler(this.outboundBtn_Click);
            // 
            // salesBtn
            // 
            this.salesBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.salesBtn.Location = new System.Drawing.Point(175, 170);
            this.salesBtn.Name = "salesBtn";
            this.salesBtn.Size = new System.Drawing.Size(150, 45);
            this.salesBtn.TabIndex = 9;
            this.salesBtn.Text = "Sales";
            this.salesBtn.UseVisualStyleBackColor = true;
            this.salesBtn.Click += new System.EventHandler(this.salesBtn_Click);
            // 
            // inventoryBtn
            // 
            this.inventoryBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inventoryBtn.Location = new System.Drawing.Point(12, 170);
            this.inventoryBtn.Name = "inventoryBtn";
            this.inventoryBtn.Size = new System.Drawing.Size(150, 45);
            this.inventoryBtn.TabIndex = 8;
            this.inventoryBtn.Text = "Inventory";
            this.inventoryBtn.UseVisualStyleBackColor = true;
            this.inventoryBtn.Click += new System.EventHandler(this.inventoryBtn_Click);
            // 
            // exitBtn
            // 
            this.exitBtn.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exitBtn.Location = new System.Drawing.Point(92, 242);
            this.exitBtn.Name = "exitBtn";
            this.exitBtn.Size = new System.Drawing.Size(139, 45);
            this.exitBtn.TabIndex = 10;
            this.exitBtn.Text = "Exit";
            this.exitBtn.UseVisualStyleBackColor = true;
            this.exitBtn.Click += new System.EventHandler(this.exitBtn_Click);
            // 
            // NitoHomeScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(343, 315);
            this.Controls.Add(this.exitBtn);
            this.Controls.Add(this.salesBtn);
            this.Controls.Add(this.inventoryBtn);
            this.Controls.Add(this.outboundBtn);
            this.Controls.Add(this.inboundBtn);
            this.Controls.Add(this.homePageLbl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "NitoHomeScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Warehouse Management";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label homePageLbl;
        private System.Windows.Forms.Button inboundBtn;
        private System.Windows.Forms.Button outboundBtn;
        private System.Windows.Forms.Button salesBtn;
        private System.Windows.Forms.Button inventoryBtn;
        private System.Windows.Forms.Button exitBtn;
    }
}