using Microsoft.EntityFrameworkCore;
using ControleGastos.Api.Data;
using ControleGastos.Api.DTOs;
using ControleGastos.Api.Models;

namespace ControleGastos.Api.Services
{
    /// <summary>
    /// Implementação da lógica de negócio da consulta de totais.
    /// </summary>
    public class TotaisService : ITotaisService
    {
        private readonly AppDbContext _context;

        public TotaisService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ConsultaTotaisDto> ConsultarAsync()
        {
            // Include evita o problema de "N+1 queries": carregamos todas as
            // pessoas com suas transações em uma única consulta ao banco.
            var pessoas = await _context.Pessoas
                .AsNoTracking()
                .Include(p => p.Transacoes)
                .ToListAsync();

            var resultado = new ConsultaTotaisDto();

            foreach (var pessoa in pessoas)
            {
                decimal totalReceitas = pessoa.Transacoes
                    .Where(t => t.Tipo == TipoTransacao.Receita)
                    .Sum(t => t.Valor);

                decimal totalDespesas = pessoa.Transacoes
                    .Where(t => t.Tipo == TipoTransacao.Despesa)
                    .Sum(t => t.Valor);

                resultado.Pessoas.Add(new TotalPorPessoaDto
                {
                    PessoaId = pessoa.Id,
                    PessoaNome = pessoa.Nome,
                    TotalReceitas = totalReceitas,
                    TotalDespesas = totalDespesas,
                    Saldo = totalReceitas - totalDespesas
                });

                resultado.TotalGeralReceitas += totalReceitas;
                resultado.TotalGeralDespesas += totalDespesas;
            }

            resultado.SaldoGeral = resultado.TotalGeralReceitas - resultado.TotalGeralDespesas;

            return resultado;
        }
    }
}