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
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            Helper.ConfirmExit();
        }

        private void inboundBtn_Click(object sender, EventArgs e)
        {
            inBoundForm inbound = new inBoundForm();
            inbound.Show();
            this.Hide();
        }

        private void outboundBtn_Click(object sender, EventArgs e)
        {
            outBoundForm outbound = new outBoundForm();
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
