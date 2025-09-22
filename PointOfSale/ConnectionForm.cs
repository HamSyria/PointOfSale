using System;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace PointOfSale
{
    public partial class ConnectionForm : Form
    {
        public string? ConnectionString { get; private set; }

        public ConnectionForm()
        {
            InitializeComponent();
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            string connStr = $"Server={txtServer.Text};Database={txtDatabase.Text};User Id={txtUser.Text};Password={txtPassword.Text};TrustServerCertificate=True;";
            using (var conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    MessageBox.Show(" „ «·« ’«· »‰Ã«Õ!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("›‘· «·« ’«·: " + ex.Message);
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            ConnectionString = $"Server={txtServer.Text};Database={txtDatabase.Text};User Id={txtUser.Text};Password={txtPassword.Text};";
            System.IO.File.WriteAllText("connection.txt", ConnectionString);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCreateDb_Click(object sender, EventArgs e)
        {
            string server = txtServer.Text;
            string dbName = txtDatabase.Text;
            string user = txtUser.Text;
            string password = txtPassword.Text;

            string masterConnStr = $"Server={server};Database=master;User Id={user};Password={password};TrustServerCertificate=True;";
            string createDbQuery = $"CREATE DATABASE [{dbName}]";

            using (var conn = new SqlConnection(masterConnStr))
            {
                try
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(createDbQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show(" „ ≈‰‘«¡ ﬁ«⁄œ… «·»Ì«‰«  »‰Ã«Õ!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("›‘· ≈‰‘«¡ ﬁ«⁄œ… «·»Ì«‰« : " + ex.Message);
                }
            }
        }
    }
}