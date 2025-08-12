using Microsoft.EntityFrameworkCore.ChangeTracking;
using ProjeKutuphane.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ProjeKutuphane.Interfaces
{
    internal interface ICRUD<TEntity> where TEntity : class
    {
        Result Ekle(TEntity entity);
        Result Guncelle(TEntity entity);
        Result Sil(int id);
        List<TEntity> Listele();
        TEntity Bul(int id);
        List<TEntity> Filter(Func<TEntity, bool> filtrele);
    }
}
