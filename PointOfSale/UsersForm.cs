using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace PointOfSale
{
    public partial class UsersForm : Form
    {
        public UsersForm()
        {
            InitializeComponent();
            dgvUsers.SelectionChanged += dgvUsers_SelectionChanged;
            LoadUsers();
        }

        private void LoadUsers()
        {
            string connStr = "Data Source=pos.db;";
            using (var conn = new SqliteConnection(connStr))
            {
                conn.Open();
                string query = "CREATE TABLE IF NOT EXISTS Users (Id INTEGER PRIMARY KEY AUTOINCREMENT, Username TEXT, Password TEXT, Permissions TEXT);";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.ExecuteNonQuery();
                }
                query = "SELECT Id, Username, Permissions FROM Users;";
                using (var cmd = new SqliteCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);
                    dgvUsers.DataSource = dt;
                }
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddUserForm())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
        }

        private void btnEditUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 1)
            {
                int id = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["Id"].Value);
                string username = dgvUsers.SelectedRows[0].Cells["Username"].Value.ToString();
                string permissions = dgvUsers.SelectedRows[0].Cells["Permissions"].Value.ToString();
                using (var editForm = new AddUserForm(id, username, permissions))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadUsers();
                    }
                }
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 1)
            {
                int id = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["Id"].Value);
                var result = MessageBox.Show("Â· √‰  „ √ﬂœ „‰ Õ–› «·„” Œœ„ø", " √ﬂÌœ «·Õ–›", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    string connStr = "Data Source=pos.db;";
                    using (var conn = new SqliteConnection(connStr))
                    {
                        conn.Open();
                        string query = "DELETE FROM Users WHERE Id=@id";
                        using (var cmd = new SqliteCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadUsers();
                }
            }
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 1)
            {
                string permissions = dgvUsers.SelectedRows[0].Cells["Permissions"].Value?.ToString() ?? "";
                lblPermissions.Text = "«·’·«ÕÌ« :\n" + FormatPermissions(permissions);
            }
            else
            {
                lblPermissions.Text = "«·’·«ÕÌ« :";
            }
        }

        private string FormatPermissions(string permissions)
        {
            if (string.IsNullOrWhiteSpace(permissions))
                return "·«  ÊÃœ ’·«ÕÌ« ";
            if (permissions == "admin")
                return "Ã„Ì⁄ «·’·«ÕÌ«  („œÌ— «·‰Ÿ«„)";
            return permissions.Replace(",", "\n");
        }
    }
}