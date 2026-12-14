import type { LinhaProducao } from './linha-producao.model';
import type { Resultado } from './resultado.model';

export interface Simulacao {
  id: number;
  nome: string;
  linhaProducaoId: number;
  linhaProducao?: LinhaProducao | null;
  dataExecucao: string;
  status: string;
  quantidadeProduzida: number;
  duracaoMinutos: number;
  observacoes?: string | null;
  resultados?: Resultado[];
}
