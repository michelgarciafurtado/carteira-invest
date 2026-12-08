using CarteiraInvest.Domain.Entities;
using CarteiraInvest.Domain.ValueObject;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CarteiraInvest.Infra.Configuracoes;

public class AcaoConfiguracoes:IEntityTypeConfiguration<Acao>
{
    public void Configure(EntityTypeBuilder<Acao> builder)
    {
        builder.ToTable("Acoes");

        builder.HasKey(a => a.Symbol);
        
        builder.Property(a => a.Symbol)
            .HasMaxLength(10)
            .ValueGeneratedNever()
            .IsRequired();

        builder.Property(a => a.LongName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(a => a.PrecoUltimaCotacao)
            .HasConversion(
                v => v.HasValue ? v.Value.Valor : (decimal?)null,
                v => v.HasValue ? Money.Criar(v.Value) : null)
            .HasColumnType("decimal(18,2)")
            .IsRequired(false);
    }

}
