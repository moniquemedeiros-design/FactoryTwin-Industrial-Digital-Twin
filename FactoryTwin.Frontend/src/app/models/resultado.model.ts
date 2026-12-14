import type { Simulacao } from './simulacao.model';

export interface Resultado {
  id: number;
  simulacaoId: number;
  simulacao?: Simulacao | null;
  produtividade: number;
  eficiencia: number;
  tempoMedioProducao: number;
  totalProduzido: number;
  dataRegistro: string;
  observacoes?: string | null;
}
