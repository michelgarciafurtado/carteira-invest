using CarteiraInvest.Application.Dto;
using CarteiraInvest.Application.Interfaces.Carteiras;
using CarteiraInvest.Domain.Aggregates;
using CarteiraInvest.Domain.Entities;
using CarteiraInvest.Domain.Interfaces;
using CarteiraInvest.Domain.ValueObject;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarteiraInvest.Application.UseCases.Carteira;

public sealed class CarteiraUseCase : ICarteiraUseCase
{
    private readonly ICarteiraRepository _carteiraRepository;
    private readonly IInvestidorRepository _investidorRepository;

    public CarteiraUseCase(ICarteiraRepository carteiraRepository, IInvestidorRepository investidorRepository)
    {
        _carteiraRepository = carteiraRepository;
        _investidorRepository = investidorRepository;
    }
    public async Task<bool> LancarTransacao(LancarTransacaoDto dto, string usuarioId)
    {
        var investidor = await _investidorRepository.ObterInvestidorPorUsuarioId(usuarioId);

        if(investidor == null)
            throw new InvalidOperationException("Investidor não encontrado");

        var carteira = investidor.LancarTransacao(dto.Symbol, 
                  dto.CorrretoraId,
                  dto.TipoOperacao,
                  dto.DataOperacao,
                  dto.precoUnitario,
                  dto.qtd);

        return await _carteiraRepository.LancarTransacao(investidor, carteira);
    }
}
