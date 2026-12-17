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
        public static bool isChangingForm = false;
        public static void ConfirmExit(object sender, FormClosingEventArgs e)
        {
            if (isChangingForm)
            {
                return;
            }

            if (e.CloseReason != CloseReason.UserClosing)
            {
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
            {
                e.Cancel = true;
            }
        }

        public static void toLoginPage(Form currentForm)
        {
            LoginPage login = new LoginPage();
            login.Show();
            isChangingForm = true;
            currentForm.Close();
            isChangingForm = false;
        }

        public static void toHomeScreen(Form currentForm)
        {
            NitoHomeScreen homescreen = new NitoHomeScreen();
            homescreen.Show();
            isChangingForm = true;
            currentForm.Close();
            isChangingForm = false;
        }

        public static void Cancel(Form currentForm)
        {
            currentForm.Close();
        }

    }
}
