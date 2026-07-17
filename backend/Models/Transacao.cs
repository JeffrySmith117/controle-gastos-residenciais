using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ControleGastos.Api.Models
{
    /// <summary>
    /// Representa uma transação financeira (receita ou despesa) associada a uma pessoa.
    ///
    /// Importante: a regra de negócio "menor de idade só pode cadastrar despesa" NÃO
    /// é validada aqui dentro do model. Um model deveria representar só a forma dos
    /// dados; validações que dependem de consultar outra entidade (neste caso, a idade
    /// da Pessoa relacionada) ficam na camada de Service, onde temos acesso ao
    /// repositório/DbContext para buscar a pessoa antes de decidir se a transação é válida.
    /// </summary>
    public class Transacao
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Descricao { get; set; } = string.Empty;

        /// <summary>
        /// Valor monetário da transação. Usamos decimal (não double/float) porque
        /// tipos de ponto flutuante binário introduzem erros de arredondamento em
        /// cálculos financeiros — decimal é o tipo correto do C# para dinheiro.
        /// </summary>
        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Valor { get; set; }

        [Required]
        public TipoTransacao Tipo { get; set; }

        /// <summary>
        /// Chave estrangeira explícita para Pessoa. Deixamos explícita (em vez de só
        /// confiar na convenção do EF) para deixar claro, lendo o código, que toda
        /// transação exige uma pessoa existente — é o requisito do enunciado.
        /// </summary>
        [Required]
        public int PessoaId { get; set; }

        /// <summary>
        /// Propriedade de navegação para a pessoa dona da transação.
        /// Marcada como nullable porque, embora sempre exista no banco (FK obrigatória),
        /// o EF pode não carregar essa referência automaticamente a menos que peçamos
        /// (via .Include()) — nullable evita warnings do compilador nesses casos.
        /// </summary>
        public Pessoa? Pessoa { get; set; }

        /// <summary>
        /// Data de criação da transação, preenchida automaticamente no momento do
        /// cadastro. Útil para auditoria e para eventuais ordenações/filtros futuros.
        /// </summary>
        public DateTime CriadaEm { get; set; } = DateTime.UtcNow;
    }
}