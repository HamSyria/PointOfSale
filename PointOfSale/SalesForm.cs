using System.Windows.Forms;

namespace PointOfSale
{
    public partial class SalesForm : Form
    {
        public SalesForm()
        {
            InitializeComponent();
            button1.Text = " ”ÃÌ· «·Œ—ÊÃ";
            button2.Text = "‰«›–… «·ÿ·» („·¡ «·‘«‘…)";
            button3.Text = "‰«›–… «· Ê’Ì·";

            button1.Click += BtnLogin_Click;
            button2.Click += BtnOrderFullScreen_Click;
            button3.Click += BtnDelivery_Click;
        }

        // «·“— 1: ≈⁄«œ… › Õ ‰«›–…  ”ÃÌ· «·œŒÊ·
        private void BtnLogin_Click(object sender, System.EventArgs e)
        {
            Program.LoginForm.SetActiveUser(null); // √Ê «”„ «·„” Œœ„ «·ÃœÌœ
            Program.LoginForm.Show();
            this.Close();
        }

        // «·“— 2: › Õ ‰«›–… «·ÿ·» »Ê÷⁄ „·¡ «·‘«‘…
        private void BtnOrderFullScreen_Click(object sender, System.EventArgs e)
        {
            var orderForm = new OrderForm();
            orderForm.WindowState = FormWindowState.Maximized;
            orderForm.Show();
        }

        // «·“— 3: › Õ ‰«›–… «· Ê’Ì·
        private void BtnDelivery_Click(object sender, System.EventArgs e)
        {
            var deliveryForm = new DeliveryForm();
            deliveryForm.Show();
        }
    }
}