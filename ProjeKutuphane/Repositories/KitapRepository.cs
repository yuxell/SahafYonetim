using Microsoft.EntityFrameworkCore;
using ProjeKutuphane.Models;
using ProjeKutuphane.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjeKutuphane.Repositories
{
    internal class KitapRepository:BaseRepository<Kitap>
    {
        public List<Kitap_VM> FilterAndTurnIntoViewModel(Func<Kitap, bool> filtrele)
        {
            return _context.Kitaplar
                           .Include(x => x.Kategori)
                           .Include(x => x.Yazar)
                           .Include(x => x.Kullanici)
                           .Include(x => x.YayinEvi)
                           .Where(filtrele)
                           .Select(x => new Kitap_VM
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
                           })
                           .ToList();
        }

        //IQueryable görmediğimiz için sabit bir filtreleme yaptım.
        public List<Kitap> GetMostExpensiveBooks(int count)
        {
            
            return _context.Kitaplar.OrderByDescending(x => x.Fiyat).Take(count).ToList();
        }
        
        
    }
}
