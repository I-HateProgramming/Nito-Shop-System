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
    public partial class outgoingForm : Form
    {
        public outgoingForm()
        {
            InitializeComponent();
            this.FormClosing += Helper.ConfirmExit;
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            Helper.toHomeScreen(this);
        }
    }
}
