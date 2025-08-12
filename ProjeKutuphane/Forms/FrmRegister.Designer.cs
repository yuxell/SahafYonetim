namespace ProjeKutuphane.Forms
{
    partial class FrmRegister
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
            pnTop = new FlowLayoutPanel();
            btnExit = new Button();
            pictureBox1 = new PictureBox();
            lblBack = new Label();
            label2 = new Label();
            checkShowPassword = new CheckBox();
            btnClear = new Button();
            btnRegister = new Button();
            txtPassword = new TextBox();
            txtUserName = new TextBox();
            panel2 = new Panel();
            panel1 = new Panel();
            lblTitle = new Label();
            panel3 = new Panel();
            txtPasswordConfirm = new TextBox();
            pnTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pnTop
            // 
            pnTop.Controls.Add(btnExit);
            pnTop.Dock = DockStyle.Top;
            pnTop.FlowDirection = FlowDirection.RightToLeft;
            pnTop.Location = new Point(0, 0);
            pnTop.Name = "pnTop";
            pnTop.Size = new Size(450, 52);
            pnTop.TabIndex = 10;
            // 
            // btnExit
            // 
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Image = Properties.Resources.close2;
            btnExit.Location = new Point(400, 0);
            btnExit.Margin = new Padding(0);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(50, 50);
            btnExit.TabIndex = 1;
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.login_logo;
            pictureBox1.Location = new Point(150, 88);
            pictureBox1.Margin = new Padding(0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 150);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // lblBack
            // 
            lblBack.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            lblBack.AutoSize = true;
            lblBack.Font = new Font("Roboto Medium", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBack.ForeColor = Color.WhiteSmoke;
            lblBack.Location = new Point(182, 695);
            lblBack.Name = "lblBack";
            lblBack.Size = new Size(97, 20);
            lblBack.TabIndex = 19;
            lblBack.Text = "Girişe Dön";
            lblBack.Click += lblBack_Click;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label2.AutoSize = true;
            label2.ForeColor = Color.Silver;
            label2.Location = new Point(151, 659);
            label2.Name = "label2";
            label2.Size = new Size(154, 20);
            label2.TabIndex = 20;
            label2.Text = "Zaten hesabın mı var?";
            // 
            // checkShowPassword
            // 
            checkShowPassword.AutoSize = true;
            checkShowPassword.FlatAppearance.BorderSize = 0;
            checkShowPassword.ForeColor = Color.Gainsboro;
            checkShowPassword.Location = new Point(207, 485);
            checkShowPassword.Name = "checkShowPassword";
            checkShowPassword.Size = new Size(118, 24);
            checkShowPassword.TabIndex = 18;
            checkShowPassword.Text = "Şifreyi göster";
            checkShowPassword.UseVisualStyleBackColor = true;
            checkShowPassword.CheckedChanged += checkShowPassword_CheckedChanged;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(30, 34, 54);
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Roboto", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnClear.ForeColor = Color.WhiteSmoke;
            btnClear.Location = new Point(122, 586);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(206, 39);
            btnClear.TabIndex = 16;
            btnClear.Text = "TEMİZLE";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(30, 34, 54);
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Roboto", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnRegister.ForeColor = Color.WhiteSmoke;
            btnRegister.Location = new Point(122, 527);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(206, 39);
            btnRegister.TabIndex = 17;
            btnRegister.Text = "KAYIT OL";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(18, 18, 30);
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Roboto", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtPassword.ForeColor = Color.WhiteSmoke;
            txtPassword.Location = new Point(128, 383);
            txtPassword.Margin = new Padding(30);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.PlaceholderText = "Şifre";
            txtPassword.Size = new Size(200, 27);
            txtPassword.TabIndex = 15;
            // 
            // txtUserName
            // 
            txtUserName.BackColor = Color.FromArgb(18, 18, 30);
            txtUserName.BorderStyle = BorderStyle.None;
            txtUserName.Font = new Font("Roboto", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtUserName.ForeColor = Color.WhiteSmoke;
            txtUserName.Location = new Point(125, 333);
            txtUserName.Margin = new Padding(30);
            txtUserName.Multiline = true;
            txtUserName.Name = "txtUserName";
            txtUserName.PlaceholderText = "Kullanıcı Adı";
            txtUserName.Size = new Size(200, 27);
            txtUserName.TabIndex = 14;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(128, 128, 255);
            panel2.Location = new Point(122, 414);
            panel2.Name = "panel2";
            panel2.Size = new Size(206, 2);
            panel2.TabIndex = 12;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(128, 128, 255);
            panel1.Location = new Point(122, 362);
            panel1.Name = "panel1";
            panel1.Size = new Size(206, 2);
            panel1.TabIndex = 13;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Roboto", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTitle.ForeColor = Color.WhiteSmoke;
            lblTitle.Location = new Point(177, 284);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(94, 24);
            lblTitle.TabIndex = 11;
            lblTitle.Text = "KAYIT OL";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(128, 128, 255);
            panel3.Location = new Point(122, 465);
            panel3.Name = "panel3";
            panel3.Size = new Size(206, 2);
            panel3.TabIndex = 12;
            // 
            // txtPasswordConfirm
            // 
            txtPasswordConfirm.BackColor = Color.FromArgb(18, 18, 30);
            txtPasswordConfirm.BorderStyle = BorderStyle.None;
            txtPasswordConfirm.Font = new Font("Roboto", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtPasswordConfirm.ForeColor = Color.WhiteSmoke;
            txtPasswordConfirm.Location = new Point(128, 434);
            txtPasswordConfirm.Margin = new Padding(30);
            txtPasswordConfirm.Multiline = true;
            txtPasswordConfirm.Name = "txtPasswordConfirm";
            txtPasswordConfirm.PasswordChar = '●';
            txtPasswordConfirm.PlaceholderText = "Şifre Tekrar";
            txtPasswordConfirm.Size = new Size(200, 27);
            txtPasswordConfirm.TabIndex = 15;
            // 
            // FrmRegister
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 32);
            ClientSize = new Size(450, 760);
            Controls.Add(pnTop);
            Controls.Add(pictureBox1);
            Controls.Add(lblBack);
            Controls.Add(label2);
            Controls.Add(checkShowPassword);
            Controls.Add(btnClear);
            Controls.Add(btnRegister);
            Controls.Add(txtPasswordConfirm);
            Controls.Add(txtPassword);
            Controls.Add(panel3);
            Controls.Add(txtUserName);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmRegister";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmRegister";
            pnTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel pnTop;
        private Button btnExit;
        private PictureBox pictureBox1;
        private Label lblBack;
        private Label label2;
        private CheckBox checkShowPassword;
        private Button btnClear;
        private Button btnRegister;
        private TextBox txtPassword;
        private TextBox txtUserName;
        private Panel panel2;
        private Panel panel1;
        private Label lblTitle;
        private Panel panel3;
        private TextBox txtPasswordConfirm;
    }
}