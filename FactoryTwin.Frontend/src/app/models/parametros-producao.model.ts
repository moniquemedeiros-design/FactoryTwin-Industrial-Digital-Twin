import type { LinhaProducao } from './linha-producao.model';

export interface ParametrosProducao {
  id: number;
  linhaProducaoId: number;
  linhaProducao?: LinhaProducao | null;
  metaProducao: number;
  tempoDisponivelMinutos: number;
  taxaDefeitos: number;
  disponibilidade: number;
  dataAtualizacao: string;
}
