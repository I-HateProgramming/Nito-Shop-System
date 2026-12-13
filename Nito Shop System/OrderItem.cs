using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nito_Shop_System
{
    internal class OrderItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal Subtotal
        {
            get { return Quantity * UnitPrice; }
        }

        public void Save(int orderId)
        {
            try
            {
                string query = "INSERT INTO Purchase_Order_Items (PurchaseOrderID, ProductID, Quantity, UnitPrice) " +
                           "VALUES (" + orderId + ", " + ProductID + ", " + Quantity + ", " + UnitPrice + ")";

                dConnection.Execute(query);
            }
            catch (Exception ex)
            {
                throw new Exception("Error saving order item: " + ex.Message);
            }
            
        }

    }
}
