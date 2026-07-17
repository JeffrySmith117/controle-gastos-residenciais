import { api } from './api';
import type { ConsultaTotais } from '../types';

/**
 * Função de acesso à API para a consulta de totais.
 */
export const totaisService = {
  async consultar(): Promise<ConsultaTotais> {
    const response = await api.get<ConsultaTotais>('/Totais');
    return response.data;
  },
};