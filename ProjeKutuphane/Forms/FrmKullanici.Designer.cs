namespace ProjeKutuphane.Forms
{
    partial class FrmKullanici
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
            btnUpdate = new Button();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            txtPasswordConfirm = new TextBox();
            checkShowPassword = new CheckBox();
            txtOldPassword = new TextBox();
            SuspendLayout();
            // 
            // btnUpdate
            // 
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Image = Properties.Resources.edit2;
            btnUpdate.Location = new Point(446, 417);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(134, 42);
            btnUpdate.TabIndex = 45;
            btnUpdate.Text = "Güncelle";
            btnUpdate.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(54, 50, 74);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.ForeColor = Color.FromArgb(224, 224, 224);
            txtPassword.Location = new Point(341, 303);
            txtPassword.Margin = new Padding(0);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Yeni Şifre";
            txtPassword.Size = new Size(239, 28);
            txtPassword.TabIndex = 43;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(54, 50, 74);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Enabled = false;
            txtUsername.ForeColor = Color.FromArgb(224, 224, 224);
            txtUsername.Location = new Point(341, 222);
            txtUsername.Margin = new Padding(0);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Kullanıcı Adı";
            txtUsername.Size = new Size(239, 28);
            txtUsername.TabIndex = 44;
            // 
            // txtPasswordConfirm
            // 
            txtPasswordConfirm.BackColor = Color.FromArgb(54, 50, 74);
            txtPasswordConfirm.BorderStyle = BorderStyle.FixedSingle;
            txtPasswordConfirm.ForeColor = Color.FromArgb(224, 224, 224);
            txtPasswordConfirm.Location = new Point(341, 345);
            txtPasswordConfirm.Margin = new Padding(0);
            txtPasswordConfirm.Name = "txtPasswordConfirm";
            txtPasswordConfirm.PlaceholderText = "Yeni Şifre Tekrar";
            txtPasswordConfirm.Size = new Size(239, 28);
            txtPasswordConfirm.TabIndex = 43;
            // 
            // checkShowPassword
            // 
            checkShowPassword.AutoSize = true;
            checkShowPassword.FlatAppearance.BorderSize = 0;
            checkShowPassword.ForeColor = Color.Gainsboro;
            checkShowPassword.Location = new Point(454, 382);
            checkShowPassword.Name = "checkShowPassword";
            checkShowPassword.Size = new Size(132, 24);
            checkShowPassword.TabIndex = 46;
            checkShowPassword.Text = "Şifreyi göster";
            checkShowPassword.UseVisualStyleBackColor = true;
            checkShowPassword.CheckedChanged += checkShowPassword_CheckedChanged;
            // 
            // txtOldPassword
            // 
            txtOldPassword.BackColor = Color.FromArgb(54, 50, 74);
            txtOldPassword.BorderStyle = BorderStyle.FixedSingle;
            txtOldPassword.ForeColor = Color.FromArgb(224, 224, 224);
            txtOldPassword.Location = new Point(341, 262);
            txtOldPassword.Margin = new Padding(0);
            txtOldPassword.Name = "txtOldPassword";
            txtOldPassword.PlaceholderText = "Eski Şifre";
            txtOldPassword.Size = new Size(239, 28);
            txtOldPassword.TabIndex = 43;
            // 
            // FrmKullanici
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(54, 50, 74);
            ClientSize = new Size(920, 710);
            Controls.Add(checkShowPassword);
            Controls.Add(btnUpdate);
            Controls.Add(txtPasswordConfirm);
            Controls.Add(txtOldPassword);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Font = new Font("Roboto", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            ForeColor = Color.FromArgb(224, 224, 224);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmKullanici";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmAddUser";
            Load += FrmKullanici_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnUpdate;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private TextBox txtPasswordConfirm;
        private CheckBox checkShowPassword;
        private TextBox txtOldPassword;
    }
}