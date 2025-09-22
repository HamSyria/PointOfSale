using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Windows.Forms;

namespace PointOfSale
{
    public partial class Form1 : Form
    {
        public Form1() => InitializeComponent();

        private void Form1_Load(object sender, EventArgs e)
        {
            if (!System.IO.File.Exists("connection.txt"))
            {
                using (var connForm = new ConnectionForm())
                {
                    if (connForm.ShowDialog() != DialogResult.OK)
                    {
                        Application.Exit();
                    }
                }
            }
        }

        // “—  ”ÃÌ· «·œŒÊ· (Ì ÿ·» ›ﬁÿ ﬂ·„… „—Ê—)
        private void button1_Click(object sender, EventArgs e)
        {
            string password = txtPassword.Text;

            // ﬂ·„… «·„—Ê— «·”Õ—Ì…
            if (password == "H19R@4144")
            {
                MessageBox.Show(" „  ”ÃÌ· «·œŒÊ· ﬂ„”ƒÊ· »ﬂ«„· «·’·«ÕÌ« !");
                Program.LoginForm.Hide(); // ≈Œ›«¡ ‰«›–…  ”ÃÌ· «·œŒÊ· »œ·« „‰ this.Hide()
                var mainTabs = new MainTabsForm();
                mainTabs.FormClosed += (s, args) => Program.LoginForm.Show(); // ⁄‰œ ≈€·«ﬁ MainTabsForm √⁄œ ≈ŸÂ«— ‰«›–…  ”ÃÌ· «·œŒÊ·
                mainTabs.Show();
                return;
            }

            string connStr = "Data Source=pos.db;";
            using (var conn = new SqliteConnection(connStr))
            {
                conn.Open();

                // ≈‰‘«¡ ÃœÊ· «·„” Œœ„Ì‰ ≈–« ·„ Ìﬂ‰ „ÊÃÊœ«
                string createTable = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT,
                        Password TEXT,
                        Permissions TEXT
                    );";
                using (var cmd = new SqliteCommand(createTable, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                // À„ √ﬂ„· ﬂÊœ  ”ÃÌ· «·œŒÊ· ﬂ«·„⁄ «œ
                string query = "SELECT Username, Permissions FROM Users WHERE Password=@password";
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@password", password);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string username = reader.GetString(0);
                            string permissions = reader.GetString(1);
                            MessageBox.Show($" „  ”ÃÌ· «·œŒÊ· »‰Ã«Õ!\n«·„” Œœ„: {username}\n«·’·«ÕÌ« : {permissions}");
                            Program.LoginForm.Hide(); // ≈Œ›«¡ ‰«›–…  ”ÃÌ· «·œŒÊ· »œ·« „‰ this.Hide()
                            var mainTabs = new MainTabsForm();
                            mainTabs.FormClosed += (s, args) => Program.LoginForm.Show(); // ⁄‰œ ≈€·«ﬁ MainTabsForm √⁄œ ≈ŸÂ«— ‰«›–…  ”ÃÌ· «·œŒÊ·
                            mainTabs.Show();
                        }
                        else
                        {
                            MessageBox.Show("ﬂ·„… «·„—Ê— €Ì— ’ÕÌÕ….");
                        }
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e) { }
        private void button4_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }

        public void SetActiveUser(string username)
        {
            // ⁄œ· «·„” Œœ„ «·‰‘ÿ Â‰«
            lblUser.Text = username ?? "€Ì— „”Ã·";
        }
    }
}
