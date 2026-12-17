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
    public partial class AddArtisan : Form
    {
        public AddArtisan()
        {
            InitializeComponent();
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            // Do .Replace("'", "''"); hay agod indi mag error ang SQL query kung may apostrophe sa input
            // halimbawa sa artisan name or address: John's Workshop gina baylohan na ang apostrophe it daywa ka apostrophes para indi mag error ang SQL query.
            string name = artisanNameTxt.Text.Trim().Replace("'", "''");
            string address = artisanAddressTxt.Text.Trim().Replace("'", "''");
            string number = artisanNumberTxt.Text.Trim().Replace("'", "''");
            string email = artisanEmailTxt.Text.Trim().Replace("'", "''");

            if (name == "")
            {
                MessageBox.Show("Please enter the artisan name.");
                return;
            }

            if (address == "")
            {
                MessageBox.Show("Please enter the artisan's address.");
                return;
            }

            if (number == "")
            {
                MessageBox.Show("Please enter the artisan's number.");
                return;
            }

            if (email == "")
            {
                MessageBox.Show("Please enter the artisan's email.");
                return;
            }

            DataTable existing = dConnection.GetData("SELECT ArtisanID FROM Artisan WHERE ArtisanName = '" + name + "' " +
                                                     "AND ContactNumber = '" + number + "' " +
                                                     "AND Email = '" + email + "' " +
                                                     "AND Address = '" + address + "'");

            if (existing.Rows.Count > 0)
            {
                MessageBox.Show("This artisan already exists.");
                return;
            }

            string query = "INSERT INTO Artisan (ArtisanName, ContactNumber, Email, Address) " +
                           "VALUES ('" + name + "', '" + number + "', '" + email + "', '" + address + "')";

            try
            {
                dConnection.Execute(query);
                MessageBox.Show("Artisan added.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            Helper.Cancel(this);
        }

        private void artisanNameTxt_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void artisanNumberTxt_KeyPress(object sender, KeyPressEventArgs e)
        {
            int maxLength = 13;

            if (char.IsControl(e.KeyChar))
                return;

            if (artisanNumberTxt.Text.Length >= maxLength && artisanNumberTxt.SelectionLength == 0)
            {
                e.Handled = true;
                return;
            }

            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '+' && artisanNumberTxt.SelectionStart == 0 && !artisanNumberTxt.Text.Contains("+"))
                return;

            e.Handled = true;
        }
    }
}
