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
    public partial class addIncomingForm: Form
    {
        PurchaseOrder order = new PurchaseOrder();
        bool loading = true;
        public addIncomingForm()
        {
            InitializeComponent();
        }

        private void addIncomingForm_Load(object sender, EventArgs e)
        {
            cmbArtisan.DisplayMember = "ArtisanName";
            cmbArtisan.ValueMember = "ArtisanID";
            cmbArtisan.DataSource = dConnection.GetData("SELECT ArtisanID, ArtisanName FROM Artisan");
            cmbArtisan.SelectedIndex = -1;

            cmbProduct.DisplayMember = "ProductName";
            cmbProduct.ValueMember = "ProductID";
            cmbProduct.DataSource = dConnection.GetData("SELECT ProductID, ProductName FROM Product");
            cmbProduct.SelectedIndex = -1;

            dgvItems.AutoGenerateColumns = false; //The grid tells the grid not to generate columns automatically. Ga dupe abi dayon do columns kuno
            orderDateDtp.Value = DateTime.Today;
            expectedDateDtp.Value = DateTime.Today.AddDays(7);

            loading = false;
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            if (cmbArtisan.SelectedIndex == -1)
            {
                MessageBox.Show("Please choose an artisan.");
                return;
            }

            if (order.Items.Count == 0)
            {
                MessageBox.Show("Please add at least one item to the order.");
                return;
            }

            if (expectedDateDtp.Value.Date < orderDateDtp.Value.Date)
            {
                MessageBox.Show("The expected arrival can't be earlier than the order date.");
                return;
            }

            order.ArtisanID = Convert.ToInt32(cmbArtisan.SelectedValue);
            order.OrderDate = orderDateDtp.Value;
            order.ExpectedDate = expectedDateDtp.Value;

            try
            {
                DataTable pending = dConnection.GetData("SELECT TOP 1 PurchaseOrderID FROM Purchase_Orders WHERE ArtisanID = " + order.ArtisanID + " AND Status = 'Pending' ORDER BY PurchaseOrderID DESC");

                if (pending.Rows.Count > 0)
                {
                    int oldId = Convert.ToInt32(pending.Rows[0]["PurchaseOrderID"]);

                    DialogResult answer = MessageBox.Show("This artisan already has a pending order (No. " + oldId + ").\n\nYes = add these items to that order\nNo = create a new order",
                                                          "Existing Order", MessageBoxButtons.YesNo);

                    if (answer == DialogResult.Yes)
                    {
                        order.AddToExisting(oldId);
                        MessageBox.Show("Items added to Purchase Order No. " + oldId);
                        this.Close();
                        return;
                    }
                }

                int orderId = order.Save();
                MessageBox.Show("Order added. Purchase Order No. " + orderId);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void removeItemBtn_Click(object sender, EventArgs e)
        {
            if (dgvItems.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select at least one item to remove.");
                return;
            }

            foreach (DataGridViewRow row in dgvItems.SelectedRows)
            {
                OrderItem item = (OrderItem)row.DataBoundItem;
                order.Items.Remove(item);
            }

            ShowItems();
        }

        private void addItemBtn_Click(object sender, EventArgs e)
        {
            int quantity;

            if (cmbProduct.SelectedIndex == -1 || !int.TryParse(quantityTxt.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Please choose a product and enter a valid quantity.");
                return;
            }

            int productId = Convert.ToInt32(cmbProduct.SelectedValue);

            foreach (OrderItem i in order.Items)
            {
                if (i.ProductID == productId)
                {
                    MessageBox.Show("This product is already in the list.");
                    return;
                }
            }

            // Make an OrderItem object and add it to the order
            OrderItem item = new OrderItem();
            item.ProductID = productId;
            item.ProductName = cmbProduct.Text;
            item.Quantity = quantity;
            item.UnitPrice = decimal.Parse(unitPriceTxt.Text);
            order.Items.Add(item);

            ShowItems();
            cmbProduct.SelectedIndex = -1;
        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            string productId;

            if (loading)
            {
                return;
            }

            if (cmbProduct.SelectedIndex == -1 || cmbProduct.SelectedValue == null)
            {
                quantityTxt.Clear();
                unitPriceTxt.Clear();
                totalPriceLbl.Text = "0.00";
                return;
            }

            if (cmbArtisan.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an artisan first.");
                cmbProduct.SelectedIndex = -1;
                return;
            }

            productId = cmbProduct.SelectedValue.ToString();
            DataTable result = dConnection.GetData("SELECT Price FROM Product WHERE ProductID = " + productId);

            unitPriceTxt.Text = result.Rows[0][0].ToString();
            quantityTxt.Text = "1";
            UpdateItemTotal();
        }

        private void quantityTxt_TextChanged(object sender, EventArgs e)
        {
            UpdateItemTotal();
        }

        private void UpdateItemTotal()
        {
            int quantity;
            decimal unitPrice;

            if (int.TryParse(quantityTxt.Text, out quantity) && decimal.TryParse(unitPriceTxt.Text, out unitPrice) && quantity > 0)
            {
                totalPriceLbl.Text = (quantity * unitPrice).ToString("N2");
            }
            else
            {
                totalPriceLbl.Text = "0.00";
            }
        }

        private void ShowItems()
        {
            dgvItems.DataSource = null;
            dgvItems.DataSource = order.Items;
            orderTotalLbl.Text = order.GetTotal().ToString("N2");

            if (order.Items.Count > 0)
            {
                cmbArtisan.Enabled = false;
            }
            else
            {
                cmbArtisan.Enabled = true;
            }

        }

        private void quantityTxt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void unitPriceTxt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }

            if (e.KeyChar == '.' && unitPriceTxt.Text.Contains("."))
            {
                e.Handled = true;
            }
        }
    }
}
