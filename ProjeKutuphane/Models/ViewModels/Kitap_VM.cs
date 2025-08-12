using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjeKutuphane.Models.ViewModels
{
    public class Kitap_VM
    {
        public int KitapID { get; set; }
        public string ISBN { get; set; }
        public string KitapAdi { get; set; }
        public string KategoriAdi { get; set; }
        public string YazarAdi { get; set; }
        //public string YazarSoyadi { get; set; }
        public double Fiyat { get; set; }
        public string YayinEvi { get; set; }
        public DateTime BasimTarihi { get; set; }
        public DateTime EklendigiTarih { get; set; }
        public string EkleyenKisi { get; set; }
        public string Ozet { get; set; }
        public string KapakResmi { get; set; }
        public int BaskiSayisi { get; set; }
        public string DurumAciklama { get; set; }
    }
}
