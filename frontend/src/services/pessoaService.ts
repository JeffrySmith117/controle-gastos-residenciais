import { api } from './api';
import type { Pessoa, CriarPessoaInput } from '../types';

/**
 * Funções de acesso à API para o recurso Pessoa.
 * Isolar essas chamadas aqui (em vez de espalhar axios.get/post pelos
 * componentes) facilita reaproveitar a lógica e trocar a implementação
 * depois, se necessário, sem mexer na interface visual.
 */
export const pessoaService = {
  async listar(): Promise<Pessoa[]> {
    const response = await api.get<Pessoa[]>('/Pessoas');
    return response.data;
  },

  async criar(dados: CriarPessoaInput): Promise<Pessoa> {
    const response = await api.post<Pessoa>('/Pessoas', dados);
    return response.data;
  },

  async deletar(id: number): Promise<void> {
    await api.delete(`/Pessoas/${id}`);
  },
};