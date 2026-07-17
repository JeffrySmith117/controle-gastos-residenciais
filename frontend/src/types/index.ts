/**
 * Tipos que espelham os DTOs do back-end (.NET).
 * Manter esses tipos sincronizados com o C# garante que o front-end
 * "converse" corretamente com a API, com checagem em tempo de compilação.
 */

/** Espelha o enum TipoTransacao do back-end (Receita = 0, Despesa = 1). */
export enum TipoTransacao {
  Receita = 0,
  Despesa = 1,
}

export interface Pessoa {
  id: number;
  nome: string;
  idade: number;
}

export interface CriarPessoaInput {
  nome: string;
  idade: number;
}

export interface Transacao {
  id: number;
  descricao: string;
  valor: number;
  tipo: TipoTransacao;
  pessoaId: number;
  pessoaNome: string;
  criadaEm: string;
}

export interface CriarTransacaoInput {
  descricao: string;
  valor: number;
  tipo: TipoTransacao;
  pessoaId: number;
}

export interface TotalPorPessoa {
  pessoaId: number;
  pessoaNome: string;
  totalReceitas: number;
  totalDespesas: number;
  saldo: number;
}

export interface ConsultaTotais {
  pessoas: TotalPorPessoa[];
  totalGeralReceitas: number;
  totalGeralDespesas: number;
  saldoGeral: number;
}