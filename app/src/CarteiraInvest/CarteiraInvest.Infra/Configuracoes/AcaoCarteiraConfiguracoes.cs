using CarteiraInvest.Domain.Entities;
using CarteiraInvest.Domain.ValueObject;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarteiraInvest.Infra.Configuracoes;

public class AcaoCarteiraConfiguracoes : IEntityTypeConfiguration<AcaoCarteira>
{
    public void Configure(EntityTypeBuilder<AcaoCarteira> builder)
    {
        builder.ToTable("AcaoCarteiras");

        builder.HasKey(c => c.Id);

        builder.HasIndex(a => new {
                    a.Symbol,
                    a.CorretoraId,
                    a.InvestidorId }
                    ).IsUnique();

        builder.HasOne(a => a.Investidor)
            .WithMany(i => i.Carteira)
            .HasForeignKey(a => a.InvestidorId)
            .OnDelete(DeleteBehavior.Cascade)
            .IsRequired();

        builder.HasMany(a => a.Transacoes)
            .WithOne()
            .HasForeignKey(t => t.AcaoCarteiraId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(a => a.PrecoMedio)
            .HasConversion(
                v => v.Valor,
                v => Money.Criar(v))
            .HasColumnType("decimal(18,2)")
            .IsRequired();

    }
}
