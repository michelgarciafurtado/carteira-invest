using CarteiraInvest.Application.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarteiraInvest.Application.Interfaces.Carteiras;

public interface ICarteiraUseCase
{
    Task<bool> LancarTransacao(LancarTransacaoDto dto, string usuarioId);
}
