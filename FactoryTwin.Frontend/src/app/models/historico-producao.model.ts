import type { LinhaProducao } from './linha-producao.model';

export interface HistoricoProducao {
  id: number;
  linhaProducaoId: number;
  linhaProducao?: LinhaProducao | null;
  quantidadeProduzida: number;
  quantidadeDefeituosa: number;
  tempoProducaoMinutos: number;
  dataRegistro: string;
  observacoes?: string | null;
}
