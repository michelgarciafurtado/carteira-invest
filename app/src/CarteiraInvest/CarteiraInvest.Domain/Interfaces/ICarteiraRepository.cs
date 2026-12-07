using CarteiraInvest.Domain.Aggregates;
using CarteiraInvest.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarteiraInvest.Domain.Interfaces;

public interface ICarteiraRepository
{
    Task<bool> LancarTransacao(Investidor investidor, AcaoCarteira acao);
}
