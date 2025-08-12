using Microsoft.EntityFrameworkCore;
using ProjeKutuphane.Data;
using ProjeKutuphane.Models;
using ProjeKutuphane.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjeKutuphane.Repositories
{
    internal class KullaniciRepository:BaseRepository<Kullanici>
    {
        KitapDbContext context = new KitapDbContext();
        public Kullanici CheckUser(string password, string username)
        {
            password = Hasher.Md5Hash(password);
            

            Kullanici kullanici = context.Kullanicilar.Where(x => x.KullaniciAdi == username && x.Sifre == password).SingleOrDefault();
            if (kullanici != null)
                return kullanici;
            else return null;
        }
    }
}
