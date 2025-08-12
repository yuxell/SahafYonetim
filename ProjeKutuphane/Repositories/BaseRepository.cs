using Microsoft.EntityFrameworkCore;
using ProjeKutuphane.Data;
using ProjeKutuphane.Interfaces;
using ProjeKutuphane.Models;
using ProjeKutuphane.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ProjeKutuphane.Repositories
{
    internal abstract class BaseRepository<TEntity> : ICRUD<TEntity> where TEntity : class
    {
        protected KitapDbContext _context;
        protected DbSet<TEntity> _table;

        protected BaseRepository()
        {
            _context = new KitapDbContext();
            _table = _context.Set<TEntity>();
        }
        public List<TEntity> Listele()
        {
            using (var context = new KitapDbContext())//Listelerken bazı yerlerde (combobox'a tekrar güncellenmiş veri eklerler vb) güncel verileri getirmek için
            {
                return context.Set<TEntity>().ToList();
            }
        }

        // Result ekle
        public TEntity Bul(int id)
        {
            var entity = _table.Find(id);
            if (entity != null)
            {
                _context.Entry(entity).State = Microsoft.EntityFrameworkCore.EntityState.Detached;
                return entity;
            }
            return null;
        }

        public Result Ekle(TEntity entity)
        {
            try
            {
                if(entity == null) // Eklenecek nesne boş ise ilgili hata mesajı dönecek
                    return new Result { Success = false, Message = "Eklenecek nesne boş!" };
                
                _table.Add(entity);
                _context.SaveChanges();

                return new Result { Success = true, Message = "Ekleme işlemi başarılı." }; // Ekleme işlemi başarılı ise dönecek sonuç
            
            }
            catch(Exception ex)
            {
                //Ekleme işleminde herhangi bir hata alınırsa dönecek sonuç
                return new Result { Success = false, Message = $"Ekleme işlemi hatalı: {ex.Message}" };
            }

        }

        public Result Guncelle(TEntity entity)
        {

            try
            {
                if (entity == null) // Güncellenecek nesne boş ise ilgili hata mesajı dönecek
                    return new Result { Success = false, Message = "Güncellenecek nesne boş!" };

                using (var newContext = new KitapDbContext())
                {
                    newContext.Entry(entity).State = EntityState.Modified;
                    newContext.Update(entity);
                    newContext.SaveChanges();
                }

                return new Result { Success = true, Message = "Güncelleme işlemi başarılı." }; // Güncelleme işlemi başarılı ise dönecek sonuç
            }
            catch (Exception ex)
            {
                //Güncelleme işleminde herhangi bir hata alınırsa dönecek sonuç
                return new Result { Success = false, Message = $"Güncelleme işlemi hatalı: {ex.Message}" };
            }
        }

        public Result Sil(int id)
        {
            try
            {
                if (id == null) // Silinecel nesne boş ise ilgili hata mesajı dönecek
                    return new Result { Success = false, Message = "Silinecek nesne boş!" };
                _table.Remove(_table.Find(id));
                _context.SaveChanges();

                return new Result { Success = true, Message = "Kitap silme işlemi başarılı." }; // Silme işlemi başarılı ise dönecek sonuç
            }
            catch (Exception ex)
            {
                //Silme işleminde herhangi bir hata alınırsa dönecek sonuç
                return new Result { Success = false, Message = $"Kitap silme işlemi hatalı: {ex.Message}" };
            }

            
        }

        public List<TEntity> Filter(Func<TEntity, bool> filtrele)
        {
            return _table.Where(filtrele).ToList();
        }

    }
}
