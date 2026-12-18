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
            this.FormClosing += Helper.ConfirmExit;
            dgvInventory.AutoGenerateColumns = false; //The grid tells the grid not to generate columns automatically. Ga dupe abi dayon do columns kuno
            LoadProducts();
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            Helper.toHomeScreen(this);
        }

        private void LoadProducts()
        {
            string query = "SELECT * FROM Product WHERE 1 = 1";

            string search = txtSearch.Text.Trim();
            if (search != "" && search != "Search")
            {
                query += " AND ProductName LIKE '%" + search.Replace("'", "''") + "%'";
            }

            if (cmbCategory.Text != "" && cmbCategory.Text != "All Categories")
            {
                query += " AND Category = '" + cmbCategory.Text + "'";
            }

            if (cmbStockStatus.Text != "" && cmbStockStatus.Text != "All Stock Status")
            {
                query += " AND Status = '" + cmbStockStatus.Text + "'";
            }

            dgvInventory.DataSource = dConnection.GetData(query);
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void showAllBtn_Click(object sender, EventArgs e)
        {
            try
            {
                txtSearch.Text = "Search";
                cmbCategory.SelectedIndex = 0;
                cmbStockStatus.SelectedIndex = 0;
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
            LoadProducts();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            string id, name;
            if (dgvInventory.CurrentRow == null)
            {
                MessageBox.Show("Please select a product first.");
                return;
            }

            id = dgvInventory.CurrentRow.Cells["ProductId"].Value.ToString();
            name = dgvInventory.CurrentRow.Cells["ProductName"].Value.ToString();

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

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Search")
                txtSearch.Text = "";
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (txtSearch.Text.Trim() == "")
                txtSearch.Text = "Search";
        }

    }
}
