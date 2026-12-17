using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nito_Shop_System
{
    internal class PurchaseOrder
    {

        public int ArtisanID { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime ExpectedDate { get; set; }
        public List<OrderItem> Items = new List<OrderItem>();


        public decimal GetTotal()
        {
            decimal total = 0;

            foreach (OrderItem item in Items)
            {
                total = total + item.Subtotal;
            }

            return total;
        }

        public int GetTotalQuantity()
        {
            int total = 0;

            foreach (OrderItem item in Items)
            {
                total = total + item.Quantity;
            }

            return total;
        }


        public int Save()
        {
            try {     
            string query = "INSERT INTO Purchase_Orders (ArtisanID, OrderDate, ExpectedDate, TotalQuantity, TotalAmount, Status) " +
                           "VALUES (" + ArtisanID + ", '" + OrderDate.ToString("yyyy-MM-dd") + "', '" +
                           ExpectedDate.ToString("yyyy-MM-dd") + "', " + GetTotalQuantity() + ", " + GetTotal() + ", 'Pending')";
            
                dConnection.Execute(query);
            }
            catch (Exception ex)
            {
                throw new Exception("Error saving purchase order: " + ex.Message);
            }

            DataTable result = dConnection.GetData("SELECT MAX(PurchaseOrderID) FROM Purchase_Orders");
            int orderId = Convert.ToInt32(result.Rows[0][0]);

            foreach (OrderItem item in Items)
            {
                item.Save(orderId);
            }

            return orderId;
        }

        public void AddToExisting(int orderId)
        {
            foreach (OrderItem item in Items)
            {
                DataTable sameItem = dConnection.GetData("SELECT ItemID FROM Purchase_Order_Items WHERE PurchaseOrderID = " + orderId + " AND ProductID = " + item.ProductID);

                if (sameItem.Rows.Count > 0)
                {
                    dConnection.Execute("UPDATE Purchase_Order_Items SET Quantity = Quantity + " + item.Quantity + " WHERE ItemID = " + sameItem.Rows[0]["ItemID"]);
                }
                else
                {
                    item.Save(orderId);
                }
            }

            dConnection.Execute("UPDATE Purchase_Orders SET " +
                                "TotalQuantity = (SELECT SUM(Quantity) FROM Purchase_Order_Items WHERE PurchaseOrderID = " + orderId + "), " +
                                "TotalAmount = (SELECT SUM(Quantity * UnitPrice) FROM Purchase_Order_Items WHERE PurchaseOrderID = " + orderId + ") " +
                                "WHERE PurchaseOrderID = " + orderId);
        }


    }
}
