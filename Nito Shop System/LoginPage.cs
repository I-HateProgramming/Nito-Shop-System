using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Nito_Shop_System
{
    public partial class LoginPage : Form
    {
        SqlConnection connection = new SqlConnection(dConnection.ConnectionString);
        public LoginPage()
        {
            InitializeComponent();
            txtPassword.UseSystemPasswordChar = true;
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            string user, pass;

            user = txtUserName.Text.Trim();
            pass = txtPassword.Text;

            if (user == "" || pass == "")
            {
                MessageBox.Show("Please enter your username and password.");
                txtUserName.Focus();
                return;
            }

            try
            {
                string query = "SELECT * FROM Login_Credentials WHERE Username = '" + user + "' AND UserPassword = '" + pass + "'";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                if (dataTable.Rows.Count > 0)
                {
                    MessageBox.Show("Login successful!");
                    NitoHomeScreen homeScreen = new NitoHomeScreen();
                    homeScreen.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtUserName.Clear();
                    txtPassword.Clear();
                    txtUserName.Focus();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("An error occurred while logging in: " + ex.Message);
            }

          }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            txtUserName.Clear();
            txtPassword.Clear();
            txtUserName.Focus();
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            Helper.ConfirmExit();
        }

    }
}
