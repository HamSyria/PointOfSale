using System.Windows.Forms;

namespace PointOfSale
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
        }

        private void btnGroups_Click(object sender, EventArgs e)
        {
            new GroupsForm().ShowDialog();
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            new CategoriesForm().ShowDialog();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            new ProductsForm().ShowDialog();
        }

        private void btnNotes_Click(object sender, EventArgs e)
        {
            new NotesForm().ShowDialog();
        }

        private void btnAdvanced_Click(object sender, EventArgs e)
        {
            new AdvancedSettingsForm().ShowDialog();
        }
    }
}