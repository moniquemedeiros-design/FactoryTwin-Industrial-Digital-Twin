export interface LoginDTO {
  email: string;
  senha: string;
}

export interface LoginRespostaDTO {
  token: string;
  expiracao: string;
  usuario: UsuarioRespostaDTO;
}

export interface UsuarioRespostaDTO {
  id: number;
  nome: string;
  email: string;
  ativo: boolean;
  dataCadastro: string;
}
