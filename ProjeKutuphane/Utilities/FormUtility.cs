using ProjeKutuphane.Models;
using ProjeKutuphane.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjeKutuphane.Utilities
{
    /// <summary>
    /// Birden çok formda bulunan ortak metodlar için 'Yarı Ortam Bağımlı' Class
    /// </summary>
    public class FormUtility
    {
        
        KitapRepository kitapRepository = new KitapRepository();
        KategoriRepository kategoriRepository = new KategoriRepository();
        YazarRepository yazarRepository = new YazarRepository();
        YayinEviRepository yayinEviRepository = new YayinEviRepository();
        KullaniciRepository KullaniciRepository = new KullaniciRepository();

        /// <summary>
        /// Kitap nesnesine ait Kategorileri parametre ile aldığı ComboBox'a atama yapar
        /// <br>İstenirse 'Tüm Kategoriler' seçeneği ekler</br>
        /// </summary>
        /// <param name="cmb">Kategorilerin ekleneceği ComboBox</param>
        /// <param name="IsAllIncluded">Listeleme filtrelerinde kullanılmak üzere ComboBox'a 'Tüm Kategoriler' seçeneği ekler</param>
        public void GetCategoriesToComboBox(ComboBox cmb, bool IsAllIncluded = false)
        {

            List<Kategori> comboKategorileri = kategoriRepository.Listele();
            if (IsAllIncluded) // Tüm kategoriler seçeneği (IsAllIncluded) devreye girecek ise atama işlemi yapar
            {
                //Tüm Kategoriler için bir nesne oluşturur
                Kategori tumKategoriler = new Kategori
                {
                    KategoriID = 0,
                    KategoriAdi = "Tüm Kategoriler"
                };
                // 'Tüm Kategoriler' nesnesini listenin başına ekler
                comboKategorileri.Insert(0, tumKategoriler);
            }
            cmb.DataSource = null;
            cmb.Refresh();
            cmb.DataSource = comboKategorileri;
            cmb.DisplayMember = "KategoriAdi";
            cmb.ValueMember = "KategoriID";
            cmb.SelectedIndex = 0;

            
        }
        /// <summary>
        /// Kitap nesnesine ait Yazarları parametre ile aldığı ComboBox'a atama yapar<br>İstenirse 'Tüm Yazarlar' seçeneği ekler</br>
        /// </summary>
        /// <param name="cmb">Yazarların ekleneceği ComboBox</param>
        /// <param name="IsAllIncluded">Listeleme filtrelerinde kullanılmak üzere ComboBox'a 'Tüm Yazarlar' seçeneği ekler</param>
        public void GetYazarToComboBox(ComboBox cmb, bool IsAllIncluded = false)
        {
            var comboYazar = yazarRepository.Listele()
                                            .Select(x => new Yazar
                                            {
                                                YazarID = x.YazarID,
                                                YazarAdi = $"{x.YazarAdi} {x.YazarSoyadi}"
                                            }).ToList();
            if (IsAllIncluded) // Tüm Yazarlar seçeneği (IsAllIncluded) devreye girecek ise atama işlemi yapar
            {
                //Tüm Yazarlar için bir nesne oluşturur
                Yazar tumYazarlar = new Yazar
                {
                    YazarID = 0,
                    YazarAdi = "Tüm Yazarlar"
                };
                // 'Tüm Yazarlar' nesnesini listenin başına ekler
                comboYazar.Insert(0, tumYazarlar);
            }
            cmb.DataSource = comboYazar;
            cmb.DisplayMember = "YazarAdi";
            cmb.ValueMember = "YazarID";
            cmb.SelectedIndex = 0;
        }
        /// <summary>
        /// Kitap nesnesine ait Ekleyen Kişi, parametre ile aldığı ComboBox'a atama yapar<br>İstenirse 'Tüm Kullanıcılar' seçeneği ekler</br>
        /// </summary>
        /// <param name="cmb">Kullanıcıların ekleneceği ComboBox</param>
        /// <param name="IsAllIncluded">Listeleme filtrelerinde kullanılmak üzere ComboBox'a 'Tüm Kullanıcılar' seçeneği ekler</param>
        public void GetKullaniciToComboBox(ComboBox cmb, bool IsAllIncluded = false)
        {
            var comboKullanici = KullaniciRepository.Listele()
                                            .Select(x => new Kullanici
                                            {
                                                KullaniciID = x.KullaniciID,
                                                KullaniciAdi = x.KullaniciAdi
                                            }).ToList();
            if (IsAllIncluded)
            {
                Kullanici tumKullanicilar = new Kullanici
                {
                    KullaniciID = 0,
                    KullaniciAdi = "Tüm Kullanıcılar"
                };
                comboKullanici.Insert(0, tumKullanicilar);
            }
            cmb.DataSource = comboKullanici;
            cmb.DisplayMember = "KullaniciAdi";
            cmb.ValueMember = "KullaniciID";
            cmb.SelectedIndex = 0;
        }
        /// <summary>
        /// Kitap nesnesine ait Yayınevi, parametre ile aldığı ComboBox'a atama yapar<br>İstenirse 'Tüm Yayınevleri' seçeneği ekler</br>
        /// </summary>
        /// <param name="cmb">Yayınevlerinin ekleneceği ComboBox</param>
        /// <param name="IsAllIncluded">Listeleme filtrelerinde kullanılmak üzere ComboBox'a 'Tüm Yayınevleri' seçeneği ekler</param>
        public void GetYayineviToComboBox(ComboBox cmb, bool IsAllIncluded = false)
        {
            var comboYayinevi = yayinEviRepository.Listele()
                                            .Select(x => new YayinEvi{
                                                                    YayinEviID = x.YayinEviID,
                                                                    YayinEviAdi = x.YayinEviAdi
                                            }).ToList();
            if (IsAllIncluded)
            {
                YayinEvi tumYayinevler = new YayinEvi
                {
                    YayinEviID = 0,
                    YayinEviAdi = "Tüm Yayınevleri"
                };
                comboYayinevi.Insert(0, tumYayinevler);
            }
            cmb.DataSource = comboYayinevi;
            cmb.DisplayMember = "YayinEviAdi";
            cmb.ValueMember = "YayinEviID";
            cmb.SelectedIndex = 0;
        }
    }
}
