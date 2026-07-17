namespace ControleGastos.Api.Models
{
    /// <summary>
    /// Define os dois tipos possíveis de transação financeira no sistema.
    /// Usar um enum aqui (em vez de uma string livre) garante, em tempo de
    /// compilação, que só existam esses dois valores — evita erros de digitação
    /// como "despesa" vs "Despesa" vs "expense" espalhados pelo código.
    /// </summary>
    public enum TipoTransacao
    {
        /// <summary>Entrada de dinheiro (salário, venda, etc).</summary>
        Receita = 0,

        /// <summary>Saída de dinheiro (conta, compra, etc).</summary>
        Despesa = 1
    }
}