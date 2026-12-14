
import { Injectable } from '@angular/core';
import { Observable, tap } from 'rxjs';

import { Api } from './api';
import {
  LoginDTO,
  LoginRespostaDTO,
  UsuarioRespostaDTO
} from '../models/login.model';
import { CadastroUsuarioDTO } from '../models/cadastro.model';

@Injectable({
  providedIn: 'root'
})
export class Autenticacao {

  private readonly tokenKey = 'factorytwin_token';

  constructor(private api: Api) {}

  login(dados: LoginDTO): Observable<LoginRespostaDTO> {
    return this.api
      .post<LoginRespostaDTO>('Autenticacao/login', dados)
      .pipe(
        tap(resposta => {
          sessionStorage.setItem(this.tokenKey, resposta.token);
        })
      );
  }

  cadastro(dados: CadastroUsuarioDTO): Observable<UsuarioRespostaDTO> {
    return this.api.post<UsuarioRespostaDTO>(
      'Autenticacao/cadastro',
      dados
    );
  }

  obterToken(): string | null {
    return sessionStorage.getItem(this.tokenKey);
  }

  estaAutenticado(): boolean {
    return !!this.obterToken();
  }

  logout(): void {
    sessionStorage.removeItem(this.tokenKey);
  }
}
