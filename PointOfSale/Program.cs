using System;
using System.Windows.Forms;

namespace PointOfSale
{
    static class Program
    {
        public static Form1 LoginForm; // „ €Ì— ⁄«„ ·Ê«ÃÂ…  ”ÃÌ· «·œŒÊ·

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            LoginForm = new Form1();
            Application.Run(LoginForm);
        }
    }
}