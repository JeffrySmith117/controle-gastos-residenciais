using Microsoft.EntityFrameworkCore;
using ControleGastos.Api.Data;
using ControleGastos.Api.DTOs;
using ControleGastos.Api.Models;

namespace ControleGastos.Api.Services
{
    /// <summary>
    /// Implementação da lógica de negócio de Transação.
    /// </summary>
    public class TransacaoService : ITransacaoService
    {
        private readonly AppDbContext _context;

        public TransacaoService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TransacaoDto> CriarAsync(CriarTransacaoDto dto)
        {
            var pessoa = await _context.Pessoas.FindAsync(dto.PessoaId);
            if (pessoa == null)
            {
                throw new KeyNotFoundException(
                    $"Não foi encontrada nenhuma pessoa com o Id {dto.PessoaId}.");
            }

            // Regra principal do desafio: menor de 18 anos só pode cadastrar despesa.
            bool pessoaEhMenorDeIdade = pessoa.Idade < 18;
            if (pessoaEhMenorDeIdade && dto.Tipo == TipoTransacao.Receita)
            {
                throw new ArgumentException(
                    "Pessoas menores de 18 anos só podem ter despesas cadastradas, não receitas.");
            }

            var transacao = new Transacao
            {
                Descricao = dto.Descricao,
                Valor = dto.Valor,
                Tipo = dto.Tipo,
                PessoaId = dto.PessoaId
            };

            _context.Transacoes.Add(transacao);
            await _context.SaveChangesAsync();

            return new TransacaoDto
            {
                Id = transacao.Id,
                Descricao = transacao.Descricao,
                Valor = transacao.Valor,
                Tipo = transacao.Tipo,
                PessoaId = transacao.PessoaId,
                PessoaNome = pessoa.Nome,
                CriadaEm = transacao.CriadaEm
            };
        }

        public async Task<List<TransacaoDto>> ListarAsync()
        {
            return await _context.Transacoes
                .AsNoTracking()
                .Include(t => t.Pessoa)
                .OrderByDescending(t => t.CriadaEm)
                .Select(t => new TransacaoDto
                {
                    Id = t.Id,
                    Descricao = t.Descricao,
                    Valor = t.Valor,
                    Tipo = t.Tipo,
                    PessoaId = t.PessoaId,
                    PessoaNome = t.Pessoa!.Nome,
                    CriadaEm = t.CriadaEm
                })
                .ToListAsync();
        }
    }
}