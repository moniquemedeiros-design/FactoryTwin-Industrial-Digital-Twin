
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { Autenticacao } from '../services/autenticacao';

export const authGuard: CanActivateFn = () => {
  const autenticacao = inject(Autenticacao);
  const router = inject(Router);

  if (autenticacao.estaAutenticado()) {
    return true;
  }

  return router.createUrlTree(['/login']);
};
