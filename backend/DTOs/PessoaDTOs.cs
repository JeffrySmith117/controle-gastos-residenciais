using System.ComponentModel.DataAnnotations;

namespace ControleGastos.Api.DTOs
{
    /// <summary>
    /// Dados necessários para criar uma nova pessoa.
    /// Não inclui o Id porque ele é gerado automaticamente pelo banco.
    /// </summary>
    public class CriarPessoaDto
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [MaxLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A idade é obrigatória.")]
        [Range(0, 150, ErrorMessage = "Idade deve estar entre 0 e 150.")]
        public int Idade { get; set; }
    }

    /// <summary>
    /// Formato de saída ao listar pessoas. Separado da entidade Pessoa para
    /// evitar expor detalhes internos do banco (e evitar loops de serialização
    /// entre Pessoa -> Transacoes -> Pessoa).
    /// </summary>
    public class PessoaDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Idade { get; set; }
    }
}