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
    public partial class incomingForm : Form
    {
        public incomingForm()
        {
            InitializeComponent();
            this.FormClosing += Helper.ConfirmExit;
            dgvIncoming.AutoGenerateColumns = false; //The grid tells the grid not to generate columns automatically. Ga dupe abi dayon do columns kuno
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            Helper.toHomeScreen(this);
        }


        private void deleteBtn_Click(object sender, EventArgs e)
        {
            if (dgvIncoming.CurrentRow == null)
            {
                MessageBox.Show("Please select an order first.");
                return;
            }

            string id = dgvIncoming.CurrentRow.Cells["colOrderNo"].Value.ToString();
            string status = dgvIncoming.CurrentRow.Cells["colStatus"].Value.ToString();

            if (status == "Received")
            {
                MessageBox.Show("A received order can't be deleted, because its stock is already in Inventory.");
                return;
            }

            DialogResult answer = MessageBox.Show("Delete Order " + id + "?", "Confirm Delete", MessageBoxButtons.YesNo);

            if (answer == DialogResult.Yes)
            {
                try
                {
                    dConnection.Execute("DELETE FROM Purchase_Order_Items WHERE PurchaseOrderID = " + id);
                    dConnection.Execute("DELETE FROM Purchase_Orders WHERE PurchaseOrderID = " + id);
                    MessageBox.Show("Order deleted.");
                    LoadOrders();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

        }
        private void incomingForm_Load(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            string query = "SELECT Purchase_Orders.PurchaseOrderID, Artisan.ArtisanName, Purchase_Orders.OrderDate, Purchase_Orders.TotalQuantity, " +
                           "Purchase_Orders.ExpectedDate, Purchase_Orders.TotalAmount, Purchase_Orders.Status " +
                           "FROM Purchase_Orders " +
                           "JOIN Artisan ON Purchase_Orders.ArtisanID = Artisan.ArtisanID " +
                           "WHERE Purchase_Orders.Status = 'Pending'"; ;

            dgvIncoming.DataSource = dConnection.GetData(query);
        }

        private void showAllBtn_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void addOrderBtn_Click(object sender, EventArgs e)
        {
            addIncomingForm addForm = new addIncomingForm();
            addForm.ShowDialog();
            LoadOrders();
        }

        private void addArtisanBtn_Click(object sender, EventArgs e)
        {
            AddArtisan artisanForm = new AddArtisan();
            artisanForm.ShowDialog();
        }

        private void changeStatusBtn_Click(object sender, EventArgs e)
        {
            if (dgvIncoming.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select at least one order.");
                return;
            }

            if (cmbStatus.Text == "")
            {
                MessageBox.Show("Please choose a status.");
                return;
            }

            try
            {
                foreach (DataGridViewRow row in dgvIncoming.SelectedRows)
                {
                    string id = row.Cells["colOrderNo"].Value.ToString();
                    string oldStatus = row.Cells["colStatus"].Value.ToString();

                    if (oldStatus != "Received")
                    {
                        if (cmbStatus.Text == "Received")
                        {
                            AddStock(id);
                        }

                        dConnection.Execute("UPDATE Purchase_Orders SET Status = '" + cmbStatus.Text + "' WHERE PurchaseOrderID = " + id);
                    }
                }

                MessageBox.Show("Status updated.");
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void AddStock(string orderId)
        {
            DataTable items = dConnection.GetData("SELECT ProductID, Quantity FROM Purchase_Order_Items WHERE PurchaseOrderID = " + orderId);

            foreach (DataRow item in items.Rows)
            {
                string productId = item["ProductID"].ToString();
                string quantity = item["Quantity"].ToString();

                dConnection.Execute("UPDATE Product SET Quantity = Quantity + " + quantity + " WHERE ProductID = " + productId);
                dConnection.Execute("UPDATE Product SET Status = 'Low Stock' WHERE ProductID = " + productId + " AND Quantity <= 10");
                dConnection.Execute("UPDATE Product SET Status = 'In Stock' WHERE ProductID = " + productId + " AND Quantity > 10");
            }
        }

        private void showOrderDetailsBtn_Click(object sender, EventArgs e)
        {
            string id, artisan;
            DateTime orderDate, expectedDate;

            if (dgvIncoming.CurrentRow == null)
            {
                MessageBox.Show("Please select an order first.");
                return;
            }

            id = dgvIncoming.CurrentRow.Cells["colOrderNo"].Value.ToString();
            artisan = dgvIncoming.CurrentRow.Cells["colArtisan"].Value.ToString();
            orderDate = Convert.ToDateTime(dgvIncoming.CurrentRow.Cells["colOrderDate"].Value);
            expectedDate = Convert.ToDateTime(dgvIncoming.CurrentRow.Cells["colExpected"].Value);

            orderDetailsForm detailsForm = new orderDetailsForm(id, artisan, orderDate, expectedDate);
            detailsForm.ShowDialog();
        }
    }
}
