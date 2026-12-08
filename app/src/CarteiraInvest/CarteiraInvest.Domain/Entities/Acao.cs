using CarteiraInvest.Domain.ValueObject;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarteiraInvest.Domain.Entities;

public class Acao
{
    public Acao(string symbol, string longName)
    {
        if(string.IsNullOrWhiteSpace(symbol))
        {
            throw new ArgumentException("Symbol da ação não pode ser nulo ou vazio.", nameof(symbol));
        }
        if(string.IsNullOrWhiteSpace(longName))
        {
            throw new ArgumentException("Nome longo da ação não pode ser nulo ou vazio.", nameof(longName));
        }
        Symbol = symbol.ToUpper().Trim();
        LongName = longName.Trim();
    }

    public string Symbol { get; private set; }
    public string LongName { get; private set; }
    public Money? PrecoUltimaCotacao { get; private set; }
    public DateTimeOffset? DataUltimaCotacao { get; private set; }

    public void AtualizarCotacao(DateTimeOffset dataCotacao, decimal precoUltimaCotacao)
    {

        if(dataCotacao == default)
            throw new ArgumentException("Data da cotação invalida.", nameof(dataCotacao));

        if (precoUltimaCotacao <= 0)
            throw new ArgumentException("Preço da cotação deve ser maior que zero.", nameof(precoUltimaCotacao));
        
        var dataUtc = dataCotacao.ToUniversalTime();

        if (DataUltimaCotacao.HasValue && dataUtc <= DataUltimaCotacao.Value)
        {
            return;
        }
        DataUltimaCotacao = dataUtc;
        PrecoUltimaCotacao = Money.Criar(precoUltimaCotacao);
    }
}
