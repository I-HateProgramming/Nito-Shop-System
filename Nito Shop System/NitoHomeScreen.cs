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
    public partial class NitoHomeScreen : Form
    {
        public NitoHomeScreen()
        {
            InitializeComponent();
            this.FormClosing += Helper.ConfirmExit;
        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            Helper.toLoginPage(this);
        }

        private void incomingBtn_Click(object sender, EventArgs e)
        {
            incomingForm inbound = new incomingForm();
            inbound.Show();
            this.Hide();
        }

        private void outgoingBtn_Click(object sender, EventArgs e)
        {
            outgoingForm outbound = new outgoingForm();
            outbound.Show();
            this.Hide();
        }

        private void inventoryBtn_Click(object sender, EventArgs e)
        {
            inventoryForm inventory = new inventoryForm();
            inventory.Show();
            this.Hide();
        }

        private void salesBtn_Click(object sender, EventArgs e)
        {
            salesForm sales = new salesForm();
            sales.Show();
            this.Hide();
        }
    }
}
