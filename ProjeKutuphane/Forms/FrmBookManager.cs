using Microsoft.EntityFrameworkCore;
using ProjeKutuphane.Manager;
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
    public partial class FrmBookManager : Form
    {
        KitapRepository kitapRepository = new KitapRepository();
        FrmKitap frmKitap = new FrmKitap();
        FormUtility formUtility = new FormUtility();


        /// <summary>
        /// Güncelleme modunda açıldığında ekleyen kişi adı ekrana geliyor, ID bilgisi bir veri kutusuna atanmadığı için bu değişkende tutulur
        /// </summary>
        int EkleyenKullaniciIDTemp;

        /// <summary>
        /// Kitap sayfasında datagrid için yenileme metodunu çağırma amaçlı event tanımladı
        /// </summary>
        public event Action DataUpdated;

        /// <summary>
        /// Formu yeni kitap ekleme modunda oluşturur
        /// </summary>
        public FrmBookManager()
        {
            InitializeComponent();
            FillComboBoxes();
            btnUpdate.Enabled = false;
            txtEkleyenKisi.Text = SessionManager.CurrentUser.KullaniciAdi.ToString();
        }
        /// <summary>
        /// Formu güncelleme modunda oluşturur
        /// </summary>
        /// <param name="kitap">Güncellenecek Kitap nesnesi</param>
        public FrmBookManager(Kitap kitap)
        {
            InitializeComponent();
            FillComboBoxes();
            InsertEditingData(kitap);
            btnAddBook.Enabled = false;
        }
        /// <summary>
        /// Kitap nesnesine ait çoktan seçmeli özellikleri ilgili tüm ComboBox'lara atama işlemi yapar
        /// </summary>
        void FillComboBoxes()
        {
            formUtility.GetCategoriesToComboBox(cmbKategori);
            formUtility.GetYazarToComboBox(cmbYazar);
            formUtility.GetYayineviToComboBox(cmbYayinevi);
        }
        /// <summary>
        /// Güncelleme modunda form yüklenirken güncellenecek kitap Constractor ile gelir ve bu metod ile kitap bilgileri ilgili alanlara aktarılır.
        /// </summary>
        /// <param name="kitapForEdit">Constructor ile gelen güncellenecek kitap nesnesi</param>
        void InsertEditingData(Kitap kitapForEdit)
        {
            txtKitapID.Text = kitapForEdit.KitapID.ToString();
            txtISBN.Text = kitapForEdit.ISBN.ToString();
            txtKitapAdi.Text = kitapForEdit.KitapAdi.ToString();
            txtFiyat.Text = kitapForEdit.Fiyat.ToString();
            datePublish.Value = kitapForEdit.BasimTarihi;
            txtEklendigiTarih.Text = kitapForEdit.EklendigiTarih.ToString();
            txtOzetLong.Text = kitapForEdit.Ozet.ToString();
            picBookCover.ImageLocation = kitapForEdit.KapakResmi.ToString();
            txtBaskiSayisi.Text = kitapForEdit.BaskiSayisi.ToString();
            txtFizikiDurum.Text = kitapForEdit.DurumAciklama.ToString();
            txtEkleyenKisi.Text = kitapForEdit.Kullanici.KullaniciAdi.ToString();
            cmbKategori.SelectedValue = kitapForEdit.KategoriID;
            cmbYazar.SelectedValue = kitapForEdit.YazarID;
            cmbYayinevi.SelectedValue = kitapForEdit.YayinEviID;

            //Güncelleme için geçici olarak Eklyen Kullanıcı ID'si tutuluyor
            EkleyenKullaniciIDTemp = int.Parse(kitapForEdit.Kullanici.KullaniciID.ToString());
        }
        /// <summary>
        /// Yeni kitap ekler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAddBook_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Kitabı eklemek istediğinizden emin misin?",
                                              "Onay",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                Result result = kitapRepository.Ekle(GetKitapObject());
                if (result.Success)
                    MessageBox.Show("Kitap başarıyla eklendi", "Kayıt Durumu");
                else MessageBox.Show(result.Message);
            }
            else if (dr == DialogResult.No)
            {
                MessageBox.Show("İşleminiz iptal edildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Kitabı güncellemek istediğinizden emin misin?",
                                              "Onay",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                Result result = kitapRepository.Guncelle(GetKitapObject(update: true));
                if (result.Success)
                    MessageBox.Show("Kitap başarıyla güncellendi", "Güncelleme Durumu");
                else MessageBox.Show(result.Message);
            }
            else if (dr == DialogResult.No)
            {
                MessageBox.Show("İşleminiz iptal edildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Kitabı silmek istediğinizden emin misin?",
                                              "Onay",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                Result result = kitapRepository.Sil(int.Parse(txtKitapID.Text.ToString()));
                if (result.Success)
                    MessageBox.Show("Kitap başarıyla silindi", "Güncelleme Durumu");
                else MessageBox.Show(result.Message);
            }
            else if (dr == DialogResult.No)
            {
                MessageBox.Show("İşleminiz iptal edildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            //Bilgiler güncellendiği için FrmKitap formundaki datagrid yenileme çalıştırmak için Action kullanıldı
            DataUpdated?.Invoke();
            frmKitap.btnRefresh_Click(sender, e);
            this.Close();
        }
        /// <summary>
        /// Ekleme ve Güncelleme işlemleri yaparken Kitap bilgilerini yeni kitap nesnesine aktarır
        /// </summary>
        /// <param name="update"> Güncelleme için 'true', <br>Yeni kayıt için 'false' ( Default Value: false )</br> </param>
        /// <returns></returns>
        public Kitap GetKitapObject(bool update = false)
        {
            Kitap kitap = new Kitap();
            if (update)
                kitap.KitapID = Convert.ToInt32(txtKitapID.Text);
            kitap.ISBN = txtISBN.Text;
            kitap.KitapAdi = txtKitapAdi.Text;
            kitap.Fiyat = double.Parse(txtFiyat.Text);
            kitap.BasimTarihi = datePublish.Value;
            kitap.EklendigiTarih = DateTime.Now;
            kitap.Ozet = txtOzetLong.Text;
            kitap.KapakResmi = picBookCover.ImageLocation;
            kitap.BaskiSayisi = int.Parse(txtBaskiSayisi.Text);
            kitap.DurumAciklama = txtFizikiDurum.Text;
            if (!update) // Yeni eklenen kitap ise aktif kullanıcı ID bilgisi ekleniyor
                kitap.KullaniciID = SessionManager.CurrentUser.KullaniciID;
            else if (update) //Güncelleme ise ekleyen kullanıcı değişmeyeceği için aynı değer ekleniyor
                kitap.KullaniciID = EkleyenKullaniciIDTemp;
            kitap.KategoriID = (int)cmbKategori.SelectedValue;
            kitap.YazarID = (int)cmbYazar.SelectedValue;
            kitap.YayinEviID = (int)cmbYayinevi.SelectedValue;

            return kitap;
        }
        /// <summary>
        /// Kitap Kapak Resmi ekler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAddBookCover_Click(object sender, EventArgs e)
        {
            fileDialogPicture.ShowDialog();
            picBookCover.ImageLocation = fileDialogPicture.FileName;
        }
        /// <summary>
        /// Formdaki bütün TextBox'ların içeriğini temizler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnClear_Click(object sender, EventArgs e)
        {
            foreach (Control control in this.Controls)
            {
                if (control is TextBox)
                    ((TextBox)control).Clear();
            }
        }
    }
}
