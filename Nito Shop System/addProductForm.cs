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
    public partial class addProductForm : Form
    {
        public addProductForm()
        {
            InitializeComponent();
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            Helper.Cancel(this);
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            decimal price;
            int quantity;
            string status, name, description, category, query;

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


            name = txtProductName.Text.Trim();
            description = txtDescription.Text.Trim();
            category = cmbCategory.Text;
            DataTable existing = dConnection.GetData("SELECT ProductID FROM Product WHERE ProductName = '" + name.Replace("'", "''") + "'");

            if (existing.Rows.Count > 0)
            {
                MessageBox.Show("This product already exists.");
                return;
            }

            query = "INSERT INTO Product (ProductName, Description, Category, Price, Quantity, Status) " +
                           "VALUES ('" + name + "', '" + description + "', '" + category + "', " + price + ", " + quantity + ", '" + status + "')";

            try
            {
                dConnection.Execute(query);
                MessageBox.Show("Product added.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void txtProductName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void quantityTxt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void priceTxt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && priceTxt.Text.Contains("."))
            {
                e.Handled = true;
            }
        }
    }
}
