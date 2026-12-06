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
    public partial class inventoryForm : Form
    {
        public inventoryForm()
        {
            InitializeComponent();
            dgvInventory.AutoGenerateColumns = false; //The grid tells the grid not to generate columns automatically. Ga dupe abi dayon do columns kuno
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            Helper.toHomeScreen(this);
        }

        private void LoadProducts()
        {
            dgvInventory.DataSource = dConnection.GetData("SELECT * FROM Product");
        }

        private void showAllBtn_Click(object sender, EventArgs e)
        {
            try
            {
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void addProductBtn_Click(object sender, EventArgs e)
        {
            addProductForm addProductForm = new addProductForm();
            addProductForm.ShowDialog();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            string id = dgvInventory.CurrentRow.Cells["ProductId"].Value.ToString();
            string name = dgvInventory.CurrentRow.Cells["ProductName"].Value.ToString();

            if (dgvInventory.CurrentRow == null)
            {
                MessageBox.Show("Please select a product first.");
                return;
            }

            DialogResult answer = MessageBox.Show("Delete " + name + "?", "Confirm Delete", MessageBoxButtons.YesNo);

            if (answer == DialogResult.Yes)
            {
                try
                {
                    dConnection.Execute("DELETE FROM Product WHERE ProductID = " + id);
                    MessageBox.Show("Product deleted.");
                    LoadProducts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not delete this product. It may already be used in an order.\n\n" + ex.Message);
                }
            }
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            if (dgvInventory.CurrentRow == null)
            {
                MessageBox.Show("Please select a product first.");
                return;
            }

            updateProductForm editForm = new updateProductForm();
            editForm.productId = Convert.ToInt32(dgvInventory.CurrentRow.Cells["ProductId"].Value);
            editForm.ShowDialog();

            LoadProducts();
        }
    }
}
