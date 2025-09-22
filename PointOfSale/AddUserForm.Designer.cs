namespace PointOfSale
{
    partial class AddUserForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.GroupBox groupBoxPermissions;
        private System.Windows.Forms.CheckBox chkAdmin;
        private System.Windows.Forms.CheckBox chkSettings;
        private System.Windows.Forms.CheckBox chkSales;
        private System.Windows.Forms.CheckBox chkUsers;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.groupBoxPermissions = new System.Windows.Forms.GroupBox();
            this.chkAdmin = new System.Windows.Forms.CheckBox();
            this.chkSettings = new System.Windows.Forms.CheckBox();
            this.chkSales = new System.Windows.Forms.CheckBox();
            this.chkUsers = new System.Windows.Forms.CheckBox();
            this.groupBoxPermissions.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.Text = "«”„ «·„” Œœ„:";
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(130, 20);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(220, 23);
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(20, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.Text = "ﬂ·„… «·„—Ê—:";
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(130, 60);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(220, 23);
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // groupBoxPermissions
            // 
            this.groupBoxPermissions.Controls.Add(this.chkAdmin);
            this.groupBoxPermissions.Controls.Add(this.chkSettings);
            this.groupBoxPermissions.Controls.Add(this.chkSales);
            this.groupBoxPermissions.Controls.Add(this.chkUsers);
            this.groupBoxPermissions.Location = new System.Drawing.Point(20, 100);
            this.groupBoxPermissions.Name = "groupBoxPermissions";
            this.groupBoxPermissions.Size = new System.Drawing.Size(330, 110);
            this.groupBoxPermissions.TabIndex = 3;
            this.groupBoxPermissions.TabStop = false;
            this.groupBoxPermissions.Text = "«·’·«ÕÌ« ";
            // 
            // chkAdmin
            // 
            this.chkAdmin.Location = new System.Drawing.Point(10, 20);
            this.chkAdmin.Name = "chkAdmin";
            this.chkAdmin.Size = new System.Drawing.Size(150, 24);
            this.chkAdmin.Text = "Ã„Ì⁄ «·’·«ÕÌ«  („œÌ—)";
            this.chkAdmin.CheckedChanged += new System.EventHandler(this.chkAdmin_CheckedChanged);
            // 
            // chkSettings
            // 
            this.chkSettings.Location = new System.Drawing.Point(170, 20);
            this.chkSettings.Name = "chkSettings";
            this.chkSettings.Size = new System.Drawing.Size(120, 24);
            this.chkSettings.Text = "«·≈⁄œ«œ« ";
            // 
            // chkSales
            // 
            this.chkSales.Location = new System.Drawing.Point(10, 60);
            this.chkSales.Name = "chkSales";
            this.chkSales.Size = new System.Drawing.Size(120, 24);
            this.chkSales.Text = "«·„»Ì⁄« ";
            // 
            // chkUsers
            // 
            this.chkUsers.Location = new System.Drawing.Point(170, 60);
            this.chkUsers.Name = "chkUsers";
            this.chkUsers.Size = new System.Drawing.Size(120, 24);
            this.chkUsers.Text = "«·„” Œœ„Ì‰";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(130, 230);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 35);
            this.btnSave.Text = "Õ›Ÿ";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // AddUserForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(380, 290);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.groupBoxPermissions);
            this.Controls.Add(this.btnSave);
            this.Name = "AddUserForm";
            this.Text = "≈÷«›…/ ⁄œÌ· „” Œœ„";
            this.groupBoxPermissions.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}