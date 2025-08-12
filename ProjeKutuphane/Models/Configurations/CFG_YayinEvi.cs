using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjeKutuphane.Models.Configurations
{
    internal class CFG_YayinEvi : IEntityTypeConfiguration<YayinEvi>
    {
        public void Configure(EntityTypeBuilder<YayinEvi> builder)
        {
            builder.Property(x => x.YayinEviAdi)
                            .HasColumnType("varchar")
                            .HasMaxLength(60)
                            .IsRequired();

            builder.HasData(
                new YayinEvi { YayinEviID = 1, YayinEviAdi = "Başak Yayınevi" },
                new YayinEvi { YayinEviID = 2, YayinEviAdi = "Evren Yayınevi" },
                new YayinEvi { YayinEviID = 3, YayinEviAdi = "Okyanus Yayınları" });
        }
    }
}
