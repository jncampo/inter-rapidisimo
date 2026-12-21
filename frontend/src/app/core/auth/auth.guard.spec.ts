import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { ActivatedRouteSnapshot, provideRouter, Router, RouterStateSnapshot, UrlTree } from '@angular/router';

import { autenticadoGuard, invitadoGuard } from './auth.guard';
import { AuthService } from './auth.service';

describe('guards de autenticación', () => {
  const autenticado = signal(false);

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideRouter([]), { provide: AuthService, useValue: { autenticado } }],
    });
  });

  const ejecutar = (guard: typeof autenticadoGuard, url = '/reportes/ventas') =>
    TestBed.runInInjectionContext(() =>
      guard({} as ActivatedRouteSnapshot, { url } as RouterStateSnapshot),
    );

  describe('autenticadoGuard', () => {
    it('deja pasar con sesión válida', () => {
      autenticado.set(true);
      expect(ejecutar(autenticadoGuard)).toBe(true);
    });

    it('sin sesión redirige al login conservando la URL solicitada', () => {
      autenticado.set(false);
      const resultado = ejecutar(autenticadoGuard, '/reportes/ventas');

      expect(resultado).toBeInstanceOf(UrlTree);
      const router = TestBed.inject(Router);
      expect(router.serializeUrl(resultado as UrlTree)).toBe('/login?returnUrl=%2Freportes%2Fventas');
    });
  });

  describe('invitadoGuard', () => {
    it('muestra el login a quien no tiene sesión', () => {
      autenticado.set(false);
      expect(ejecutar(invitadoGuard)).toBe(true);
    });

    it('envía al inicio a quien ya inició sesión', () => {
      autenticado.set(true);
      const resultado = ejecutar(invitadoGuard);
      expect(TestBed.inject(Router).serializeUrl(resultado as UrlTree)).toBe('/');
    });
  });
});
