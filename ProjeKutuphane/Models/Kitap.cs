using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProjeKutuphane.Models;

namespace ProjeKutuphane.Models
{
    /// <summary>
    /// Kitap nesnesi
    /// </summary>
    public class Kitap
    {
        public int KitapID { get; set; }
        public string ISBN { get; set; }
        public string KitapAdi { get; set; }
        public double Fiyat { get; set; }
        public DateTime BasimTarihi { get; set; }
        public DateTime EklendigiTarih { get; set; }
        public string Ozet { get; set; }
        public string KapakResmi { get; set; }
        public int BaskiSayisi { get; set; }
        public string DurumAciklama { get; set; }

        public int KullaniciID { get; set; }
        public int KategoriID { get; set; }
        public int YazarID { get; set; }
        public int YayinEviID { get; set; }

        // Navigational Properties
        public Kullanici? Kullanici { get; set; }
        public Kategori? Kategori { get; set; }
        public Yazar? Yazar { get; set; }
        public YayinEvi? YayinEvi { get; set; }

    }
}
