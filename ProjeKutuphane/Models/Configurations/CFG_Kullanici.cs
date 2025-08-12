using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjeKutuphane.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjeKutuphane.Models.Configurations
{
    internal class CFG_Kullanici : IEntityTypeConfiguration<Kullanici>
    {
        public void Configure(EntityTypeBuilder<Kullanici> builder)
        {
            builder.Property(x => x.KullaniciAdi)
                            .HasColumnType("varchar")
                            .HasMaxLength(20)
                            .IsRequired();

            builder.Property(x => x.Sifre)
                            .HasColumnType("varchar")
                            .HasMaxLength(300)
                            .IsRequired();
            builder.HasData(
                new Kullanici { KullaniciID = 1, KullaniciAdi = "admin", Sifre = Hasher.Md5Hash("admin") });
        }
    }
}
