namespace ProjeKutuphane.Forms
{
    partial class FrmLogin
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
            pictureBox1 = new PictureBox();
            pnTop = new FlowLayoutPanel();
            btnExit = new Button();
            label1 = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            txtUserName = new TextBox();
            txtPassword = new TextBox();
            btnEnter = new Button();
            checkShowPassword = new CheckBox();
            btnClear = new Button();
            label2 = new Label();
            lblRegister = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnTop.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.login_logo;
            pictureBox1.Location = new Point(150, 88);
            pictureBox1.Margin = new Padding(0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 150);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pnTop
            // 
            pnTop.Controls.Add(btnExit);
            pnTop.Dock = DockStyle.Top;
            pnTop.FlowDirection = FlowDirection.RightToLeft;
            pnTop.Location = new Point(0, 0);
            pnTop.Name = "pnTop";
            pnTop.Size = new Size(450, 52);
            pnTop.TabIndex = 1;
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
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Roboto", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.WhiteSmoke;
            label1.Location = new Point(191, 284);
            label1.Name = "label1";
            label1.Size = new Size(68, 24);
            label1.TabIndex = 2;
            label1.Text = "LOGIN";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(128, 128, 255);
            panel1.Location = new Point(122, 374);
            panel1.Name = "panel1";
            panel1.Size = new Size(206, 2);
            panel1.TabIndex = 3;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(128, 128, 255);
            panel2.Location = new Point(122, 426);
            panel2.Name = "panel2";
            panel2.Size = new Size(206, 2);
            panel2.TabIndex = 3;
            // 
            // txtUserName
            // 
            txtUserName.BackColor = Color.FromArgb(18, 18, 30);
            txtUserName.BorderStyle = BorderStyle.None;
            txtUserName.Font = new Font("Roboto", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtUserName.ForeColor = Color.WhiteSmoke;
            txtUserName.Location = new Point(125, 345);
            txtUserName.Margin = new Padding(30);
            txtUserName.Name = "txtUserName";
            txtUserName.PlaceholderText = "Kullanıcı Adı";
            txtUserName.Size = new Size(200, 21);
            txtUserName.TabIndex = 4;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(18, 18, 30);
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Roboto", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtPassword.ForeColor = Color.WhiteSmoke;
            txtPassword.Location = new Point(128, 395);
            txtPassword.Margin = new Padding(30);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.PlaceholderText = "Şifre";
            txtPassword.Size = new Size(200, 21);
            txtPassword.TabIndex = 5;
            // 
            // btnEnter
            // 
            btnEnter.BackColor = Color.FromArgb(30, 34, 54);
            btnEnter.FlatAppearance.BorderSize = 0;
            btnEnter.FlatStyle = FlatStyle.Flat;
            btnEnter.Font = new Font("Roboto", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnEnter.ForeColor = Color.WhiteSmoke;
            btnEnter.Location = new Point(122, 527);
            btnEnter.Name = "btnEnter";
            btnEnter.Size = new Size(206, 39);
            btnEnter.TabIndex = 6;
            btnEnter.Text = "GİRİŞ";
            btnEnter.UseVisualStyleBackColor = false;
            btnEnter.Click += btnEnter_Click;
            // 
            // checkShowPassword
            // 
            checkShowPassword.AutoSize = true;
            checkShowPassword.FlatAppearance.BorderSize = 0;
            checkShowPassword.ForeColor = Color.Gainsboro;
            checkShowPassword.Location = new Point(204, 443);
            checkShowPassword.Name = "checkShowPassword";
            checkShowPassword.Size = new Size(132, 24);
            checkShowPassword.TabIndex = 7;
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
            btnClear.TabIndex = 7;
            btnClear.Text = "TEMİZLE";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label2.AutoSize = true;
            label2.ForeColor = Color.Silver;
            label2.Location = new Point(155, 659);
            label2.Name = "label2";
            label2.Size = new Size(138, 20);
            label2.TabIndex = 8;
            label2.Text = "Hesabın yok mu?";
            // 
            // lblRegister
            // 
            lblRegister.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            lblRegister.AutoSize = true;
            lblRegister.Font = new Font("Roboto Medium", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblRegister.ForeColor = Color.WhiteSmoke;
            lblRegister.Location = new Point(184, 695);
            lblRegister.Name = "lblRegister";
            lblRegister.Size = new Size(75, 20);
            lblRegister.TabIndex = 8;
            lblRegister.Text = "Kayıt Ol";
            lblRegister.Click += lblRegister_Click;
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 32);
            ClientSize = new Size(450, 760);
            Controls.Add(lblRegister);
            Controls.Add(label2);
            Controls.Add(checkShowPassword);
            Controls.Add(btnClear);
            Controls.Add(btnEnter);
            Controls.Add(txtPassword);
            Controls.Add(txtUserName);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(label1);
            Controls.Add(pnTop);
            Controls.Add(pictureBox1);
            Font = new Font("Roboto", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnTop.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private FlowLayoutPanel pnTop;
        private Button btnExit;
        private Label label1;
        private Panel panel1;
        private Panel panel2;
        private TextBox txtUserName;
        private TextBox txtPassword;
        private Button btnEnter;
        private CheckBox checkShowPassword;
        private Button btnClear;
        private Label label2;
        private Label lblRegister;
    }
}