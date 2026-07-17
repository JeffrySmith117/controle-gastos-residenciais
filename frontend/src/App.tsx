import { useEffect, useState } from 'react';
import type { Pessoa, ConsultaTotais } from './types';
import { pessoaService } from './services/pessoaService';
import { totaisService } from './services/totaisService';
import { FormPessoa } from './components/FormPessoa';
import { ListaPessoas } from './components/ListaPessoas';
import { FormTransacao } from './components/FormTransacao';
import { Totais } from './components/Totais';
import './App.css';

/**
 * Componente raiz da aplicação. Centraliza o estado compartilhado (pessoas
 * e totais) e passa para os componentes filhos via props — uma abordagem
 * simples de "elevar o estado" (lifting state up), adequada para uma
 * aplicação deste tamanho, sem precisar de uma lib de gerenciamento de
 * estado global (Redux, Zustand etc).
 */
function App() {
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [totais, setTotais] = useState<ConsultaTotais | null>(null);
  const [carregando, setCarregando] = useState(true);

  async function carregarDados() {
    try {
      const [pessoasResposta, totaisResposta] = await Promise.all([
        pessoaService.listar(),
        totaisService.consultar(),
      ]);
      setPessoas(pessoasResposta);
      setTotais(totaisResposta);
    } catch (erro) {
      console.error('Erro ao carregar dados:', erro);
    } finally {
      setCarregando(false);
    }
  }

  // Carrega os dados uma vez, assim que o componente é montado.
  useEffect(() => {
    carregarDados();
  }, []);

  if (carregando) {
    return <p>Carregando...</p>;
  }

  return (
    <div className="app">
      <h1>Controle de Gastos Residenciais</h1>

      <section>
        <FormPessoa aoCriarPessoa={carregarDados} />
        <ListaPessoas pessoas={pessoas} aoDeletarPessoa={carregarDados} />
      </section>

      <section>
        <FormTransacao pessoas={pessoas} aoCriarTransacao={carregarDados} />
      </section>

      <section>
        <h2>Totais</h2>
        {totais && <Totais dados={totais} />}
      </section>
    </div>
  );
}

export default App;