import { useState } from 'react';
import type { FormEvent } from 'react';
import type { Pessoa } from '../types';
import { TipoTransacao } from '../types';
import { transacaoService } from '../services/transacaoService';

interface FormTransacaoProps {
  pessoas: Pessoa[];
  aoCriarTransacao: () => void;
}

/**
 * Formulário de cadastro de uma nova transação.
 * A regra "menor de idade só pode cadastrar despesa" é validada pelo
 * back-end, mas aqui já ajudamos o usuário: se a pessoa selecionada for
 * menor de idade, escondemos a opção "Receita" do select, evitando que
 * ele tente uma combinação que sabemos que vai ser rejeitada.
 */
export function FormTransacao({ pessoas, aoCriarTransacao }: FormTransacaoProps) {
  const [descricao, setDescricao] = useState('');
  const [valor, setValor] = useState('');
  const [tipo, setTipo] = useState<TipoTransacao>(TipoTransacao.Despesa);
  const [pessoaId, setPessoaId] = useState('');
  const [enviando, setEnviando] = useState(false);
  const [erro, setErro] = useState<string | null>(null);

  const pessoaSelecionada = pessoas.find((p) => p.id === Number(pessoaId));
  const pessoaEhMenorDeIdade = pessoaSelecionada ? pessoaSelecionada.idade < 18 : false;

  async function handleSubmit(evento: FormEvent) {
    evento.preventDefault();
    setErro(null);

    const valorNumero = Number(valor);
    if (!descricao.trim() || isNaN(valorNumero) || valorNumero <= 0 || !pessoaId) {
      setErro('Preencha todos os campos corretamente. O valor deve ser maior que zero.');
      return;
    }

    setEnviando(true);
    try {
      await transacaoService.criar({
        descricao: descricao.trim(),
        valor: valorNumero,
        tipo,
        pessoaId: Number(pessoaId),
      });
      setDescricao('');
      setValor('');
      setTipo(TipoTransacao.Despesa);
      aoCriarTransacao();
    } catch (erroRequisicao: any) {
      // O back-end retorna { mensagem: "..." } quando a regra de negócio
      // é violada (ex: menor de idade tentando cadastrar receita) — exibimos
      // essa mensagem diretamente para o usuário entender o motivo.
      const mensagemBackend = erroRequisicao?.response?.data?.mensagem;
      setErro(mensagemBackend ?? 'Erro ao cadastrar transação. Tente novamente.');
      console.error(erroRequisicao);
    } finally {
      setEnviando(false);
    }
  }

  return (
    <form onSubmit={handleSubmit}>
      <h3>Cadastrar transação</h3>
      <div>
        <label htmlFor="pessoa">Pessoa</label>
        <select
          id="pessoa"
          value={pessoaId}
          onChange={(e) => {
            setPessoaId(e.target.value);
            // Se a nova pessoa selecionada for menor de idade e o tipo
            // atual for Receita, já ajustamos para Despesa automaticamente.
            const novaPessoa = pessoas.find((p) => p.id === Number(e.target.value));
            if (novaPessoa && novaPessoa.idade < 18) {
              setTipo(TipoTransacao.Despesa);
            }
          }}
        >
          <option value="">Selecione uma pessoa</option>
          {pessoas.map((pessoa) => (
            <option key={pessoa.id} value={pessoa.id}>
              {pessoa.nome} ({pessoa.idade} anos)
            </option>
          ))}
        </select>
      </div>

      <div>
        <label htmlFor="descricao">Descrição</label>
        <input
          id="descricao"
          type="text"
          value={descricao}
          onChange={(e) => setDescricao(e.target.value)}
          placeholder="Ex: Conta de luz"
        />
      </div>

      <div>
        <label htmlFor="valor">Valor (R$)</label>
        <input
          id="valor"
          type="number"
          step="0.01"
          min="0.01"
          value={valor}
          onChange={(e) => setValor(e.target.value)}
          placeholder="0,00"
        />
      </div>

      <div>
        <label htmlFor="tipo">Tipo</label>
        <select
          id="tipo"
          value={tipo}
          onChange={(e) => setTipo(Number(e.target.value) as TipoTransacao)}
        >
          <option value={TipoTransacao.Despesa}>Despesa</option>
          {/* Receita fica escondida quando a pessoa selecionada é menor de
              idade, refletindo no front-end a mesma regra aplicada no back-end. */}
          {!pessoaEhMenorDeIdade && (
            <option value={TipoTransacao.Receita}>Receita</option>
          )}
        </select>
        {pessoaEhMenorDeIdade && (
          <small>Pessoa menor de idade: apenas despesas são permitidas.</small>
        )}
      </div>

      {erro && <p style={{ color: 'red' }}>{erro}</p>}
      <button type="submit" disabled={enviando}>
        {enviando ? 'Cadastrando...' : 'Cadastrar'}
      </button>
    </form>
  );
}