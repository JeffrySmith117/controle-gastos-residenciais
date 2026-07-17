import { useState } from 'react';
import type { FormEvent } from 'react';
import { pessoaService } from '../services/pessoaService';

interface FormPessoaProps {
  aoCriarPessoa: () => void;
}

/**
 * Formulário de cadastro de uma nova pessoa (nome + idade).
 * O Id não aparece aqui porque é gerado automaticamente pelo back-end.
 */
export function FormPessoa({ aoCriarPessoa }: FormPessoaProps) {
  const [nome, setNome] = useState('');
  const [idade, setIdade] = useState('');
  const [enviando, setEnviando] = useState(false);
  const [erro, setErro] = useState<string | null>(null);

  async function handleSubmit(evento: FormEvent) {
    evento.preventDefault();
    setErro(null);

    const idadeNumero = Number(idade);
    if (!nome.trim() || isNaN(idadeNumero) || idadeNumero < 0) {
      setErro('Preencha um nome válido e uma idade válida.');
      return;
    }

    setEnviando(true);
    try {
      await pessoaService.criar({ nome: nome.trim(), idade: idadeNumero });
      setNome('');
      setIdade('');
      aoCriarPessoa();
    } catch (erroRequisicao) {
      setErro('Erro ao cadastrar pessoa. Tente novamente.');
      console.error(erroRequisicao);
    } finally {
      setEnviando(false);
    }
  }

  return (
    <form onSubmit={handleSubmit}>
      <h3>Cadastrar pessoa</h3>
      <div>
        <label htmlFor="nome">Nome</label>
        <input
          id="nome"
          type="text"
          value={nome}
          onChange={(e) => setNome(e.target.value)}
          placeholder="Nome da pessoa"
        />
      </div>
      <div>
        <label htmlFor="idade">Idade</label>
        <input
          id="idade"
          type="number"
          value={idade}
          onChange={(e) => setIdade(e.target.value)}
          placeholder="Idade"
          min={0}
        />
      </div>
      {erro && <p style={{ color: 'red' }}>{erro}</p>}
      <button type="submit" disabled={enviando}>
        {enviando ? 'Cadastrando...' : 'Cadastrar'}
      </button>
    </form>
  );
}