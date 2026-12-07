using CarteiraInvest.Domain.Aggregates;
using CarteiraInvest.Domain.Interfaces;
using CarteiraInvest.Infra.DataBaseContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarteiraInvest.Infra.Repositorios;

public sealed class InvestidorRepository(DbContextApplication context) : IInvestidorRepository
{
    private readonly DbContextApplication _context = context;

    public async Task<Investidor> CriarInvestidorAsync(Investidor investidor)
    {
        await _context.Investidores.AddAsync(investidor);
        await _context.SaveChangesAsync();
        return investidor;
    }

    public async Task<Investidor> ObterInvestidorPorUsuarioId(string usuarioId)
    {
        var investidor = await _context.Investidores.FirstOrDefaultAsync(i => i.IdentityUserId == usuarioId);
        if (investidor == null)
            throw new InvalidOperationException("Investidor não encontrado");

        return investidor;
    }
}
