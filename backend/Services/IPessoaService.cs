using ControleGastos.Api.DTOs;

namespace ControleGastos.Api.Services
{
    /// <summary>
    /// Contrato da camada de negócio para operações de Pessoa.
    /// </summary>
    public interface IPessoaService
    {
        Task<PessoaDto> CriarAsync(CriarPessoaDto dto);
        Task<List<PessoaDto>> ListarAsync();
        Task<bool> DeletarAsync(int id);
    }
}