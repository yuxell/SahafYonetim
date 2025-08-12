using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjeKutuphane.Models.Configurations
{
    internal class CFG_Kategori : IEntityTypeConfiguration<Kategori>
    {
        public void Configure(EntityTypeBuilder<Kategori> builder)
        {
            builder.Property(x => x.KategoriAdi)
                            .HasColumnType("varchar")
                            .HasMaxLength(60)
                            .IsRequired();

            builder.HasData(
                new Kategori { KategoriID = 1, KategoriAdi = "Roman"},
                new Kategori { KategoriID = 2, KategoriAdi = "Biyografi"},
                new Kategori { KategoriID = 3, KategoriAdi = "Hikaye"},
                new Kategori { KategoriID = 4, KategoriAdi = "Sci-Fi"},
                new Kategori { KategoriID = 5, KategoriAdi = "Polisiye"}
                );
        }
    }
}
