import type { ConsultaTotais } from '../types';

interface TotaisProps {
  dados: ConsultaTotais;
}

/**
 * Formata um número como moeda brasileira (R$ 1.234,56).
 */
function formatarMoeda(valor: number): string {
  return valor.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
}

/**
 * Exibe a consulta de totais: uma tabela com o resumo de cada pessoa
 * (receitas, despesas, saldo) e, no final, o total geral consolidado.
 */
export function Totais({ dados }: TotaisProps) {
  if (dados.pessoas.length === 0) {
    return <p>Nenhuma pessoa cadastrada ainda.</p>;
  }

  return (
    <table>
      <thead>
        <tr>
          <th>Pessoa</th>
          <th>Receitas</th>
          <th>Despesas</th>
          <th>Saldo</th>
        </tr>
      </thead>
      <tbody>
        {dados.pessoas.map((pessoa) => (
          <tr key={pessoa.pessoaId}>
            <td>{pessoa.pessoaNome}</td>
            <td>{formatarMoeda(pessoa.totalReceitas)}</td>
            <td>{formatarMoeda(pessoa.totalDespesas)}</td>
            <td style={{ color: pessoa.saldo < 0 ? 'red' : 'green' }}>
              {formatarMoeda(pessoa.saldo)}
            </td>
          </tr>
        ))}
      </tbody>
      <tfoot>
        <tr>
          <th>Total geral</th>
          <th>{formatarMoeda(dados.totalGeralReceitas)}</th>
          <th>{formatarMoeda(dados.totalGeralDespesas)}</th>
          <th style={{ color: dados.saldoGeral < 0 ? 'red' : 'green' }}>
            {formatarMoeda(dados.saldoGeral)}
          </th>
        </tr>
      </tfoot>
    </table>
  );
}