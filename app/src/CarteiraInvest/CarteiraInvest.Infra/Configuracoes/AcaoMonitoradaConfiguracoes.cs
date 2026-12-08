using CarteiraInvest.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarteiraInvest.Infra.Configuracoes;

public class AcaoMonitoradaConfiguracoes : IEntityTypeConfiguration<AcaoMonitorada>
{
    public void Configure(EntityTypeBuilder<AcaoMonitorada> builder)
    {
        builder.ToTable("AcaoMonitoradas");

        builder.HasKey(am => am.Id);
        builder.Property(am => am.Id)
            .IsRequired();

        builder.Property(am => am.Symbol)
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(am => am.InvestidorId)
            .IsRequired();

        builder.HasIndex(am => new 
          { am.Symbol, 
            am.InvestidorId
          }).IsUnique();

        builder.HasOne(am => am.Investidor)
            .WithMany(i => i.AcoesMonitoradas)
            .HasForeignKey(am => am.InvestidorId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();
    }
}
