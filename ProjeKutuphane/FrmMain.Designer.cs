namespace ProjeKutuphane
{
    partial class FrmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            pnlLeft = new FlowLayoutPanel();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            lblMenu = new Label();
            btnMainPage = new Button();
            btnBookPage = new Button();
            btnCategoriPage = new Button();
            btnAuthor = new Button();
            btnUserPage = new Button();
            pnlFormContainer = new Panel();
            pnlTop = new FlowLayoutPanel();
            pnlTopLeft = new Panel();
            lblFormTitle = new Label();
            pnlTopRight = new Panel();
            btnExit = new Button();
            pnlLeft.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            pnlTop.SuspendLayout();
            pnlTopLeft.SuspendLayout();
            pnlTopRight.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.Controls.Add(panel1);
            pnlLeft.Controls.Add(panel2);
            pnlLeft.Controls.Add(btnMainPage);
            pnlLeft.Controls.Add(btnBookPage);
            pnlLeft.Controls.Add(btnCategoriPage);
            pnlLeft.Controls.Add(btnAuthor);
            pnlLeft.Controls.Add(btnUserPage);
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Margin = new Padding(0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(200, 760);
            pnlLeft.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Size = new Size(200, 166);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.None;
            pictureBox1.Image = Properties.Resources.login_logo;
            pictureBox1.Location = new Point(51, 34);
            pictureBox1.Margin = new Padding(0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 100);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(lblMenu);
            panel2.Location = new Point(0, 166);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(200, 60);
            panel2.TabIndex = 1;
            // 
            // lblMenu
            // 
            lblMenu.AutoSize = true;
            lblMenu.Font = new Font("Roboto", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblMenu.ForeColor = Color.WhiteSmoke;
            lblMenu.Location = new Point(59, 15);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(76, 28);
            lblMenu.TabIndex = 0;
            lblMenu.Text = "MENÜ";
            // 
            // btnMainPage
            // 
            btnMainPage.FlatAppearance.BorderSize = 0;
            btnMainPage.FlatStyle = FlatStyle.Flat;
            btnMainPage.Image = Properties.Resources.home_45px;
            btnMainPage.ImageAlign = ContentAlignment.MiddleLeft;
            btnMainPage.Location = new Point(0, 226);
            btnMainPage.Margin = new Padding(0);
            btnMainPage.Name = "btnMainPage";
            btnMainPage.Size = new Size(200, 56);
            btnMainPage.TabIndex = 2;
            btnMainPage.Text = "   Anasayfa";
            btnMainPage.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnMainPage.UseVisualStyleBackColor = true;
            btnMainPage.Click += btnMainPage_Click;
            // 
            // btnBookPage
            // 
            btnBookPage.FlatAppearance.BorderSize = 0;
            btnBookPage.FlatStyle = FlatStyle.Flat;
            btnBookPage.Image = Properties.Resources.bookShelf;
            btnBookPage.ImageAlign = ContentAlignment.MiddleLeft;
            btnBookPage.Location = new Point(0, 282);
            btnBookPage.Margin = new Padding(0);
            btnBookPage.Name = "btnBookPage";
            btnBookPage.Size = new Size(200, 56);
            btnBookPage.TabIndex = 0;
            btnBookPage.Text = "   Kitaplar";
            btnBookPage.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnBookPage.UseVisualStyleBackColor = true;
            btnBookPage.Click += btnListBooks_Click;
            // 
            // btnCategoriPage
            // 
            btnCategoriPage.FlatAppearance.BorderSize = 0;
            btnCategoriPage.FlatStyle = FlatStyle.Flat;
            btnCategoriPage.Image = Properties.Resources.categori2;
            btnCategoriPage.ImageAlign = ContentAlignment.MiddleLeft;
            btnCategoriPage.Location = new Point(0, 338);
            btnCategoriPage.Margin = new Padding(0);
            btnCategoriPage.Name = "btnCategoriPage";
            btnCategoriPage.Size = new Size(200, 56);
            btnCategoriPage.TabIndex = 0;
            btnCategoriPage.Text = "   Kategoriler";
            btnCategoriPage.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnCategoriPage.UseVisualStyleBackColor = true;
            btnCategoriPage.Click += btnCategoriList_Click;
            // 
            // btnAuthor
            // 
            btnAuthor.FlatAppearance.BorderSize = 0;
            btnAuthor.FlatStyle = FlatStyle.Flat;
            btnAuthor.Image = Properties.Resources.author;
            btnAuthor.ImageAlign = ContentAlignment.MiddleLeft;
            btnAuthor.Location = new Point(0, 394);
            btnAuthor.Margin = new Padding(0);
            btnAuthor.Name = "btnAuthor";
            btnAuthor.Size = new Size(200, 56);
            btnAuthor.TabIndex = 0;
            btnAuthor.Text = "   Yazarlar";
            btnAuthor.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAuthor.UseVisualStyleBackColor = true;
            btnAuthor.Click += btnAuthor_Click;
            // 
            // btnUserPage
            // 
            btnUserPage.FlatAppearance.BorderSize = 0;
            btnUserPage.FlatStyle = FlatStyle.Flat;
            btnUserPage.Image = Properties.Resources.userMenu;
            btnUserPage.ImageAlign = ContentAlignment.MiddleLeft;
            btnUserPage.Location = new Point(0, 450);
            btnUserPage.Margin = new Padding(0);
            btnUserPage.Name = "btnUserPage";
            btnUserPage.Size = new Size(200, 56);
            btnUserPage.TabIndex = 0;
            btnUserPage.Text = "   Kullanıcı İşlemleri";
            btnUserPage.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUserPage.UseVisualStyleBackColor = true;
            btnUserPage.Click += btnUserPage_Click;
            // 
            // pnlFormContainer
            // 
            pnlFormContainer.Location = new Point(200, 50);
            pnlFormContainer.Margin = new Padding(0);
            pnlFormContainer.Name = "pnlFormContainer";
            pnlFormContainer.Size = new Size(920, 710);
            pnlFormContainer.TabIndex = 2;
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(41, 37, 55);
            pnlTop.Controls.Add(pnlTopLeft);
            pnlTop.Controls.Add(pnlTopRight);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(200, 0);
            pnlTop.Margin = new Padding(0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(920, 50);
            pnlTop.TabIndex = 4;
            // 
            // pnlTopLeft
            // 
            pnlTopLeft.BackColor = Color.Transparent;
            pnlTopLeft.Controls.Add(lblFormTitle);
            pnlTopLeft.Location = new Point(0, 0);
            pnlTopLeft.Margin = new Padding(0);
            pnlTopLeft.Name = "pnlTopLeft";
            pnlTopLeft.Size = new Size(357, 50);
            pnlTopLeft.TabIndex = 2;
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Roboto Medium", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblFormTitle.Location = new Point(21, 16);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(215, 20);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "Sahaf Yönetim Programı";
            // 
            // pnlTopRight
            // 
            pnlTopRight.BackColor = Color.Transparent;
            pnlTopRight.Controls.Add(btnExit);
            pnlTopRight.Dock = DockStyle.Right;
            pnlTopRight.Location = new Point(357, 0);
            pnlTopRight.Margin = new Padding(0);
            pnlTopRight.Name = "pnlTopRight";
            pnlTopRight.Size = new Size(563, 50);
            pnlTopRight.TabIndex = 3;
            // 
            // btnExit
            // 
            btnExit.Dock = DockStyle.Right;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Image = Properties.Resources.close2;
            btnExit.Location = new Point(513, 0);
            btnExit.Margin = new Padding(0);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(50, 50);
            btnExit.TabIndex = 0;
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(41, 37, 55);
            ClientSize = new Size(1120, 760);
            Controls.Add(pnlTop);
            Controls.Add(pnlFormContainer);
            Controls.Add(pnlLeft);
            Font = new Font("Roboto", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            IsMdiContainer = true;
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sahaf Yönetim Programı";
            Load += FrmMain_Load;
            pnlLeft.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            pnlTop.ResumeLayout(false);
            pnlTopLeft.ResumeLayout(false);
            pnlTopLeft.PerformLayout();
            pnlTopRight.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private FlowLayoutPanel pnlLeft;
        private Panel pnlFormContainer;
        private FlowLayoutPanel pnlTop;
        private PictureBox pictureBox1;
        private Panel pnlTopLeft;
        private Label lblFormTitle;
        private Panel pnlTopRight;
        private Button btnExit;
        private Panel panel1;
        private Panel panel2;
        private Label lblMenu;
        private Button btnBookPage;
        private Button btnCategoriPage;
        private Button btnMainPage;
        private Button btnUserPage;
        private Button btnAuthor;
    }
}
