using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjeKutuphane.Models.Configurations
{
    internal class CFG_Yazar : IEntityTypeConfiguration<Yazar>
    {
        public void Configure(EntityTypeBuilder<Yazar> builder)
        {
            builder.Property(x => x.YazarAdi)
                            .HasColumnType("varchar")
                            .HasMaxLength(60)
                            .IsRequired();

            builder.Property(x => x.YazarSoyadi)
                            .HasColumnType("varchar")
                            .HasMaxLength(60)
                            .IsRequired();

            builder.Property(x => x.YazarOzgecmisi)
                            .HasColumnType("varchar")
                            .HasMaxLength(500);

            builder.HasData(
                new Yazar { YazarID = 1, YazarAdi = "Namık", YazarSoyadi="Kemal", YazarOzgecmisi = "Lorem ipsum dolor sit ament" },
                new Yazar { YazarID = 2, YazarAdi = "Mehmet Akif", YazarSoyadi= "Ersoy", YazarOzgecmisi = "Lorem sit ament" },
                new Yazar { YazarID = 3, YazarAdi = "Dan", YazarSoyadi= "Brown", YazarOzgecmisi = "Lorem ipsum dolor sit ament" }
                );
        }
    }
}
