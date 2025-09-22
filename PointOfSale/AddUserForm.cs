using System;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace PointOfSale
{
    public partial class AddUserForm : Form
    {
        private int? userId = null;

        public AddUserForm()
        {
            InitializeComponent();
        }

        // ·· ⁄œÌ·
        public AddUserForm(int id, string username, string permissions) : this()
        {
            userId = id;
            txtUsername.Text = username;
            SetPermissions(permissions);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string permissions = GetPermissions();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Ì—ÃÏ ≈œŒ«· «”„ «·„” Œœ„ Êﬂ·„… «·„—Ê—.");
                return;
            }

            string connStr = "Data Source=pos.db;";
            using (var conn = new SqliteConnection(connStr))
            {
                conn.Open();
                string query;
                if (userId == null)
                {
                    query = "INSERT INTO Users (Username, Password, Permissions) VALUES (@username, @password, @permissions)";
                }
                else
                {
                    query = "UPDATE Users SET Username=@username, Password=@password, Permissions=@permissions WHERE Id=@id";
                }
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@permissions", permissions);
                    if (userId != null)
                        cmd.Parameters.AddWithValue("@id", userId);
                    cmd.ExecuteNonQuery();
                }
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private string GetPermissions()
        {
            if (chkAdmin.Checked)
                return "admin";
            string perms = "";
            if (chkSettings.Checked) perms += "settings,";
            if (chkSales.Checked) perms += "sales,";
            if (chkUsers.Checked) perms += "users,";
            if (perms.EndsWith(",")) perms = perms.Substring(0, perms.Length - 1);
            return perms;
        }

        private void SetPermissions(string permissions)
        {
            if (permissions == "admin")
            {
                chkAdmin.Checked = true;
                chkSettings.Checked = false;
                chkSales.Checked = false;
                chkUsers.Checked = false;
                return;
            }
            chkAdmin.Checked = false;
            chkSettings.Checked = permissions.Contains("settings");
            chkSales.Checked = permissions.Contains("sales");
            chkUsers.Checked = permissions.Contains("users");
        }

        private void chkAdmin_CheckedChanged(object sender, EventArgs e)
        {
            bool isAdmin = chkAdmin.Checked;
            chkSettings.Enabled = !isAdmin;
            chkSales.Enabled = !isAdmin;
            chkUsers.Enabled = !isAdmin;
        }
    }
}