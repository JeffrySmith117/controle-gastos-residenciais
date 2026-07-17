using ControleGastos.Api.DTOs;

namespace ControleGastos.Api.Services
{
    /// <summary>
    /// Contrato da camada de negócio para operações de Transação.
    /// Lança ArgumentException quando a regra de negócio é violada (menor de
    /// idade tentando cadastrar receita) e KeyNotFoundException quando a
    /// pessoa informada não existe.
    /// </summary>
    public interface ITransacaoService
    {
        Task<TransacaoDto> CriarAsync(CriarTransacaoDto dto);
        Task<List<TransacaoDto>> ListarAsync();
    }
}