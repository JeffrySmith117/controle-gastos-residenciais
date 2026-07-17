import axios from 'axios';

/**
 * Instância base do axios apontando para a API .NET.
 * Centralizar a URL base aqui evita repetir "http://localhost:5095" em
 * todos os arquivos que fazem chamadas HTTP.
 */
export const api = axios.create({
  baseURL: 'http://localhost:5095/api',
  headers: {
    'Content-Type': 'application/json',
  },
});