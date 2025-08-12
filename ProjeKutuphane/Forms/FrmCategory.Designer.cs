namespace ProjeKutuphane.Forms
{
    partial class FrmCategory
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
            txtKategoriID = new TextBox();
            txtKategoriadi = new TextBox();
            btnUpdate = new Button();
            btnAdd = new Button();
            cmbKategori = new ComboBox();
            label1 = new Label();
            btnDelete = new Button();
            SuspendLayout();
            // 
            // txtKategoriID
            // 
            txtKategoriID.BackColor = Color.FromArgb(54, 50, 74);
            txtKategoriID.BorderStyle = BorderStyle.FixedSingle;
            txtKategoriID.ForeColor = Color.FromArgb(224, 224, 224);
            txtKategoriID.Location = new Point(275, 244);
            txtKategoriID.Margin = new Padding(0);
            txtKategoriID.Name = "txtKategoriID";
            txtKategoriID.PlaceholderText = "Kategori ID";
            txtKategoriID.Size = new Size(101, 28);
            txtKategoriID.TabIndex = 3;
            // 
            // txtKategoriadi
            // 
            txtKategoriadi.BackColor = Color.FromArgb(54, 50, 74);
            txtKategoriadi.BorderStyle = BorderStyle.FixedSingle;
            txtKategoriadi.ForeColor = Color.FromArgb(224, 224, 224);
            txtKategoriadi.Location = new Point(386, 244);
            txtKategoriadi.Margin = new Padding(0);
            txtKategoriadi.Name = "txtKategoriadi";
            txtKategoriadi.PlaceholderText = "Kategori Adi";
            txtKategoriadi.Size = new Size(239, 28);
            txtKategoriadi.TabIndex = 3;
            // 
            // btnUpdate
            // 
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Image = Properties.Resources.edit2;
            btnUpdate.Location = new Point(410, 345);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(134, 42);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Güncelle";
            btnUpdate.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Image = Properties.Resources.add2;
            btnAdd.Location = new Point(275, 345);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 42);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Ekle";
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // cmbKategori
            // 
            cmbKategori.BackColor = Color.FromArgb(54, 50, 74);
            cmbKategori.FlatStyle = FlatStyle.Flat;
            cmbKategori.ForeColor = Color.FromArgb(224, 224, 224);
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(275, 295);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(172, 28);
            cmbKategori.TabIndex = 38;
            cmbKategori.SelectionChangeCommitted += cmbKategori_SelectionChangeCommitted;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(458, 298);
            label1.Name = "label1";
            label1.Size = new Size(172, 20);
            label1.TabIndex = 39;
            label1.Text = "Güncelleme için seçin";
            // 
            // btnDelete
            // 
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Image = Properties.Resources.delete2;
            btnDelete.Location = new Point(559, 345);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(66, 42);
            btnDelete.TabIndex = 40;
            btnDelete.Text = "Sil";
            btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // FrmCategory
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(54, 50, 74);
            ClientSize = new Size(920, 710);
            Controls.Add(btnDelete);
            Controls.Add(label1);
            Controls.Add(cmbKategori);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtKategoriadi);
            Controls.Add(txtKategoriID);
            Font = new Font("Roboto", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            ForeColor = Color.FromArgb(224, 224, 224);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmCategory";
            Text = "FrmCategory";
            Load += FrmCategory_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtKategoriID;
        private TextBox txtKategoriadi;
        private Button btnUpdate;
        private Button btnAdd;
        private ComboBox cmbKategori;
        private Label label1;
        private Button btnDelete;
    }
}