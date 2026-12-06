using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nito_Shop_System
{
    public static class Helper
    {

        public static void ConfirmExit()
        {
            DialogResult result;
            result = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        public static void toLoginPage(Form currentForm)
        {
            LoginPage login = new LoginPage();
            login.Show();
            currentForm.Close();
        }

        public static void toHomeScreen(Form currentForm)
        {
            NitoHomeScreen homescreen = new NitoHomeScreen();
            homescreen.Show();
            currentForm.Close();
        }

        public static void Cancel(Form currentForm)
        {
            currentForm.Close();
        }

    }
}
