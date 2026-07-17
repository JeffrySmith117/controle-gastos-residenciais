import { useState } from 'react';
import type { Pessoa } from '../types';
import { pessoaService } from '../services/pessoaService';

interface ListaPessoasProps {
  pessoas: Pessoa[];
  aoDeletarPessoa: () => void;
}

/**
 * Exibe a lista de pessoas cadastradas, cada uma com um botão para deletar.
 * Ao deletar, todas as transações da pessoa também são removidas (cascade
 * delete feito pelo back-end) — por isso avisamos isso no botão de confirmação.
 */
export function ListaPessoas({ pessoas, aoDeletarPessoa }: ListaPessoasProps) {
  const [carregandoId, setCarregandoId] = useState<number | null>(null);

  async function handleDeletar(id: number, nome: string) {
    const confirmar = window.confirm(
      `Tem certeza que deseja excluir "${nome}"? Todas as transações dessa pessoa também serão apagadas.`
    );
    if (!confirmar) return;

    setCarregandoId(id);
    try {
      await pessoaService.deletar(id);
      aoDeletarPessoa();
    } catch (erro) {
      alert('Erro ao excluir pessoa. Tente novamente.');
      console.error(erro);
    } finally {
      setCarregandoId(null);
    }
  }

  if (pessoas.length === 0) {
    return <p>Nenhuma pessoa cadastrada ainda.</p>;
  }

  return (
    <ul>
      {pessoas.map((pessoa) => (
        <li key={pessoa.id}>
          <span>
            {pessoa.nome} ({pessoa.idade} anos)
            {pessoa.idade < 18 && ' — menor de idade'}
          </span>
          <button
            onClick={() => handleDeletar(pessoa.id, pessoa.nome)}
            disabled={carregandoId === pessoa.id}
          >
            {carregandoId === pessoa.id ? 'Excluindo...' : 'Excluir'}
          </button>
        </li>
      ))}
    </ul>
  );
}