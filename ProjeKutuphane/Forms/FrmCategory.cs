using ProjeKutuphane.Models;
using ProjeKutuphane.Repositories;
using ProjeKutuphane.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjeKutuphane.Forms
{
    public partial class FrmCategory : Form
    {
        public FrmCategory()
        {
            InitializeComponent();
        }

        KategoriRepository kategoriRepository = new KategoriRepository();
        FormUtility formUtility = new FormUtility();

        private void FrmCategory_Load(object sender, EventArgs e)
        {
            txtKategoriID.Enabled = false;
            formUtility.GetCategoriesToComboBox(cmbKategori);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtKategoriID.Text = ""; //Güncelle butonuna basıldığında yeni eklenen kategori güncellemesi yapıldığı sanılmaması için (önceden seçili kategori ID'si geldi ise)
            DialogResult dr = MessageBox.Show("Kategoriyi eklemek istediğinizden emin misin?",
                                              "Onay",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                Result result = kategoriRepository.Ekle(new Kategori { KategoriAdi = txtKategoriadi.Text });
                formUtility.GetCategoriesToComboBox(cmbKategori); // ComboBox yenileme
                if (result.Success == true)
                {
                    MessageBox.Show(result.Message);
                }
                else
                {
                    MessageBox.Show(result.Message);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtKategoriID.Text != null && txtKategoriadi != null && txtKategoriID.Text != "" && txtKategoriID.Text != "")
            {
                DialogResult dr = MessageBox.Show("Kategoriyi güncellemek istediğinizden emin misin?",
                                                  "Onay",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    Result result = kategoriRepository.Guncelle(new Kategori
                    {
                        KategoriID = int.Parse(txtKategoriID.Text),
                        KategoriAdi = txtKategoriadi.Text
                    });
                    formUtility.GetCategoriesToComboBox(cmbKategori); // ComboBox yenileme
                    if (result != null)
                    {
                        MessageBox.Show(result.Message);
                    }
                    else
                    {
                        MessageBox.Show(result.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen önce güncellenecek kategori seçiniz veya kategori adını boş bırakmayınız");
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtKategoriID.Text != null && txtKategoriadi != null && txtKategoriID.Text != "" && txtKategoriID.Text != "")
            {
                DialogResult dr = MessageBox.Show("Kategoriyi silmek istediğinizden emin misin?",
                                              "Onay",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    Result result = kategoriRepository.Sil(int.Parse(txtKategoriID.Text.ToString()));
                    formUtility.GetCategoriesToComboBox(cmbKategori); // ComboBox yenileme
                    if (result.Success)
                        MessageBox.Show("Kategori başarıyla silindi", "Güncelleme Durumu");
                    else MessageBox.Show(result.Message);
                }
                else if (dr == DialogResult.No)
                {
                    MessageBox.Show("İşleminiz iptal edildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        /// <summary>
        /// ComboBox'tan seçilen kategoriyi işlem yapabilmek için ilgili UI nesnelerine aktarır
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbKategori_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Kategori selectedCategory = (Kategori)cmbKategori.SelectedItem;
            txtKategoriID.Text = selectedCategory.KategoriID.ToString();
            txtKategoriadi.Text = selectedCategory.KategoriAdi;
        }
    }
}
