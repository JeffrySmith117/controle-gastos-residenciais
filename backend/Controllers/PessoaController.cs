using Microsoft.AspNetCore.Mvc;
using ControleGastos.Api.DTOs;
using ControleGastos.Api.Services;

namespace ControleGastos.Api.Controllers
{
    /// <summary>
    /// Endpoints de gerenciamento de pessoas: criação, listagem e deleção.
    /// Este Controller não contém regra de negócio — ele só traduz requisições
    /// HTTP em chamadas ao IPessoaService, e o resultado do Service em respostas
    /// HTTP apropriadas (200, 201, 404 etc).
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class PessoasController : ControllerBase
    {
        private readonly IPessoaService _pessoaService;

        public PessoasController(IPessoaService pessoaService)
        {
            _pessoaService = pessoaService;
        }

        /// <summary>POST /api/pessoas — cadastra uma nova pessoa.</summary>
        [HttpPost]
        public async Task<ActionResult<PessoaDto>> Criar([FromBody] CriarPessoaDto dto)
        {
            var pessoa = await _pessoaService.CriarAsync(dto);
            // 201 Created + o cabeçalho Location apontando para o novo recurso
            // é a resposta HTTP mais correta para uma criação bem-sucedida.
            return CreatedAtAction(nameof(Listar), new { id = pessoa.Id }, pessoa);
        }

        /// <summary>GET /api/pessoas — lista todas as pessoas cadastradas.</summary>
        [HttpGet]
        public async Task<ActionResult<List<PessoaDto>>> Listar()
        {
            var pessoas = await _pessoaService.ListarAsync();
            return Ok(pessoas);
        }

        /// <summary>
        /// DELETE /api/pessoas/{id} — remove uma pessoa e, em cascata, todas
        /// as suas transações.
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletar(int id)
        {
            var removido = await _pessoaService.DeletarAsync(id);
            if (!removido)
            {
                return NotFound(new { mensagem = $"Pessoa com Id {id} não encontrada." });
            }
            return NoContent();
        }
    }
}