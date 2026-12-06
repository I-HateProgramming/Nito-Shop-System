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

            orderDateLbl.Text = DateTime.Today.ToString("dd/MM/yyyy");
            arrivalDateLbl.Text = DateTime.Today.AddDays(7).ToString("dd/MM/yyyy");
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CalculateTotal()
        {
            int quantity;
            decimal unitPrice;

            if (int.TryParse(quantityTxt.Text, out quantity) && decimal.TryParse(unitPriceTxt.Text, out unitPrice))
            {
                totalPriceLbl.Text = (quantity * unitPrice).ToString("N2");
            }
            else
            {
                totalPriceLbl.Text = "0.00";
            }
        }

        private void quantityTxt_TextChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void unitPriceTxt_TextChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            int quantity;
            decimal unitPrice;


            if (cmbArtisan.SelectedIndex == -1)
            {
                MessageBox.Show("Please choose an artisan.");
                return;
            }

            if (cmbProduct.SelectedIndex == -1)
            {
                MessageBox.Show("Please choose a product.");
                return;
            }
            
            if (!int.TryParse(quantityTxt.Text, out quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            if (!decimal.TryParse(unitPriceTxt.Text, out unitPrice) || unitPrice < 0)
            {
                MessageBox.Show("Please enter a valid unit price.");
                return;
            }

            decimal total = quantity * unitPrice;
            string orderDate = DateTime.Today.ToString("yyyy-MM-dd");
            string arrivalDate = DateTime.Today.AddDays(7).ToString("yyyy-MM-dd");

            string query = "INSERT INTO Incoming_Orders (ArtisanID, ProductID, OrderDate, ArrivalDate, Quantity, UnitPrice, TotalPrice, Status) " +
                   "VALUES (" + cmbArtisan.SelectedValue + ", " + cmbProduct.SelectedValue + ", '" + orderDate + "', '" + arrivalDate + "', " +
                   quantity + ", " + unitPrice + ", " + total + ", 'Pending')";

            try
            {
                dConnection.Execute(query);
                MessageBox.Show("Order added.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

    }
}
