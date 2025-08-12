namespace ProjeKutuphane.Forms
{
    partial class FrmBookManager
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
            pnlTop = new Panel();
            label1 = new Label();
            btnExit = new Button();
            picBookCover = new PictureBox();
            datePublish = new DateTimePicker();
            cmbYazar = new ComboBox();
            cmbYayinevi = new ComboBox();
            cmbKategori = new ComboBox();
            txtEkleyenKisi = new TextBox();
            txtEklendigiTarih = new TextBox();
            txtFizikiDurum = new TextBox();
            txtBaskiSayisi = new TextBox();
            txtFiyat = new TextBox();
            txtKitapAdi = new TextBox();
            txtISBN = new TextBox();
            txtKitapID = new TextBox();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAddBook = new Button();
            txtOzetLong = new TextBox();
            fileDialogPicture = new OpenFileDialog();
            btnAddBookCover = new Button();
            lblKitapID = new Label();
            lblISBN = new Label();
            lblKitapAdi = new Label();
            lblKategori = new Label();
            lblYazar = new Label();
            lblFiyat = new Label();
            lblYayinevi = new Label();
            lblBasimTarihi = new Label();
            lblEklemeTarihi = new Label();
            lblEkleyenKullanici = new Label();
            lblBaskiSayisi = new Label();
            lblDurumu = new Label();
            lblOzet = new Label();
            btnClear = new Button();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBookCover).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(41, 37, 55);
            pnlTop.Controls.Add(label1);
            pnlTop.Controls.Add(btnExit);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Margin = new Padding(4, 3, 4, 3);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(900, 50);
            pnlTop.TabIndex = 3;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Roboto", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(381, 13);
            label1.Name = "label1";
            label1.Size = new Size(139, 24);
            label1.TabIndex = 2;
            label1.Text = "Kitap İşlemleri";
            // 
            // btnExit
            // 
            btnExit.Dock = DockStyle.Right;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Image = Properties.Resources.close2;
            btnExit.ImageAlign = ContentAlignment.MiddleRight;
            btnExit.Location = new Point(845, 0);
            btnExit.Margin = new Padding(0);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(55, 50);
            btnExit.TabIndex = 1;
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // picBookCover
            // 
            picBookCover.Image = Properties.Resources.bookShelf;
            picBookCover.Location = new Point(35, 121);
            picBookCover.Margin = new Padding(0);
            picBookCover.Name = "picBookCover";
            picBookCover.Size = new Size(163, 191);
            picBookCover.SizeMode = PictureBoxSizeMode.Zoom;
            picBookCover.TabIndex = 41;
            picBookCover.TabStop = false;
            // 
            // datePublish
            // 
            datePublish.Format = DateTimePickerFormat.Short;
            datePublish.Location = new Point(710, 161);
            datePublish.Name = "datePublish";
            datePublish.Size = new Size(145, 28);
            datePublish.TabIndex = 40;
            // 
            // cmbYazar
            // 
            cmbYazar.BackColor = Color.FromArgb(54, 50, 74);
            cmbYazar.FlatStyle = FlatStyle.Flat;
            cmbYazar.ForeColor = Color.FromArgb(224, 224, 224);
            cmbYazar.FormattingEnabled = true;
            cmbYazar.Location = new Point(323, 283);
            cmbYazar.Name = "cmbYazar";
            cmbYazar.Size = new Size(218, 28);
            cmbYazar.TabIndex = 39;
            // 
            // cmbYayinevi
            // 
            cmbYayinevi.BackColor = Color.FromArgb(54, 50, 74);
            cmbYayinevi.FlatStyle = FlatStyle.Flat;
            cmbYayinevi.ForeColor = Color.FromArgb(224, 224, 224);
            cmbYayinevi.FormattingEnabled = true;
            cmbYayinevi.Location = new Point(710, 122);
            cmbYayinevi.Name = "cmbYayinevi";
            cmbYayinevi.Size = new Size(145, 28);
            cmbYayinevi.TabIndex = 38;
            // 
            // cmbKategori
            // 
            cmbKategori.BackColor = Color.FromArgb(54, 50, 74);
            cmbKategori.FlatStyle = FlatStyle.Flat;
            cmbKategori.ForeColor = Color.FromArgb(224, 224, 224);
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(323, 243);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(218, 28);
            cmbKategori.TabIndex = 37;
            // 
            // txtEkleyenKisi
            // 
            txtEkleyenKisi.BackColor = Color.FromArgb(54, 50, 74);
            txtEkleyenKisi.BorderStyle = BorderStyle.FixedSingle;
            txtEkleyenKisi.Enabled = false;
            txtEkleyenKisi.ForeColor = Color.FromArgb(224, 224, 224);
            txtEkleyenKisi.Location = new Point(710, 243);
            txtEkleyenKisi.Margin = new Padding(0);
            txtEkleyenKisi.Name = "txtEkleyenKisi";
            txtEkleyenKisi.PlaceholderText = "Ekleyen Kullanıcı";
            txtEkleyenKisi.Size = new Size(145, 28);
            txtEkleyenKisi.TabIndex = 35;
            // 
            // txtEklendigiTarih
            // 
            txtEklendigiTarih.BackColor = Color.FromArgb(54, 50, 74);
            txtEklendigiTarih.BorderStyle = BorderStyle.FixedSingle;
            txtEklendigiTarih.Enabled = false;
            txtEklendigiTarih.ForeColor = Color.FromArgb(224, 224, 224);
            txtEklendigiTarih.Location = new Point(710, 203);
            txtEklendigiTarih.Margin = new Padding(0);
            txtEklendigiTarih.Name = "txtEklendigiTarih";
            txtEklendigiTarih.PlaceholderText = "Eklendiği Tarih";
            txtEklendigiTarih.Size = new Size(145, 28);
            txtEklendigiTarih.TabIndex = 34;
            // 
            // txtFizikiDurum
            // 
            txtFizikiDurum.BackColor = Color.FromArgb(54, 50, 74);
            txtFizikiDurum.BorderStyle = BorderStyle.FixedSingle;
            txtFizikiDurum.ForeColor = Color.FromArgb(224, 224, 224);
            txtFizikiDurum.Location = new Point(710, 321);
            txtFizikiDurum.Margin = new Padding(0);
            txtFizikiDurum.Name = "txtFizikiDurum";
            txtFizikiDurum.PlaceholderText = "Fiziki Durum";
            txtFizikiDurum.Size = new Size(145, 28);
            txtFizikiDurum.TabIndex = 32;
            txtFizikiDurum.Text = "20";
            // 
            // txtBaskiSayisi
            // 
            txtBaskiSayisi.BackColor = Color.FromArgb(54, 50, 74);
            txtBaskiSayisi.BorderStyle = BorderStyle.FixedSingle;
            txtBaskiSayisi.ForeColor = Color.FromArgb(224, 224, 224);
            txtBaskiSayisi.Location = new Point(710, 283);
            txtBaskiSayisi.Margin = new Padding(0);
            txtBaskiSayisi.Name = "txtBaskiSayisi";
            txtBaskiSayisi.PlaceholderText = "Baskı Sayısı";
            txtBaskiSayisi.Size = new Size(145, 28);
            txtBaskiSayisi.TabIndex = 31;
            txtBaskiSayisi.Text = "20";
            // 
            // txtFiyat
            // 
            txtFiyat.BackColor = Color.FromArgb(54, 50, 74);
            txtFiyat.BorderStyle = BorderStyle.FixedSingle;
            txtFiyat.ForeColor = Color.FromArgb(224, 224, 224);
            txtFiyat.Location = new Point(323, 323);
            txtFiyat.Margin = new Padding(0);
            txtFiyat.Name = "txtFiyat";
            txtFiyat.PlaceholderText = "Fiyat";
            txtFiyat.Size = new Size(218, 28);
            txtFiyat.TabIndex = 30;
            txtFiyat.Text = "20";
            // 
            // txtKitapAdi
            // 
            txtKitapAdi.BackColor = Color.FromArgb(54, 50, 74);
            txtKitapAdi.BorderStyle = BorderStyle.FixedSingle;
            txtKitapAdi.ForeColor = Color.FromArgb(224, 224, 224);
            txtKitapAdi.Location = new Point(323, 203);
            txtKitapAdi.Margin = new Padding(0);
            txtKitapAdi.Name = "txtKitapAdi";
            txtKitapAdi.PlaceholderText = "Kitap Adı";
            txtKitapAdi.Size = new Size(218, 28);
            txtKitapAdi.TabIndex = 29;
            txtKitapAdi.Text = "20";
            // 
            // txtISBN
            // 
            txtISBN.BackColor = Color.FromArgb(54, 50, 74);
            txtISBN.BorderStyle = BorderStyle.FixedSingle;
            txtISBN.ForeColor = Color.FromArgb(224, 224, 224);
            txtISBN.Location = new Point(323, 163);
            txtISBN.Margin = new Padding(0);
            txtISBN.Name = "txtISBN";
            txtISBN.PlaceholderText = "ISBN";
            txtISBN.Size = new Size(218, 28);
            txtISBN.TabIndex = 28;
            txtISBN.Text = "20";
            // 
            // txtKitapID
            // 
            txtKitapID.BackColor = Color.FromArgb(54, 50, 74);
            txtKitapID.BorderStyle = BorderStyle.FixedSingle;
            txtKitapID.Enabled = false;
            txtKitapID.ForeColor = Color.FromArgb(224, 224, 224);
            txtKitapID.Location = new Point(323, 123);
            txtKitapID.Margin = new Padding(0);
            txtKitapID.Name = "txtKitapID";
            txtKitapID.PlaceholderText = "KitapID";
            txtKitapID.Size = new Size(218, 28);
            txtKitapID.TabIndex = 27;
            // 
            // btnDelete
            // 
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Image = Properties.Resources.delete2;
            btnDelete.Location = new Point(604, 460);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(134, 42);
            btnDelete.TabIndex = 25;
            btnDelete.Text = "Kitabı Sil";
            btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Image = Properties.Resources.edit2;
            btnUpdate.Location = new Point(464, 460);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(134, 42);
            btnUpdate.TabIndex = 26;
            btnUpdate.Text = "Güncelle";
            btnUpdate.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAddBook
            // 
            btnAddBook.FlatStyle = FlatStyle.Flat;
            btnAddBook.Image = Properties.Resources.add2;
            btnAddBook.Location = new Point(324, 460);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(134, 42);
            btnAddBook.TabIndex = 24;
            btnAddBook.Text = "Kitap Ekle";
            btnAddBook.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAddBook.UseVisualStyleBackColor = true;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // txtOzetLong
            // 
            txtOzetLong.BackColor = Color.FromArgb(54, 50, 74);
            txtOzetLong.BorderStyle = BorderStyle.FixedSingle;
            txtOzetLong.ForeColor = Color.FromArgb(224, 224, 224);
            txtOzetLong.Location = new Point(324, 363);
            txtOzetLong.Margin = new Padding(0);
            txtOzetLong.Multiline = true;
            txtOzetLong.Name = "txtOzetLong";
            txtOzetLong.PlaceholderText = "Kitap Özeti";
            txtOzetLong.Size = new Size(531, 77);
            txtOzetLong.TabIndex = 42;
            txtOzetLong.Text = "20";
            // 
            // fileDialogPicture
            // 
            fileDialogPicture.FileName = "openFileDialog1";
            // 
            // btnAddBookCover
            // 
            btnAddBookCover.FlatStyle = FlatStyle.Flat;
            btnAddBookCover.Font = new Font("Roboto", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnAddBookCover.ForeColor = Color.FromArgb(224, 224, 224);
            btnAddBookCover.Location = new Point(35, 321);
            btnAddBookCover.Name = "btnAddBookCover";
            btnAddBookCover.Size = new Size(163, 28);
            btnAddBookCover.TabIndex = 43;
            btnAddBookCover.Text = "Resim Ekle";
            btnAddBookCover.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAddBookCover.UseVisualStyleBackColor = true;
            btnAddBookCover.Click += btnAddBookCover_Click;
            // 
            // lblKitapID
            // 
            lblKitapID.AutoSize = true;
            lblKitapID.Location = new Point(233, 125);
            lblKitapID.Name = "lblKitapID";
            lblKitapID.Size = new Size(69, 20);
            lblKitapID.TabIndex = 44;
            lblKitapID.Text = "Kitap ID";
            // 
            // lblISBN
            // 
            lblISBN.AutoSize = true;
            lblISBN.Location = new Point(233, 167);
            lblISBN.Name = "lblISBN";
            lblISBN.Size = new Size(47, 20);
            lblISBN.TabIndex = 44;
            lblISBN.Text = "ISBN";
            // 
            // lblKitapAdi
            // 
            lblKitapAdi.AutoSize = true;
            lblKitapAdi.Location = new Point(233, 205);
            lblKitapAdi.Name = "lblKitapAdi";
            lblKitapAdi.Size = new Size(78, 20);
            lblKitapAdi.TabIndex = 44;
            lblKitapAdi.Text = "Kitap Adı";
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Location = new Point(233, 249);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(74, 20);
            lblKategori.TabIndex = 44;
            lblKategori.Text = "Kategori";
            // 
            // lblYazar
            // 
            lblYazar.AutoSize = true;
            lblYazar.Location = new Point(233, 286);
            lblYazar.Name = "lblYazar";
            lblYazar.Size = new Size(50, 20);
            lblYazar.TabIndex = 44;
            lblYazar.Text = "Yazar";
            // 
            // lblFiyat
            // 
            lblFiyat.AutoSize = true;
            lblFiyat.Location = new Point(233, 325);
            lblFiyat.Name = "lblFiyat";
            lblFiyat.Size = new Size(45, 20);
            lblFiyat.TabIndex = 44;
            lblFiyat.Text = "Fiyat";
            // 
            // lblYayinevi
            // 
            lblYayinevi.AutoSize = true;
            lblYayinevi.Location = new Point(589, 125);
            lblYayinevi.Name = "lblYayinevi";
            lblYayinevi.Size = new Size(69, 20);
            lblYayinevi.TabIndex = 44;
            lblYayinevi.Text = "Yayınevi";
            // 
            // lblBasimTarihi
            // 
            lblBasimTarihi.AutoSize = true;
            lblBasimTarihi.Location = new Point(589, 167);
            lblBasimTarihi.Name = "lblBasimTarihi";
            lblBasimTarihi.Size = new Size(102, 20);
            lblBasimTarihi.TabIndex = 44;
            lblBasimTarihi.Text = "Basım Tarihi";
            // 
            // lblEklemeTarihi
            // 
            lblEklemeTarihi.AutoSize = true;
            lblEklemeTarihi.Location = new Point(589, 205);
            lblEklemeTarihi.Name = "lblEklemeTarihi";
            lblEklemeTarihi.Size = new Size(110, 20);
            lblEklemeTarihi.TabIndex = 44;
            lblEklemeTarihi.Text = "Ekleme Tarihi";
            // 
            // lblEkleyenKullanici
            // 
            lblEkleyenKullanici.AutoSize = true;
            lblEkleyenKullanici.Location = new Point(589, 249);
            lblEkleyenKullanici.Name = "lblEkleyenKullanici";
            lblEkleyenKullanici.Size = new Size(67, 20);
            lblEkleyenKullanici.TabIndex = 44;
            lblEkleyenKullanici.Text = "Ekleyen";
            // 
            // lblBaskiSayisi
            // 
            lblBaskiSayisi.AutoSize = true;
            lblBaskiSayisi.Location = new Point(589, 286);
            lblBaskiSayisi.Name = "lblBaskiSayisi";
            lblBaskiSayisi.Size = new Size(99, 20);
            lblBaskiSayisi.TabIndex = 44;
            lblBaskiSayisi.Text = "Baskı Sayısı";
            // 
            // lblDurumu
            // 
            lblDurumu.AutoSize = true;
            lblDurumu.Location = new Point(589, 325);
            lblDurumu.Name = "lblDurumu";
            lblDurumu.Size = new Size(68, 20);
            lblDurumu.TabIndex = 44;
            lblDurumu.Text = "Durumu";
            // 
            // lblOzet
            // 
            lblOzet.AutoSize = true;
            lblOzet.Location = new Point(235, 365);
            lblOzet.Name = "lblOzet";
            lblOzet.Size = new Size(44, 20);
            lblOzet.TabIndex = 44;
            lblOzet.Text = "Özet";
            // 
            // btnClear
            // 
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Image = Properties.Resources.list2;
            btnClear.Location = new Point(744, 460);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(111, 42);
            btnClear.TabIndex = 25;
            btnClear.Text = "Temizle";
            btnClear.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // FrmBookManager
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(54, 50, 70);
            ClientSize = new Size(900, 600);
            Controls.Add(lblDurumu);
            Controls.Add(lblBaskiSayisi);
            Controls.Add(lblOzet);
            Controls.Add(lblFiyat);
            Controls.Add(lblEkleyenKullanici);
            Controls.Add(lblYazar);
            Controls.Add(lblEklemeTarihi);
            Controls.Add(lblKategori);
            Controls.Add(lblBasimTarihi);
            Controls.Add(lblKitapAdi);
            Controls.Add(lblYayinevi);
            Controls.Add(lblISBN);
            Controls.Add(lblKitapID);
            Controls.Add(btnAddBookCover);
            Controls.Add(txtOzetLong);
            Controls.Add(picBookCover);
            Controls.Add(datePublish);
            Controls.Add(cmbYazar);
            Controls.Add(cmbYayinevi);
            Controls.Add(cmbKategori);
            Controls.Add(txtEkleyenKisi);
            Controls.Add(txtEklendigiTarih);
            Controls.Add(txtFizikiDurum);
            Controls.Add(txtBaskiSayisi);
            Controls.Add(txtFiyat);
            Controls.Add(txtKitapAdi);
            Controls.Add(txtISBN);
            Controls.Add(txtKitapID);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAddBook);
            Controls.Add(pnlTop);
            Font = new Font("Roboto", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmBookManager";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kitap İşlemleri";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picBookCover).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTop;
        private Button btnExit;
        private PictureBox picBookCover;
        private DateTimePicker datePublish;
        private ComboBox cmbYazar;
        private ComboBox cmbYayinevi;
        private ComboBox cmbKategori;
        private TextBox txtEkleyenKisi;
        private TextBox txtEklendigiTarih;
        private TextBox txtOzet;
        private TextBox txtOzetLong;
        private TextBox txtFizikiDurum;
        private TextBox txtBaskiSayisi;
        private TextBox txtFiyat;
        private TextBox txtKitapAdi;
        private TextBox txtISBN;
        private TextBox txtKitapID;
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAddBook;
        private OpenFileDialog fileDialogPicture;
        private Button btnAddBookCover;
        private Label label1;
        private Label lblKitapID;
        private Label lblISBN;
        private Label lblKitapAdi;
        private Label lblKategori;
        private Label lblYazar;
        private Label lblFiyat;
        private Label lblYayinevi;
        private Label lblBasimTarihi;
        private Label lblEklemeTarihi;
        private Label lblEkleyenKullanici;
        private Label lblBaskiSayisi;
        private Label lblDurumu;
        private Label lblOzet;
        private Button btnClear;
        //private TextBox txtOzet;
    }
}