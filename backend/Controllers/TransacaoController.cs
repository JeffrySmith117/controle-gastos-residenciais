using Microsoft.AspNetCore.Mvc;
using ControleGastos.Api.DTOs;
using ControleGastos.Api.Services;

namespace ControleGastos.Api.Controllers
{
    /// <summary>
    /// Endpoints de gerenciamento de transações: criação e listagem.
    /// Não implementa edição/deleção, conforme especificado no desafio.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TransacoesController : ControllerBase
    {
        private readonly ITransacaoService _transacaoService;

        public TransacoesController(ITransacaoService transacaoService)
        {
            _transacaoService = transacaoService;
        }

        /// <summary>
        /// POST /api/transacoes — cadastra uma nova transação.
        /// Retorna 400 se a regra de negócio for violada (ex: menor de idade
        /// tentando cadastrar receita) e 404 se a pessoa informada não existir.
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<TransacaoDto>> Criar([FromBody] CriarTransacaoDto dto)
        {
            try
            {
                var transacao = await _transacaoService.CriarAsync(dto);
                return CreatedAtAction(nameof(Listar), new { id = transacao.Id }, transacao);
            }
            catch (KeyNotFoundException ex)
            {
                // Pessoa informada não existe -> 404 Not Found.
                return NotFound(new { mensagem = ex.Message });
            }
            catch (ArgumentException ex)
            {
                // Regra de negócio violada (ex: menor de idade + receita) -> 400 Bad Request.
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        /// <summary>GET /api/transacoes — lista todas as transações cadastradas.</summary>
        [HttpGet]
        public async Task<ActionResult<List<TransacaoDto>>> Listar()
        {
            var transacoes = await _transacaoService.ListarAsync();
            return Ok(transacoes);
        }
    }
}