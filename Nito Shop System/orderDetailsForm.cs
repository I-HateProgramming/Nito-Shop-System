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
    public partial class orderDetailsForm : Form
    {
        string orderId, artisanName;
        DateTime orderDate,expectedDate;
        public orderDetailsForm(string id, string name, DateTime orderDay, DateTime expectedDay)
        {
            InitializeComponent();
            orderId = id;
            artisanName = name;
            orderDate = orderDay;
            expectedDate = expectedDay;
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void orderDetailsForm_Load(object sender, EventArgs e)
        {
            decimal total = 0;

            purchaseOrderResultLbl.Text = orderId;
            artisanResultLbl.Text = artisanName;
            orderDateLbl.Text = orderDate.ToString("MMM dd, yyyy");
            expectedDateLbl.Text = expectedDate.ToString("MMM dd, yyyy");

            string query = "SELECT Product.ProductName, Purchase_Order_Items.Quantity, Purchase_Order_Items.UnitPrice, " +
                           "Purchase_Order_Items.Quantity * Purchase_Order_Items.UnitPrice AS TotalPrice " +
                           "FROM Purchase_Order_Items " +
                           "JOIN Product ON Purchase_Order_Items.ProductID = Product.ProductID " +
                           "WHERE Purchase_Order_Items.PurchaseOrderID = " + orderId;

            DataTable items = dConnection.GetData(query);


            foreach (DataRow item in items.Rows)
            {
                dgvOrderDetails.Rows.Add(orderId, item["ProductName"], item["Quantity"], item["UnitPrice"], item["TotalPrice"]);
                total += Convert.ToDecimal(item["TotalPrice"]);
            }

            totalPriceToPayLbl.Text = total.ToString("N2");

        }

    }
}
