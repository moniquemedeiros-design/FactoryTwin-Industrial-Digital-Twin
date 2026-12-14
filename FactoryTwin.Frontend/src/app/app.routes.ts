
import { Routes } from '@angular/router';

import { Login } from './pages/login/login';
import { Cadastro } from './pages/cadastro/cadastro';
import { Dashboard } from './pages/dashboard/dashboard';
import { LinhaProducao } from './pages/linha-producao/linha-producao';
import { Simulacao } from './pages/simulacao/simulacao';
import { Resultados } from './pages/resultados/resultados';
import { Otimizacao } from './pages/otimizacao/otimizacao';
import { HistoricoProducaoPage } from './pages/historico-producao/historico-producao';

import { Parametros } from './pages/parametros/parametros';
import { authGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },

  { path: 'login', component: Login },
  { path: 'cadastro', component: Cadastro },

  {
    path: 'dashboard',
    component: Dashboard,
    canActivate: [authGuard]
  },
  {
    path: 'linha-producao',
    component: LinhaProducao,
    canActivate: [authGuard]
  },
  {
    path: 'simulacao',
    component: Simulacao,
    canActivate: [authGuard]
  },
  {
    path: 'historico-producao',
    component: HistoricoProducaoPage,
    canActivate: [authGuard]
  },
  {
    path: 'resultados',
    component: Resultados,
    canActivate: [authGuard]
  },
  {
    path: 'otimizacao',
    component: Otimizacao,
    canActivate: [authGuard]
  },

  {
    path: 'parametros',
    component: Parametros,
    canActivate: [authGuard]
  },

  { path: '**', redirectTo: 'login' }
];
