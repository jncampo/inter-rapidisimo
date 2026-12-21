import { HttpClient } from '@angular/common/http';
import { computed, effect, inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, map } from 'rxjs';

import { API_URL } from '../config/api.config';
import { LoginRespuesta, Sesion } from './auth.models';

const CLAVE_SESION = 'ir.sesion';

/**
 * Estado de autenticación basado en Signals.
 * - La sesión vive en un signal (fuente única de verdad).
 * - Un effect la persiste en sessionStorage y programa el cierre automático al vencer el JWT.
 */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly apiUrl = inject(API_URL);

  private readonly sesion = signal<Sesion | null>(this.leerSesionGuardada());

  readonly usuario = computed(() => this.sesion()?.usuario ?? null);
  readonly token = computed(() => this.sesion()?.token ?? null);
  readonly autenticado = computed(() => {
    const s = this.sesion();
    return s !== null && s.expiraEn > Date.now();
  });

  private temporizadorExpiracion?: ReturnType<typeof setTimeout>;

  constructor() {
    effect(() => {
      const sesion = this.sesion();
      clearTimeout(this.temporizadorExpiracion);

      if (!sesion) {
        sessionStorage.removeItem(CLAVE_SESION);
        return;
      }

      sessionStorage.setItem(CLAVE_SESION, JSON.stringify(sesion));
      const restante = sesion.expiraEn - Date.now();
      this.temporizadorExpiracion = setTimeout(() => this.cerrarSesion('expirada'), Math.max(restante, 0));
    });
  }

  iniciarSesion(usuario: string, contrasena: string): Observable<void> {
    return this.http
      .post<LoginRespuesta>(`${this.apiUrl}/auth/login`, { usuario, contrasena })
      .pipe(
        map((r) => {
          this.sesion.set({ token: r.token, expiraEn: Date.parse(r.expiraUtc), usuario: r.usuario });
        }),
      );
  }

  /** Cierra la sesión y lleva al login. Con motivo 'expirada' el login muestra el aviso correspondiente. */
  cerrarSesion(motivo?: 'expirada'): void {
    if (!this.sesion()) return;
    this.sesion.set(null);
    const returnUrl = this.router.url.startsWith('/login') ? undefined : this.router.url;
    void this.router.navigate(['/login'], { queryParams: { motivo, returnUrl } });
  }

  private leerSesionGuardada(): Sesion | null {
    try {
      const crudo = sessionStorage.getItem(CLAVE_SESION);
      if (!crudo) return null;
      const sesion = JSON.parse(crudo) as Sesion;
      return sesion.expiraEn > Date.now() ? sesion : null;
    } catch {
      return null;
    }
  }
}
