import type { Estacao } from './estacao.model';

export interface Maquina {
  id: number;
  nome: string;
  modelo?: string | null;
  fabricante?: string | null;
  status: string;
  estacaoId: number;
  estacao?: Estacao | null;
  dataCadastro: string;
}
