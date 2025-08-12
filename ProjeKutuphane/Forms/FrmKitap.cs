using Microsoft.EntityFrameworkCore;
using ProjeKutuphane.Data;
using ProjeKutuphane.Manager;
using ProjeKutuphane.Models;
using ProjeKutuphane.Models.ViewModels;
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
    public partial class FrmKitap : Form
    {
        KitapRepository kitapRepository = new KitapRepository();
        FormUtility formUtility = new FormUtility();

        public FrmKitap()
        {
            InitializeComponent();
        }
        private void FrmKitap_Load(object sender, EventArgs e)
        {
            LoadDataGridView(kitapRepository.FilterAndTurnIntoViewModel(x => true));

            formUtility.GetCategoriesToComboBox(cmbSearchKategori, true);
            formUtility.GetYazarToComboBox(cmbSearchYazar, true);
            formUtility.GetKullaniciToComboBox(cmbSearchKullanici, true);
        }
        /// <summary>
        /// Datagrid'i temizler ve gönderilen listeyi DataGrid'in kaynağına bağlar
        /// </summary>
        /// <param name="dataSource">DataGrid'in kaynağına bağlamak istenen Kitap_VM nesne listesi</param>
        public void LoadDataGridView(IEnumerable<Kitap_VM> dataSource)
        {
            dataGridView1.DataSource = null;
            dataGridView1.ClearSelection();
            dataGridView1.DataSource = dataSource;
            dataGridView1.Columns["KitapID"].HeaderText = "ID";
            dataGridView1.Columns["KitapID"].Width = 50;
            dataGridView1.Columns["KitapAdi"].HeaderText = "Kitap Adı";
            dataGridView1.Columns["KategoriAdi"].HeaderText = "Kategori";
            dataGridView1.Columns["YazarAdi"].HeaderText = "Yazar";
            dataGridView1.Columns["Fiyat"].Width = 80;
            dataGridView1.Columns["DurumAciklama"].HeaderText = "Açıklama";
            dataGridView1.Refresh();
            dataGridView1.ClearSelection();
        }

        /// <summary>
        /// Yeni Kitap eklemek için FrmBookManager formunu çağırır.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnAddBook_Click(object sender, EventArgs e)
        {
            FrmBookManager frmBookManager = new FrmBookManager();
            frmBookManager.DataUpdated += updateDatagridInBackGround;
            frmBookManager.ShowDialog();
        }
        /// <summary>
        /// FrmKitapManager formunda işlem yapıldığında gerçekleşen değişiklikleri dataGrid'e yansıtmak için
        /// </summary>
        public void updateDatagridInBackGround()
        {
            LoadDataGridView(kitapRepository.FilterAndTurnIntoViewModel(x => true));
        }
        /// <summary>
        /// Datagrid'te seçili olan kitabı nesne tipinde, güncelleme için 'Kitap İşlemleri(FrmBookManager)' formuna aktarır
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // Güncellemek için hangi KitapID'si alınacak onu belirler
                int id = 0;
                if (txtKitapID.Text != null && txtKitapID.Text != "") //DataGrid'den seçilen KitapID'si
                    id = int.Parse(txtKitapID.Text);
                else if (txtSearch.Text != null && txtSearch.Text != "") //ID ile aramadan gelen KitapID'si
                    id = int.Parse(txtSearch.Text);

                if (id != 0)
                {
                    FrmBookManager frmBookManager = new FrmBookManager(kitapRepository.Bul(id));
                    frmBookManager.DataUpdated += updateDatagridInBackGround;
                    frmBookManager.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lütfen geçerli bir Kitap ID giriniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        /// <summary>
        /// Seçili, aktif ya da ID bilgisi yazılan kitabı siler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtKitapID.Text != null && txtKitapID.Text != "")
            {
                DialogResult dr = MessageBox.Show("Kitabı silmek istediğinizden emin misin?",
                                              "Onay",
                                              MessageBoxButtons.YesNo,
                                              MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    Result result = kitapRepository.Sil(int.Parse(txtKitapID.Text));
                    if (result.Success)
                    {
                        MessageBox.Show("Kitap başarıyla silindi", "Güncelleme Durumu");
                        btnRefresh_Click(sender, e);
                    }
                    else MessageBox.Show(result.Message);
                }
                else if (dr == DialogResult.No)
                {
                    MessageBox.Show("İşleminiz iptal edildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else MessageBox.Show("Lütfen geçerli bir Kitap ID giriniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        /// <summary>
        /// Refresh butonu, Datagrid'i yenileyip filtresiz sorgu ile DataGrid'e kitap listesi göndermek için
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDataGridView(kitapRepository.FilterAndTurnIntoViewModel(x => true));
        }
        /// <summary>
        /// Kitap ID'sine göre arama yapar ve sonucu Kitap Önizleme alanına aktarır<br>View Model Sonuç gerekli olduğu için 'Bul' metodu kullanılmadı</br>
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text != null && int.TryParse(txtSearch.Text, out int searchID))
            {
                var result = kitapRepository.FilterAndTurnIntoViewModel(x => x.KitapID == searchID);
                if (result != null && result.Any())
                {
                    txtKitapID.Text = result.SingleOrDefault().KitapID.ToString();
                    txtKitapAdi.Text = result.SingleOrDefault().KitapAdi.ToString();
                    txtFiyat.Text = result.SingleOrDefault().Fiyat.ToString() + " ₺";
                    txtKategori.Text = result.SingleOrDefault().KategoriAdi.ToString();
                    txtYazar.Text = result.SingleOrDefault().YazarAdi.ToString();
                    txtOzet.Text = result.SingleOrDefault().Ozet.ToString();
                    pickitapKapagi.ImageLocation = result.SingleOrDefault().KapakResmi.ToString();
                    LoadDataGridView(result);
                }
                else
                    MessageBox.Show("ID ile eşleşen kitap bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
                MessageBox.Show("Lütfen geçerli ID yazın.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        /// <summary>
        /// Seçilen kategoriye göre arama yapar
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSearchKategori_Click(object sender, EventArgs e)
        {
            // Kombine filreleme yapılmadığı için diğer ComboBox'ları 'Tümü' seçeneklerine ayarlıyor
            cmbSearchYazar.SelectedIndex = 0;
            cmbSearchKullanici.SelectedIndex = 0;

            //Tüm Kategoriler seçili değil ise seçili olan kategori filtre olarak gidiyor
            if (cmbSearchKategori.SelectedIndex != 0)
            {
                var result = kitapRepository.FilterAndTurnIntoViewModel(x => x.KategoriID == int.Parse(cmbSearchKategori.SelectedValue.ToString()));
                LoadDataGridView(result);
            }
            else //Tüm Kategoriler seçili ise filtreleme göndermiyor, tüm listeyi alıyor
            {
                var result = kitapRepository.FilterAndTurnIntoViewModel(x => true);
                LoadDataGridView(result);
            };
        }
        /// <summary>
        /// Seçilen yazara göre arama yapar
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSearchYazar_Click(object sender, EventArgs e)
        {
            // Kombine filreleme yapılmadığı için diğer ComboBox'ları 'Tümü' seçeneklerine ayarlıyor
            cmbSearchKategori.SelectedIndex = 0;
            cmbSearchKullanici.SelectedIndex = 0;

            //Tüm Yazarlar seçili değil ise seçili olan yazar filtre olarak gidiyor
            if (cmbSearchYazar.SelectedIndex != 0)
            {
                var result = kitapRepository.FilterAndTurnIntoViewModel(x => x.YazarID == int.Parse(cmbSearchYazar.SelectedValue.ToString()));
                LoadDataGridView(result);
            }
            else //Tüm Yazarlar seçili ise filtreleme göndermiyor, tüm listeyi alıyor
            {
                var result = kitapRepository.FilterAndTurnIntoViewModel(x => true);
                LoadDataGridView(result);
            };
        }
        /// <summary>
        /// Seçilen kullanıcıya göre arama yapar
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSearchKullanici_Click(object sender, EventArgs e)
        {
            // Kombine filreleme yapılmadığı için diğer ComboBox'ları 'Tümü' seçeneklerine ayarlıyor
            cmbSearchKategori.SelectedIndex = 0;
            cmbSearchYazar.SelectedIndex = 0;

            //Tüm Kullanıcılar seçili değil ise seçili olan kullanıcı filtre olarak gidiyor
            if (cmbSearchKullanici.SelectedIndex != 0)
            {
                var result = kitapRepository.FilterAndTurnIntoViewModel(x => x.KullaniciID == int.Parse(cmbSearchKullanici.SelectedValue.ToString()));
                LoadDataGridView(result);
            }
            else //Tüm Kullanıcılar seçili ise filtreleme göndermiyor, tüm listeyi alıyor
            {
                var result = kitapRepository.FilterAndTurnIntoViewModel(x => true);
                LoadDataGridView(result);
            };
        }
        /// <summary>
        /// En pahalı 10 kitabı listeler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEnPahali_Click(object sender, EventArgs e)
        {
            var result = kitapRepository.GetMostExpensiveBooks(10);
            LoadDataGridView(TurnIntoVievModel(result));
        }
        /// <summary>
        /// Sorgu sonuçlarında gelen listedeki Kitap nesnesini Kitap_VM haline çevirir
        /// </summary>
        /// <param name="kitap">Kitap nesnesinden Kitap_VM nesnesine çevrilecek nesneyi gönderin</param>
        /// <returns></returns>
        public List<Kitap_VM> TurnIntoVievModel(List<Kitap> kitap)
        {
            return kitap.Select(x => new Kitap_VM
            {
                KitapID = x.KitapID,
                ISBN = x.ISBN,
                KitapAdi = x.KitapAdi,
                Fiyat = x.Fiyat,
                BasimTarihi = x.BasimTarihi,
                EklendigiTarih = x.EklendigiTarih,
                Ozet = x.Ozet,
                KapakResmi = x.KapakResmi,
                BaskiSayisi = x.BaskiSayisi,
                DurumAciklama = x.DurumAciklama,
                EkleyenKisi = x.Kullanici.KullaniciAdi,
                KategoriAdi = x.Kategori.KategoriAdi,
                YazarAdi = x.Yazar != null ? $"{x.Yazar.YazarAdi} {x.Yazar.YazarSoyadi}" : "Bilinmiyor",
                YayinEvi = x.YayinEvi.YayinEviAdi
            }).ToList();
        }

        /// <summary>
        /// DataGrid'e tıklandığında, seçili olan satırdaki kitap bilgilerini UI'deki önizleme alanına aktarır
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != null)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtKitapID.Text = row.Cells[0].Value.ToString();
                txtKitapAdi.Text = row.Cells[2].Value.ToString();
                txtFiyat.Text = row.Cells[5].Value.ToString() + " ₺";
                txtKategori.Text = row.Cells[3].Value.ToString();
                txtYazar.Text = row.Cells[4].Value.ToString();
                txtOzet.Text = row.Cells[10].Value.ToString();
                pickitapKapagi.ImageLocation = row.Cells[11].Value.ToString();
            }
        }
        /// <summary>
        /// DataGrid'e Çift tıklandığında, seçili olan satırdaki kitap bilgilerini FrmBookManager formuna iletir. Bunun için de btnUpdate butonunun Click Event'ini çalıştırır.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            btnUpdate_Click(sender, e);
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name == "Fiyat")
            {
                if (e.Value != null)
                {
                    // Fiyatı sayıya çevirip '₺' işareti ekleyelim
                    e.Value = string.Format("{0:N2} ₺", e.Value);
                    e.FormattingApplied = true;  // Formatlamanın uygulandığını belirtiyoruz
                }
            }
            
        }
    }
}
