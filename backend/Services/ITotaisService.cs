using ControleGastos.Api.DTOs;

namespace ControleGastos.Api.Services
{
    /// <summary>
    /// Contrato da camada de negócio para a consulta de totais.
    /// </summary>
    public interface ITotaisService
    {
        Task<ConsultaTotaisDto> ConsultarAsync();
    }
}