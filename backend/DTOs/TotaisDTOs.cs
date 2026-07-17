namespace ControleGastos.Api.DTOs
{
    /// <summary>
    /// Resumo financeiro de uma única pessoa: total de receitas, despesas e saldo.
    /// </summary>
    public class TotalPorPessoaDto
    {
        public int PessoaId { get; set; }
        public string PessoaNome { get; set; } = string.Empty;
        public decimal TotalReceitas { get; set; }
        public decimal TotalDespesas { get; set; }

        /// <summary>Saldo = Receitas - Despesas.</summary>
        public decimal Saldo { get; set; }
    }

    /// <summary>
    /// Resposta completa da consulta de totais: o resumo de cada pessoa
    /// mais o total geral consolidado de todas elas.
    /// </summary>
    public class ConsultaTotaisDto
    {
        public List<TotalPorPessoaDto> Pessoas { get; set; } = new();
        public decimal TotalGeralReceitas { get; set; }
        public decimal TotalGeralDespesas { get; set; }
        public decimal SaldoGeral { get; set; }
    }
}