import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

import { Autenticacao } from '../../services/autenticacao';
import { LoginDTO } from '../../models/login.model';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  private autenticacao = inject(Autenticacao);
  private router = inject(Router);

  email = '';
  senha = '';
  carregando = false;
  mensagemErro = '';
  mostrarSenha = false;
  avisoPrivacidadeAceito = false;

  entrar(): void {
    this.mensagemErro = '';

    if (!this.avisoPrivacidadeAceito) {
      this.mensagemErro = 'Confirme a leitura do aviso de privacidade para continuar.';
      return;
    }

    if (!this.email.trim() || !this.senha) {
      this.mensagemErro = 'Preencha o e-mail e a senha.';
      return;
    }

    const dados: LoginDTO = {
      email: this.email.trim(),
      senha: this.senha
    };

    this.carregando = true;

    this.autenticacao.login(dados).subscribe({
      next: () => {
        this.carregando = false;
        this.router.navigate(['/dashboard']);
      },
      error: (erro) => {
        this.carregando = false;
        this.mensagemErro =
          erro.error?.mensagem ||
          'Não foi possível entrar. Verifique suas credenciais.';
      }
    });
  }
}
