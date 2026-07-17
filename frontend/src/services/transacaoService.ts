import { api } from './api';
import type { Transacao, CriarTransacaoInput } from '../types';

/**
 * Funções de acesso à API para o recurso Transação.
 * Não há função de deletar/editar aqui, pois o desafio especifica que
 * transações só precisam de criação e listagem.
 */
export const transacaoService = {
  async listar(): Promise<Transacao[]> {
    const response = await api.get<Transacao[]>('/Transacoes');
    return response.data;
  },

  async criar(dados: CriarTransacaoInput): Promise<Transacao> {
    const response = await api.post<Transacao>('/Transacoes', dados);
    return response.data;
  },
};