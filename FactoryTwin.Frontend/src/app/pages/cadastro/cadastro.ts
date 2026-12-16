import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Autenticacao } from '../../services/autenticacao';
import { CadastroUsuarioDTO } from '../../models/cadastro.model';

@Component({
  selector: 'app-cadastro',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './cadastro.html',
  styleUrl: './cadastro.css',
})
export class Cadastro {
  private autenticacao = inject(Autenticacao);
  private router = inject(Router);

  nome = '';
  email = '';
  senha = '';
  confirmarSenha = '';

  carregando = false;
  mensagemErro = '';
  mostrarSenha = false;
  avisoPrivacidadeAceito = false;

  cadastrar(): void {
    this.mensagemErro = '';

    if (!this.avisoPrivacidadeAceito) {
      this.mensagemErro = 'Confirme a leitura do aviso de privacidade para continuar.';
      return;
    }

    if (!this.nome.trim() || !this.email.trim() || !this.senha || !this.confirmarSenha) {
      this.mensagemErro = 'Preencha todos os campos.';
      return;
    }

    if (this.senha.length < 8) {
      this.mensagemErro = 'A senha deve possuir pelo menos 8 caracteres.';
      return;
    }

    if (this.senha !== this.confirmarSenha) {
      this.mensagemErro = 'As senhas não coincidem.';
      return;
    }

    const dados: CadastroUsuarioDTO = {
      nome: this.nome.trim(),
      email: this.email.trim(),
      senha: this.senha
    };

    this.carregando = true;

    this.autenticacao.cadastro(dados).subscribe({
      next: () => {
        this.autenticacao.login({
          email: dados.email,
          senha: dados.senha
        }).subscribe({
          next: () => {
            this.carregando = false;
            this.router.navigate(['/dashboard']);
          },
          error: () => {
            this.carregando = false;
            this.mensagemErro =
              'Conta criada, mas não foi possível entrar automaticamente. Faça login.';
          }
        });
      },
      error: (erro) => {
        this.carregando = false;
        this.mensagemErro =
          erro.error?.mensagem || 'Não foi possível realizar o cadastro.';
      }
    });
  }
}
