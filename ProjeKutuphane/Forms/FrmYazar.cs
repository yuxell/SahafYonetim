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
    public partial class FrmYazar : Form
    {
        public FrmYazar()
        {
            InitializeComponent();
        }

        YazarRepository yazarRepository = new YazarRepository();
        FormUtility formUtility = new FormUtility();

        private void FrmYazar_Load(object sender, EventArgs e)
        {
            txtYazarID.Enabled = false;
            formUtility.GetYazarToComboBox(cmbYazar);
            txtYazarID.Text = string.Empty;
            txtYazarAdi.Text = string.Empty;
            txtYazarSoyadi.Text = string.Empty;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtYazarAdi.Text != null && txtYazarSoyadi.Text != null && txtYazarAdi.Text != "" && txtYazarSoyadi.Text != "")
            {
                DialogResult dr = MessageBox.Show("Yazarı eklemek istediğinizden emin misin?",
                                              "Onay",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    Result result = yazarRepository.Ekle(new Yazar
                    {
                        YazarAdi = txtYazarAdi.Text,
                        YazarSoyadi = txtYazarSoyadi.Text,
                        YazarOzgecmisi = txtOzgecmis.Text,
                    });
                    if (result != null)
                    {
                        MessageBox.Show(result.Message);
                        formUtility.GetYazarToComboBox(cmbYazar); // ComboBox yenileme
                    }
                    else
                        MessageBox.Show(result.Message);
                }
            }
            else
                MessageBox.Show("Lütfen Yazar adı ve soyadınız doldurunuz.");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtYazarID.Text != null && txtYazarAdi.Text != null && txtYazarID.Text != "" && txtYazarAdi.Text != "")
            {
                DialogResult dr = MessageBox.Show("Yazarı güncellemek istediğinizden emin misin?",
                                                  "Onay",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    Result result = yazarRepository.Guncelle(new Yazar
                    {
                        YazarID = int.Parse(txtYazarID.Text),
                        YazarAdi = txtYazarAdi.Text,
                        YazarSoyadi = txtYazarSoyadi.Text,
                        YazarOzgecmisi = txtOzgecmis.Text
                    });
                    if (result != null)
                    {
                        MessageBox.Show(result.Message);
                        formUtility.GetYazarToComboBox(cmbYazar); // ComboBox yenileme
                    }
                    else
                        MessageBox.Show(result.Message);
                }
            }
            else
            {
                MessageBox.Show("Lütfen önce güncellenecek yazarı seçiniz veya yazar adını boş bırakmayınız");
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtYazarID.Text != null && txtYazarAdi != null && txtYazarID.Text != "" && txtYazarAdi.Text != "")
            {
                DialogResult dr = MessageBox.Show("Yazarı silmek istediğinizden emin misin?",
                                              "Onay",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    Result result = yazarRepository.Sil(int.Parse(txtYazarID.Text));
                    formUtility.GetYazarToComboBox(cmbYazar); // ComboBox yenileme
                    if (result.Success)
                        MessageBox.Show("Yazar başarıyla silindi", "Güncelleme Durumu");
                    else MessageBox.Show(result.Message);
                }
                else if (dr == DialogResult.No)
                {
                    MessageBox.Show("İşleminiz iptal edildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        /// <summary>
        /// ComboBox'ta seçilen yazarı işlem yapabilmek için TextBox'lara atama yapar
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbYazar_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int.TryParse(cmbYazar.SelectedValue.ToString(), out int yazarID);

            Yazar yazar = yazarRepository.Bul(yazarID);
            if (yazar != null)
            {
                txtYazarID.Text = yazar.YazarID.ToString();
                txtYazarAdi.Text = yazar.YazarAdi.ToString();
                txtYazarSoyadi.Text = yazar.YazarSoyadi.ToString();
                txtOzgecmis.Text = yazar.YazarOzgecmisi.ToString();
            }
            else
                MessageBox.Show("Hata oluştu. Seçilen yazar bulunamadı.");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtYazarID.Clear();
            txtYazarAdi.Clear();
            txtYazarSoyadi.Clear();
            txtOzgecmis.Clear();
        }
    }
}
