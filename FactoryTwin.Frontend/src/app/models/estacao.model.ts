import type { LinhaProducao } from './linha-producao.model';
import type { Maquina } from './maquina.model';

export interface Estacao {
  id: number;
  nome: string;
  descricao?: string | null;
  linhaProducaoId: number;
  linhaProducao?: LinhaProducao | null;
  ativa: boolean;
  maquinas?: Maquina[];
}
