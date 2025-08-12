namespace ProjeKutuphane.Forms
{
    partial class FrmKitap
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
            pnlEditingArea = new Panel();
            lblOzet = new Label();
            lblYazar = new Label();
            txtYazar = new TextBox();
            txtKategori = new TextBox();
            txtFiyat = new TextBox();
            txtKitapID = new TextBox();
            txtKitapAdi = new TextBox();
            lblKategori = new Label();
            lblFiyat = new Label();
            txtOzet = new TextBox();
            lblKitapAdi = new Label();
            lblKitapID = new Label();
            btnEnPahali = new Button();
            pickitapKapagi = new PictureBox();
            cmbSearchKullanici = new ComboBox();
            cmbSearchYazar = new ComboBox();
            cmbSearchKategori = new ComboBox();
            txtSearch = new TextBox();
            btnRefresh = new Button();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAddBook = new Button();
            btnSearchKullanici = new Button();
            btnSearchYazar = new Button();
            btnSearchKategori = new Button();
            btnSearch = new Button();
            pnlDataShowArea = new Panel();
            dataGridView1 = new DataGridView();
            pnlEditingArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pickitapKapagi).BeginInit();
            pnlDataShowArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // pnlEditingArea
            // 
            pnlEditingArea.Controls.Add(lblOzet);
            pnlEditingArea.Controls.Add(lblYazar);
            pnlEditingArea.Controls.Add(txtYazar);
            pnlEditingArea.Controls.Add(txtKategori);
            pnlEditingArea.Controls.Add(txtFiyat);
            pnlEditingArea.Controls.Add(txtKitapID);
            pnlEditingArea.Controls.Add(txtKitapAdi);
            pnlEditingArea.Controls.Add(lblKategori);
            pnlEditingArea.Controls.Add(lblFiyat);
            pnlEditingArea.Controls.Add(txtOzet);
            pnlEditingArea.Controls.Add(lblKitapAdi);
            pnlEditingArea.Controls.Add(lblKitapID);
            pnlEditingArea.Controls.Add(btnEnPahali);
            pnlEditingArea.Controls.Add(pickitapKapagi);
            pnlEditingArea.Controls.Add(cmbSearchKullanici);
            pnlEditingArea.Controls.Add(cmbSearchYazar);
            pnlEditingArea.Controls.Add(cmbSearchKategori);
            pnlEditingArea.Controls.Add(txtSearch);
            pnlEditingArea.Controls.Add(btnRefresh);
            pnlEditingArea.Controls.Add(btnDelete);
            pnlEditingArea.Controls.Add(btnUpdate);
            pnlEditingArea.Controls.Add(btnAddBook);
            pnlEditingArea.Controls.Add(btnSearchKullanici);
            pnlEditingArea.Controls.Add(btnSearchYazar);
            pnlEditingArea.Controls.Add(btnSearchKategori);
            pnlEditingArea.Controls.Add(btnSearch);
            pnlEditingArea.Location = new Point(12, 20);
            pnlEditingArea.Name = "pnlEditingArea";
            pnlEditingArea.Size = new Size(902, 283);
            pnlEditingArea.TabIndex = 0;
            // 
            // lblOzet
            // 
            lblOzet.AutoSize = true;
            lblOzet.Location = new Point(206, 146);
            lblOzet.Name = "lblOzet";
            lblOzet.Size = new Size(44, 20);
            lblOzet.TabIndex = 9;
            lblOzet.Text = "Özet";
            // 
            // lblYazar
            // 
            lblYazar.AutoSize = true;
            lblYazar.Location = new Point(206, 118);
            lblYazar.Name = "lblYazar";
            lblYazar.Size = new Size(50, 20);
            lblYazar.TabIndex = 9;
            lblYazar.Text = "Yazar";
            // 
            // txtYazar
            // 
            txtYazar.BackColor = Color.FromArgb(54, 50, 74);
            txtYazar.BorderStyle = BorderStyle.None;
            txtYazar.ForeColor = Color.FromArgb(224, 224, 224);
            txtYazar.Location = new Point(308, 116);
            txtYazar.Margin = new Padding(0);
            txtYazar.Name = "txtYazar";
            txtYazar.PlaceholderText = "Yazar";
            txtYazar.Size = new Size(233, 21);
            txtYazar.TabIndex = 2;
            // 
            // txtKategori
            // 
            txtKategori.BackColor = Color.FromArgb(54, 50, 74);
            txtKategori.BorderStyle = BorderStyle.None;
            txtKategori.ForeColor = Color.FromArgb(224, 224, 224);
            txtKategori.Location = new Point(308, 88);
            txtKategori.Margin = new Padding(0);
            txtKategori.Name = "txtKategori";
            txtKategori.PlaceholderText = "Kategori";
            txtKategori.Size = new Size(233, 21);
            txtKategori.TabIndex = 2;
            // 
            // txtFiyat
            // 
            txtFiyat.BackColor = Color.FromArgb(54, 50, 74);
            txtFiyat.BorderStyle = BorderStyle.None;
            txtFiyat.ForeColor = Color.FromArgb(224, 224, 224);
            txtFiyat.Location = new Point(308, 60);
            txtFiyat.Margin = new Padding(0);
            txtFiyat.Name = "txtFiyat";
            txtFiyat.PlaceholderText = "Fiyat";
            txtFiyat.Size = new Size(233, 21);
            txtFiyat.TabIndex = 2;
            // 
            // txtKitapID
            // 
            txtKitapID.BackColor = Color.FromArgb(54, 50, 74);
            txtKitapID.BorderStyle = BorderStyle.None;
            txtKitapID.ForeColor = Color.FromArgb(224, 224, 224);
            txtKitapID.Location = new Point(308, 7);
            txtKitapID.Margin = new Padding(0);
            txtKitapID.Name = "txtKitapID";
            txtKitapID.PlaceholderText = "KitapID";
            txtKitapID.Size = new Size(233, 21);
            txtKitapID.TabIndex = 2;
            // 
            // txtKitapAdi
            // 
            txtKitapAdi.BackColor = Color.FromArgb(54, 50, 74);
            txtKitapAdi.BorderStyle = BorderStyle.None;
            txtKitapAdi.ForeColor = Color.FromArgb(224, 224, 224);
            txtKitapAdi.Location = new Point(308, 33);
            txtKitapAdi.Margin = new Padding(0);
            txtKitapAdi.Name = "txtKitapAdi";
            txtKitapAdi.PlaceholderText = "Kitap Adı";
            txtKitapAdi.Size = new Size(233, 21);
            txtKitapAdi.TabIndex = 2;
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Location = new Point(206, 90);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(74, 20);
            lblKategori.TabIndex = 9;
            lblKategori.Text = "Kategori";
            // 
            // lblFiyat
            // 
            lblFiyat.AutoSize = true;
            lblFiyat.Location = new Point(206, 62);
            lblFiyat.Name = "lblFiyat";
            lblFiyat.Size = new Size(45, 20);
            lblFiyat.TabIndex = 9;
            lblFiyat.Text = "Fiyat";
            // 
            // txtOzet
            // 
            txtOzet.BackColor = Color.FromArgb(54, 50, 74);
            txtOzet.BorderStyle = BorderStyle.None;
            txtOzet.ForeColor = Color.FromArgb(224, 224, 224);
            txtOzet.Location = new Point(308, 144);
            txtOzet.Margin = new Padding(0);
            txtOzet.Multiline = true;
            txtOzet.Name = "txtOzet";
            txtOzet.PlaceholderText = "Özet";
            txtOzet.Size = new Size(291, 68);
            txtOzet.TabIndex = 2;
            // 
            // lblKitapAdi
            // 
            lblKitapAdi.AutoSize = true;
            lblKitapAdi.Location = new Point(206, 35);
            lblKitapAdi.Name = "lblKitapAdi";
            lblKitapAdi.Size = new Size(78, 20);
            lblKitapAdi.TabIndex = 9;
            lblKitapAdi.Text = "Kitap Adı";
            // 
            // lblKitapID
            // 
            lblKitapID.AutoSize = true;
            lblKitapID.Location = new Point(206, 9);
            lblKitapID.Name = "lblKitapID";
            lblKitapID.Size = new Size(65, 20);
            lblKitapID.TabIndex = 9;
            lblKitapID.Text = "KitapID";
            // 
            // btnEnPahali
            // 
            btnEnPahali.FlatStyle = FlatStyle.Flat;
            btnEnPahali.Location = new Point(641, 223);
            btnEnPahali.Name = "btnEnPahali";
            btnEnPahali.Size = new Size(205, 42);
            btnEnPahali.TabIndex = 8;
            btnEnPahali.Text = "En pahalı 10 Kitap";
            btnEnPahali.UseVisualStyleBackColor = true;
            btnEnPahali.Click += btnEnPahali_Click;
            // 
            // pickitapKapagi
            // 
            pickitapKapagi.Image = Properties.Resources.bookShelf;
            pickitapKapagi.Location = new Point(0, 0);
            pickitapKapagi.Margin = new Padding(0);
            pickitapKapagi.Name = "pickitapKapagi";
            pickitapKapagi.Size = new Size(181, 191);
            pickitapKapagi.SizeMode = PictureBoxSizeMode.Zoom;
            pickitapKapagi.TabIndex = 5;
            pickitapKapagi.TabStop = false;
            // 
            // cmbSearchKullanici
            // 
            cmbSearchKullanici.BackColor = Color.FromArgb(54, 50, 74);
            cmbSearchKullanici.FlatStyle = FlatStyle.Flat;
            cmbSearchKullanici.ForeColor = Color.FromArgb(224, 224, 224);
            cmbSearchKullanici.FormattingEnabled = true;
            cmbSearchKullanici.Location = new Point(641, 69);
            cmbSearchKullanici.Name = "cmbSearchKullanici";
            cmbSearchKullanici.Size = new Size(205, 28);
            cmbSearchKullanici.TabIndex = 3;
            // 
            // cmbSearchYazar
            // 
            cmbSearchYazar.BackColor = Color.FromArgb(54, 50, 74);
            cmbSearchYazar.FlatStyle = FlatStyle.Flat;
            cmbSearchYazar.ForeColor = Color.FromArgb(224, 224, 224);
            cmbSearchYazar.FormattingEnabled = true;
            cmbSearchYazar.Location = new Point(641, 120);
            cmbSearchYazar.Name = "cmbSearchYazar";
            cmbSearchYazar.Size = new Size(205, 28);
            cmbSearchYazar.TabIndex = 3;
            // 
            // cmbSearchKategori
            // 
            cmbSearchKategori.BackColor = Color.FromArgb(54, 50, 74);
            cmbSearchKategori.FlatStyle = FlatStyle.Flat;
            cmbSearchKategori.ForeColor = Color.FromArgb(224, 224, 224);
            cmbSearchKategori.FormattingEnabled = true;
            cmbSearchKategori.Location = new Point(641, 173);
            cmbSearchKategori.Name = "cmbSearchKategori";
            cmbSearchKategori.Size = new Size(205, 28);
            cmbSearchKategori.TabIndex = 3;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(54, 50, 74);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.ForeColor = Color.FromArgb(224, 224, 224);
            txtSearch.Location = new Point(641, 17);
            txtSearch.Margin = new Padding(0);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "ID 'ye Göre Ara";
            txtSearch.Size = new Size(205, 28);
            txtSearch.TabIndex = 2;
            // 
            // btnRefresh
            // 
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Image = Properties.Resources.refresh;
            btnRefresh.Location = new Point(435, 223);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(46, 46);
            btnRefresh.TabIndex = 1;
            btnRefresh.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnDelete
            // 
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Image = Properties.Resources.delete2;
            btnDelete.Location = new Point(280, 223);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(134, 42);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Kitabı Sil";
            btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Image = Properties.Resources.edit2;
            btnUpdate.Location = new Point(140, 223);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(134, 42);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Güncelle";
            btnUpdate.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAddBook
            // 
            btnAddBook.FlatStyle = FlatStyle.Flat;
            btnAddBook.Image = Properties.Resources.add2;
            btnAddBook.Location = new Point(0, 223);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(134, 42);
            btnAddBook.TabIndex = 1;
            btnAddBook.Text = "Kitap Ekle";
            btnAddBook.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // btnSearchKullanici
            // 
            btnSearchKullanici.FlatAppearance.BorderColor = Color.FromArgb(41, 37, 55);
            btnSearchKullanici.FlatStyle = FlatStyle.Flat;
            btnSearchKullanici.Image = Properties.Resources.search2;
            btnSearchKullanici.ImageAlign = ContentAlignment.MiddleLeft;
            btnSearchKullanici.Location = new Point(859, 62);
            btnSearchKullanici.Margin = new Padding(0);
            btnSearchKullanici.Name = "btnSearchKullanici";
            btnSearchKullanici.Size = new Size(41, 42);
            btnSearchKullanici.TabIndex = 1;
            btnSearchKullanici.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSearchKullanici.UseVisualStyleBackColor = false;
            btnSearchKullanici.Click += btnSearchKullanici_Click;
            // 
            // btnSearchYazar
            // 
            btnSearchYazar.FlatAppearance.BorderColor = Color.FromArgb(41, 37, 55);
            btnSearchYazar.FlatStyle = FlatStyle.Flat;
            btnSearchYazar.Image = Properties.Resources.search2;
            btnSearchYazar.ImageAlign = ContentAlignment.MiddleLeft;
            btnSearchYazar.Location = new Point(859, 113);
            btnSearchYazar.Margin = new Padding(0);
            btnSearchYazar.Name = "btnSearchYazar";
            btnSearchYazar.Size = new Size(41, 42);
            btnSearchYazar.TabIndex = 1;
            btnSearchYazar.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSearchYazar.UseVisualStyleBackColor = false;
            btnSearchYazar.Click += btnSearchYazar_Click;
            // 
            // btnSearchKategori
            // 
            btnSearchKategori.FlatAppearance.BorderColor = Color.FromArgb(41, 37, 55);
            btnSearchKategori.FlatStyle = FlatStyle.Flat;
            btnSearchKategori.Image = Properties.Resources.search2;
            btnSearchKategori.ImageAlign = ContentAlignment.MiddleLeft;
            btnSearchKategori.Location = new Point(859, 166);
            btnSearchKategori.Margin = new Padding(0);
            btnSearchKategori.Name = "btnSearchKategori";
            btnSearchKategori.Size = new Size(41, 42);
            btnSearchKategori.TabIndex = 1;
            btnSearchKategori.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSearchKategori.UseVisualStyleBackColor = false;
            btnSearchKategori.Click += btnSearchKategori_Click;
            // 
            // btnSearch
            // 
            btnSearch.FlatAppearance.BorderColor = Color.FromArgb(41, 37, 55);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Image = Properties.Resources.search2;
            btnSearch.ImageAlign = ContentAlignment.MiddleLeft;
            btnSearch.Location = new Point(859, 9);
            btnSearch.Margin = new Padding(0);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(41, 42);
            btnSearch.TabIndex = 1;
            btnSearch.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // pnlDataShowArea
            // 
            pnlDataShowArea.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlDataShowArea.Controls.Add(dataGridView1);
            pnlDataShowArea.Location = new Point(12, 309);
            pnlDataShowArea.Name = "pnlDataShowArea";
            pnlDataShowArea.Size = new Size(902, 378);
            pnlDataShowArea.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Margin = new Padding(0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.DefaultCellStyle.ForeColor = Color.Gray;
            dataGridView1.Size = new Size(902, 378);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            dataGridView1.DoubleClick += dataGridView1_DoubleClick;
            // 
            // FrmKitap
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(54, 50, 74);
            ClientSize = new Size(920, 710);
            Controls.Add(pnlDataShowArea);
            Controls.Add(pnlEditingArea);
            Font = new Font("Roboto", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            ForeColor = Color.FromArgb(224, 224, 224);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmKitap";
            Text = "FrmKitap";
            Load += FrmKitap_Load;
            pnlEditingArea.ResumeLayout(false);
            pnlEditingArea.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pickitapKapagi).EndInit();
            pnlDataShowArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlEditingArea;
        private Button btnSearch;
        private Panel pnlDataShowArea;
        private Button btnAddBook;
        private DataGridView dataGridView1;
        private TextBox txtSearch;
        private ComboBox cmbSearchKategori;
        private ComboBox cmbSearchKullanici;
        private ComboBox cmbSearchYazar;
        private TextBox txtFiyat;
        private TextBox txtKitapAdi;
        //private TextBox txtFiyat;
        private TextBox txtKitapID;
        private Button btnRefresh;
        private Button btnDelete;
        private Button btnUpdate;
        private PictureBox pickitapKapagi;
        private TextBox txtOzet;
        private Button btnSearchKategori;
        private Button btnEnPahali;
        private Label lblKitapID;
        private Label lblKategori;
        private Label lblFiyat;
        private Label lblKitapAdi;
        private Label lblYazar;
        private Label lblOzet;
        private TextBox txtKategori;
        private TextBox txtYazar;
        private Button btnSearchYazar;
        private Button btnSearchKullanici;
    }
}