using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjeKutuphane.Models.Configurations
{
    internal class CFG_Kitap : IEntityTypeConfiguration<Kitap>
    {
        public void Configure(EntityTypeBuilder<Kitap> builder)
        {
            builder.Property(x => x.KitapAdi)
                            .HasColumnType("varchar")
                            .HasMaxLength(160)
                            .IsRequired();

            builder.Property(x => x.ISBN)
                            .HasColumnType("varchar")
                            .HasMaxLength(30);

            builder.Property(x => x.Fiyat)
                            .HasColumnType("money")
                            .IsRequired();

            builder.Property(x => x.BasimTarihi)
                            .HasColumnType("smalldatetime");
            
            builder.Property(x => x.EklendigiTarih)
                            .HasColumnType("smalldatetime")
                            .IsRequired();

            builder.Property(x => x.Ozet)
                            .HasColumnType("varchar")
                            .HasMaxLength(500);

            builder.Property(x => x.KapakResmi)
                            .HasColumnType("varchar")
                            .HasMaxLength(200)
                            .HasDefaultValue("Resources/book.png");

            builder.Property(x => x.BaskiSayisi)
                            .HasColumnType("smallint");

            builder.Property(x => x.DurumAciklama)
                            .HasColumnType("varchar")
                            .HasMaxLength(200);
        }
    }
}
