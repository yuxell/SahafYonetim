namespace ProjeKutuphane.Forms
{
    partial class FrmYazar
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
            lblSecimInfo = new Label();
            cmbYazar = new ComboBox();
            btnUpdate = new Button();
            btnAdd = new Button();
            txtYazarAdi = new TextBox();
            txtYazarID = new TextBox();
            txtYazarSoyadi = new TextBox();
            btnDelete = new Button();
            txtOzgecmis = new TextBox();
            btnClear = new Button();
            SuspendLayout();
            // 
            // lblSecimInfo
            // 
            lblSecimInfo.AutoSize = true;
            lblSecimInfo.Location = new Point(466, 380);
            lblSecimInfo.Name = "lblSecimInfo";
            lblSecimInfo.Size = new Size(172, 20);
            lblSecimInfo.TabIndex = 45;
            lblSecimInfo.Text = "Güncelleme için seçin";
            // 
            // cmbYazar
            // 
            cmbYazar.BackColor = Color.FromArgb(54, 50, 74);
            cmbYazar.FlatStyle = FlatStyle.Flat;
            cmbYazar.ForeColor = Color.FromArgb(224, 224, 224);
            cmbYazar.FormattingEnabled = true;
            cmbYazar.Location = new Point(283, 377);
            cmbYazar.Name = "cmbYazar";
            cmbYazar.Size = new Size(172, 28);
            cmbYazar.TabIndex = 44;
            cmbYazar.SelectionChangeCommitted += cmbYazar_SelectionChangeCommitted;
            // 
            // btnUpdate
            // 
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Image = Properties.Resources.edit2;
            btnUpdate.Location = new Point(415, 428);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(134, 42);
            btnUpdate.TabIndex = 42;
            btnUpdate.Text = "Güncelle";
            btnUpdate.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Image = Properties.Resources.add2;
            btnAdd.Location = new Point(283, 428);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(116, 42);
            btnAdd.TabIndex = 43;
            btnAdd.Text = "Ekle";
            btnAdd.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtYazarAdi
            // 
            txtYazarAdi.BackColor = Color.FromArgb(54, 50, 74);
            txtYazarAdi.BorderStyle = BorderStyle.FixedSingle;
            txtYazarAdi.ForeColor = Color.FromArgb(224, 224, 224);
            txtYazarAdi.Location = new Point(394, 203);
            txtYazarAdi.Margin = new Padding(0);
            txtYazarAdi.Name = "txtYazarAdi";
            txtYazarAdi.PlaceholderText = "Yazar Adı";
            txtYazarAdi.Size = new Size(239, 28);
            txtYazarAdi.TabIndex = 40;
            // 
            // txtYazarID
            // 
            txtYazarID.BackColor = Color.FromArgb(54, 50, 74);
            txtYazarID.BorderStyle = BorderStyle.FixedSingle;
            txtYazarID.ForeColor = Color.FromArgb(224, 224, 224);
            txtYazarID.Location = new Point(283, 203);
            txtYazarID.Margin = new Padding(0);
            txtYazarID.Name = "txtYazarID";
            txtYazarID.PlaceholderText = "Yazar ID";
            txtYazarID.Size = new Size(101, 28);
            txtYazarID.TabIndex = 41;
            // 
            // txtYazarSoyadi
            // 
            txtYazarSoyadi.BackColor = Color.FromArgb(54, 50, 74);
            txtYazarSoyadi.BorderStyle = BorderStyle.FixedSingle;
            txtYazarSoyadi.ForeColor = Color.FromArgb(224, 224, 224);
            txtYazarSoyadi.Location = new Point(394, 246);
            txtYazarSoyadi.Margin = new Padding(0);
            txtYazarSoyadi.Name = "txtYazarSoyadi";
            txtYazarSoyadi.PlaceholderText = "Yazar Soyadı";
            txtYazarSoyadi.Size = new Size(239, 28);
            txtYazarSoyadi.TabIndex = 40;
            // 
            // btnDelete
            // 
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Image = Properties.Resources.delete2;
            btnDelete.Location = new Point(566, 428);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(67, 42);
            btnDelete.TabIndex = 46;
            btnDelete.Text = "Sil";
            btnDelete.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtOzgecmis
            // 
            txtOzgecmis.BackColor = Color.FromArgb(54, 50, 74);
            txtOzgecmis.BorderStyle = BorderStyle.FixedSingle;
            txtOzgecmis.ForeColor = Color.FromArgb(224, 224, 224);
            txtOzgecmis.Location = new Point(394, 286);
            txtOzgecmis.Margin = new Padding(0);
            txtOzgecmis.Multiline = true;
            txtOzgecmis.Name = "txtOzgecmis";
            txtOzgecmis.PlaceholderText = "Özgeçmiş";
            txtOzgecmis.Size = new Size(239, 77);
            txtOzgecmis.TabIndex = 47;
            // 
            // btnClear
            // 
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Image = Properties.Resources.delete2;
            btnClear.Location = new Point(648, 321);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(117, 42);
            btnClear.TabIndex = 46;
            btnClear.Text = "Temizle";
            btnClear.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // FrmYazar
            // 
            AutoScaleDimensions = new SizeF(10F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(54, 50, 74);
            ClientSize = new Size(920, 710);
            Controls.Add(txtOzgecmis);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(lblSecimInfo);
            Controls.Add(cmbYazar);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtYazarSoyadi);
            Controls.Add(txtYazarAdi);
            Controls.Add(txtYazarID);
            Font = new Font("Roboto", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            ForeColor = Color.FromArgb(224, 224, 224);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "FrmYazar";
            Text = "FrmYazar";
            Load += FrmYazar_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSecimInfo;
        private ComboBox cmbYazar;
        private Button btnUpdate;
        private Button btnAdd;
        private TextBox txtYazarAdi;
        private TextBox txtYazarID;
        private TextBox txtYazarSoyadi;
        private Button btnDelete;
        private TextBox txtOzgecmis;
        private Button btnClear;
    }
}