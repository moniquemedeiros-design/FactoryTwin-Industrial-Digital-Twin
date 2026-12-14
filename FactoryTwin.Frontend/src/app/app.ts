import { Component, inject, OnInit } from '@angular/core';
import {
  NavigationEnd,
  Router,
  RouterLink,
  RouterLinkActive,
  RouterOutlet
} from '@angular/router';
import { filter } from 'rxjs';
import { Autenticacao } from './services/autenticacao';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  private router = inject(Router);
  private autenticacao = inject(Autenticacao);

  mostrarLayout = true;
  menuRecolhido = false;

  ngOnInit(): void {
    this.atualizarLayout(this.router.url);

    this.router.events
      .pipe(filter(event => event instanceof NavigationEnd))
      .subscribe(event => {
        this.atualizarLayout(
          (event as NavigationEnd).urlAfterRedirects
        );
      });
  }

  private atualizarLayout(url: string): void {
    const rota = url.split('?')[0].split('#')[0];

    this.mostrarLayout =
      rota !== '/login' && rota !== '/cadastro';
  }

  alternarMenu(): void {
    this.menuRecolhido = !this.menuRecolhido;
  }

  sair(): void {
    this.autenticacao.logout();
    this.router.navigate(['/login']);
  }
}
