using System.ComponentModel.DataAnnotations;
using ControleGastos.Api.Models;

namespace ControleGastos.Api.DTOs
{
    /// <summary>
    /// Dados necessários para criar uma nova transação.
    /// A validação "menor de idade só pode cadastrar despesa" não é feita aqui
    /// (data annotation não consegue checar isso, pois depende de buscar a
    /// Pessoa no banco) — ela é feita na camada de Service.
    /// </summary>
    public class CriarTransacaoDto
    {
        [Required(ErrorMessage = "A descrição é obrigatória.")]
        [MaxLength(200)]
        public string Descricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "O valor é obrigatório.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
        public decimal Valor { get; set; }

        [Required(ErrorMessage = "O tipo é obrigatório (Receita ou Despesa).")]
        public TipoTransacao Tipo { get; set; }

        [Required(ErrorMessage = "O identificador da pessoa é obrigatório.")]
        public int PessoaId { get; set; }
    }

    /// <summary>
    /// Formato de saída ao listar transações.
    /// </summary>
    public class TransacaoDto
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public TipoTransacao Tipo { get; set; }
        public int PessoaId { get; set; }
        public string PessoaNome { get; set; } = string.Empty;
        public DateTime CriadaEm { get; set; }
    }
}