using CarteiraInvest.Domain.Aggregates;
using CarteiraInvest.Domain.Entities;
using CarteiraInvest.Domain.Interfaces;
using CarteiraInvest.Infra.DataBaseContext;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarteiraInvest.Infra.Repositorios;

public sealed class CarteiraRepository(DbContextApplication context) : ICarteiraRepository
{
    private readonly DbContextApplication _context;
    public Task<bool> LancarTransacao(Investidor investidor, AcaoCarteira acao)
    {
        _context.Carteiras.
    }
}
