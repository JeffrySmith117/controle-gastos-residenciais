using System.ComponentModel.DataAnnotations;

namespace ControleGastos.Api.Models
{
    /// <summary>
    /// Representa uma pessoa cadastrada no sistema de controle de gastos residenciais.
    /// Cada pessoa pode ter várias transações associadas (receitas e despesas).
    /// </summary>
    public class Pessoa
    {
        /// <summary>
        /// Identificador único, gerado automaticamente pelo banco (auto-incremento).
        /// Não precisamos gerar isso manualmente — o EF Core + SQLite cuidam disso
        /// assim que a entidade é salva pela primeira vez.
        /// </summary>
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [Range(0, 150)]
        public int Idade { get; set; }

        /// <summary>
        /// Coleção de transações desta pessoa. É uma propriedade de navegação do EF Core:
        /// não é uma coluna no banco, é a forma do EF representar o relacionamento
        /// 1-para-muitos (uma pessoa tem várias transações).
        ///
        /// A regra de "ao deletar a pessoa, apagar as transações junto" é configurada
        /// no AppDbContext (OnModelCreating), usando DeleteBehavior.Cascade — colocamos
        /// a regra de exclusão lá porque é uma configuração de mapeamento do banco,
        /// não uma regra de negócio da entidade em si.
        /// </summary>
        public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
    }
}