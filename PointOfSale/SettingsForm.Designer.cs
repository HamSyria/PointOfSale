namespace PointOfSale
{
    partial class SettingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnGroups = new System.Windows.Forms.Button();
            this.btnCategories = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnNotes = new System.Windows.Forms.Button();
            this.btnAdvanced = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnGroups
            // 
            this.btnGroups.Location = new System.Drawing.Point(30, 30);
            this.btnGroups.Name = "btnGroups";
            this.btnGroups.Size = new System.Drawing.Size(200, 40);
            this.btnGroups.TabIndex = 0;
            this.btnGroups.Text = "«·„Ã„Ê⁄« ";
            this.btnGroups.UseVisualStyleBackColor = true;
            this.btnGroups.Click += new System.EventHandler(this.btnGroups_Click);
            // 
            // btnCategories
            // 
            this.btnCategories.Location = new System.Drawing.Point(30, 80);
            this.btnCategories.Name = "btnCategories";
            this.btnCategories.Size = new System.Drawing.Size(200, 40);
            this.btnCategories.TabIndex = 1;
            this.btnCategories.Text = "«·√ﬁ”«„";
            this.btnCategories.UseVisualStyleBackColor = true;
            this.btnCategories.Click += new System.EventHandler(this.btnCategories_Click);
            // 
            // btnProducts
            // 
            this.btnProducts.Location = new System.Drawing.Point(30, 130);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Size = new System.Drawing.Size(200, 40);
            this.btnProducts.TabIndex = 2;
            this.btnProducts.Text = "«·„‰ Ã« ";
            this.btnProducts.UseVisualStyleBackColor = true;
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);
            // 
            // btnNotes
            // 
            this.btnNotes.Location = new System.Drawing.Point(30, 180);
            this.btnNotes.Name = "btnNotes";
            this.btnNotes.Size = new System.Drawing.Size(200, 40);
            this.btnNotes.TabIndex = 3;
            this.btnNotes.Text = "«·„·«ÕŸ« ";
            this.btnNotes.UseVisualStyleBackColor = true;
            this.btnNotes.Click += new System.EventHandler(this.btnNotes_Click);
            // 
            // btnAdvanced
            // 
            this.btnAdvanced.Location = new System.Drawing.Point(30, 230);
            this.btnAdvanced.Name = "btnAdvanced";
            this.btnAdvanced.Size = new System.Drawing.Size(200, 40);
            this.btnAdvanced.TabIndex = 4;
            this.btnAdvanced.Text = "≈⁄œ«œ«  „ ﬁœ„…";
            this.btnAdvanced.UseVisualStyleBackColor = true;
            this.btnAdvanced.Click += new System.EventHandler(this.btnAdvanced_Click);
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 300);
            this.Controls.Add(this.btnAdvanced);
            this.Controls.Add(this.btnNotes);
            this.Controls.Add(this.btnProducts);
            this.Controls.Add(this.btnCategories);
            this.Controls.Add(this.btnGroups);
            this.Name = "SettingsForm";
            this.Text = "«·≈⁄œ«œ« ";
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button btnGroups;
        private System.Windows.Forms.Button btnCategories;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Button btnNotes;
        private System.Windows.Forms.Button btnAdvanced;
    }
}