using System;
using System.Windows.Forms;

namespace PointOfSale
{
    public partial class MainTabsForm : Form
    {
        public MainTabsForm()
        {
            InitializeComponent();
        }

        private void MainTabsForm_Load(object sender, EventArgs e)
        {
            // Ì„ﬂ‰ﬂ ≈÷«›… «· »ÊÌ»«  Ê«·‰Ê«›– Â‰« √Ê „‰ «·„’„„
            // „À«· ⁄·Ï ≈÷«›…  »ÊÌ» Ê› Õ ‰«›–… œ«Œ·Â:
            AddTab("«·—∆Ì”Ì…", new SalesForm());
            AddTab("«·„” Œœ„Ì‰", new UsersForm());
            AddTab("«·≈⁄œ«œ« ", new SettingsForm());
        }

        private void AddTab(string title, Form form)
        {
            var tabPage = new TabPage(title);
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            tabPage.Controls.Add(form);
            form.Show();
            tabControl1.TabPages.Add(tabPage);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Application.Exit();
        }
    }
}