using Microsoft.AspNetCore.Mvc;
using ControleGastos.Api.DTOs;
using ControleGastos.Api.Services;

namespace ControleGastos.Api.Controllers
{
    /// <summary>
    /// Endpoint de consulta de totais: mostra, para cada pessoa cadastrada,
    /// o total de receitas, despesas e o saldo, além do total geral consolidado.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TotaisController : ControllerBase
    {
        private readonly ITotaisService _totaisService;

        public TotaisController(ITotaisService totaisService)
        {
            _totaisService = totaisService;
        }

        /// <summary>GET /api/totais — retorna o resumo financeiro de todas as pessoas.</summary>
        [HttpGet]
        public async Task<ActionResult<ConsultaTotaisDto>> Consultar()
        {
            var totais = await _totaisService.ConsultarAsync();
            return Ok(totais);
        }
    }
}