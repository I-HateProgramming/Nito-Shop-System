using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nito_Shop_System
{
    public partial class updateProductForm : Form
    {
        public int productId;
        public updateProductForm()
        {
            InitializeComponent();
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            decimal price;
            int quantity;
            string status, query, name;

            if (txtProductName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter the product name.");
                return;
            }

            if (cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Please choose a category.");
                return;
            }

            if (!decimal.TryParse(priceTxt.Text, out price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price.");
                return;
            }


            if (!int.TryParse(quantityTxt.Text, out quantity) || quantity < 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }


            if (quantity == 0)
                status = "Out of Stock";
            else if (quantity <= 10)
                status = "Low Stock";
            else
                status = "In Stock";

            query = "UPDATE Product SET ProductName = '" + txtProductName.Text.Trim() +
                   "', Description = '" + txtDescription.Text.Trim() +
                   "', Category = '" + cmbCategory.Text +
                   "', Price = " + price +
                   ", Quantity = " + quantity +
                   ", Status = '" + status +
                   "' WHERE ProductID = " + productId;

            name = txtProductName.Text.Trim().Replace("'", "''");
            DataTable existing = dConnection.GetData("SELECT ProductID FROM Product WHERE ProductName = '" + name + "' AND ProductID <> " + productId);

            if (existing.Rows.Count > 0)
            {
                MessageBox.Show("Another product already has this name.");
                return;
            }

            try
            {
                dConnection.Execute(query);
                MessageBox.Show("Product updated.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void updateProductForm_Load(object sender, EventArgs e)
        {
            DataTable product = dConnection.GetData("SELECT * FROM Product WHERE ProductID = " + productId);
            DataRow row = product.Rows[0];

            txtProductName.Text = row["ProductName"].ToString();
            txtDescription.Text = row["Description"].ToString();
            cmbCategory.SelectedItem = row["Category"].ToString();
            priceTxt.Text = row["Price"].ToString();
            quantityTxt.Text = row["Quantity"].ToString();
        }
    }
}
