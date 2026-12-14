export interface LinhaProducao {
  id: number;
  nome: string;
  descricao?: string | null;
  ativa: boolean;
  dataCriacao: string;
}
