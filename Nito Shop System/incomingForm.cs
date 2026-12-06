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
        string ordersQuery = "SELECT Incoming_Orders.IncomingOrderID, Artisan.ArtisanName, Product.ProductName, " +
                     "Incoming_Orders.OrderDate, Incoming_Orders.ArrivalDate, Incoming_Orders.UnitPrice, " +
                     "Incoming_Orders.Quantity, Incoming_Orders.TotalPrice, Incoming_Orders.Status " +
                     "FROM Incoming_Orders " +
                     "JOIN Artisan ON Incoming_Orders.ArtisanID = Artisan.ArtisanID " +
                     "JOIN Product ON Incoming_Orders.ProductID = Product.ProductID";
        public incomingForm()
        {
            InitializeComponent();
            dgvIncoming.AutoGenerateColumns = false; //The grid tells the grid not to generate columns automatically. Ga dupe abi dayon do columns kuno
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            Helper.toHomeScreen(this);
        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            addIncomingForm addForm = new addIncomingForm();
            addForm.ShowDialog();

            FillDropdowns();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            string id = dgvIncoming.CurrentRow.Cells["colOrderNo"].Value.ToString();
            string status = dgvIncoming.CurrentRow.Cells["colStatus"].Value.ToString();

            if (dgvIncoming.CurrentRow == null)
            {
                MessageBox.Show("Please select an order first.");
                return;
            }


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
                    dConnection.Execute("DELETE FROM Incoming_Orders WHERE IncomingOrderID = " + id);
                    MessageBox.Show("Order deleted.");
                    LoadOrders();
                    FillDropdowns(); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void incomingForm_Load(object sender, EventArgs e)
        {
            FillDropdowns();
        }

        private void FillDropdowns()
        {
            cmbOrderNo.DisplayMember = "IncomingOrderID";
            cmbOrderNo.DataSource = dConnection.GetData("SELECT IncomingOrderID FROM Incoming_Orders");
            cmbOrderNo.SelectedIndex = -1;

            cmbArtisan.DisplayMember = "ArtisanName";
            cmbArtisan.ValueMember = "ArtisanID";
            cmbArtisan.DataSource = dConnection.GetData("SELECT ArtisanID, ArtisanName FROM Artisan");
            cmbArtisan.SelectedIndex = -1;
        }

        private void LoadOrders()
        {
            dgvIncoming.DataSource = dConnection.GetData(ordersQuery);
        }

        private void showAllBtn_Click(object sender, EventArgs e)
        {
            try
            {
                cmbOrderNo.SelectedIndex = -1;
                cmbArtisan.SelectedIndex = -1;
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            cmbOrderNo.SelectedIndex = -1;
            cmbArtisan.SelectedIndex = -1;
        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            string query = ordersQuery + " WHERE 1 = 1";

            if (cmbOrderNo.SelectedIndex == -1 && cmbArtisan.SelectedIndex == -1)
            {
                MessageBox.Show("Please choose an order number or an artisan.");
                return;
            }

            if (cmbOrderNo.SelectedIndex != -1)
            {
                query += " AND Incoming_Orders.IncomingOrderID = " + cmbOrderNo.Text;
            }

            if (cmbArtisan.SelectedIndex != -1)
            {
                query += " AND Incoming_Orders.ArtisanID = " + cmbArtisan.SelectedValue;
            }

            try
            {
                DataTable result = dConnection.GetData(query);
                dgvIncoming.DataSource = result;

                if (result.Rows.Count == 0)
                {
                    MessageBox.Show("No orders found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void receivedBtn_Click(object sender, EventArgs e)
        {
            string id = dgvIncoming.CurrentRow.Cells["colOrderNo"].Value.ToString();
            string status = dgvIncoming.CurrentRow.Cells["colStatus"].Value.ToString();

            if (dgvIncoming.CurrentRow == null)
            {
                MessageBox.Show("Please select an order first.");
                return;
            }

            if (status == "Received")
            {
                MessageBox.Show("This order was already received.");
                return;
            }

            DialogResult answer = MessageBox.Show("Mark Order " + id + " as received?", "Confirm", MessageBoxButtons.YesNo);

            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DataTable order = dConnection.GetData("SELECT ProductID, Quantity FROM Incoming_Orders WHERE IncomingOrderID = " + id);
                string productId = order.Rows[0]["ProductID"].ToString();
                string quantity = order.Rows[0]["Quantity"].ToString();

                string today = DateTime.Today.ToString("yyyy-MM-dd");
                dConnection.Execute("UPDATE Incoming_Orders SET Status = 'Received', ArrivalDate = '" + today + "' WHERE IncomingOrderID = " + id);

                dConnection.Execute("UPDATE Product SET Quantity = Quantity + " + quantity + " WHERE ProductID = " + productId);

                dConnection.Execute("UPDATE Product SET Status = 'Low Stock' WHERE ProductID = " + productId + " AND Quantity <= 10");
                dConnection.Execute("UPDATE Product SET Status = 'In Stock' WHERE ProductID = " + productId + " AND Quantity > 10");

                MessageBox.Show("Order received. Stock updated.");
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }
    }
}
