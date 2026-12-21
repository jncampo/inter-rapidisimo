import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, input, signal } from '@angular/core';
import { Router } from '@angular/router';

import { AuthService } from '../../core/auth/auth.service';
import { mensajeDeError } from '../../core/http/problem-details';

/** HU-01: inicio de sesión. */
@Component({
  selector: 'app-login',
  templateUrl: './login.page.html',
})
export class LoginPage {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  /** Query params enlazados automáticamente (withComponentInputBinding). */
  readonly motivo = input<string>();
  readonly returnUrl = input<string>();

  protected readonly usuario = signal('');
  protected readonly contrasena = signal('');
  protected readonly enviando = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly puedeEnviar = computed(
    () => this.usuario().trim().length > 0 && this.contrasena().length > 0 && !this.enviando(),
  );

  protected escribir(campo: 'usuario' | 'contrasena', evento: Event): void {
    const valor = (evento.target as HTMLInputElement).value;
    (campo === 'usuario' ? this.usuario : this.contrasena).set(valor);
    this.error.set(null);
  }

  protected ingresar(): void {
    if (!this.puedeEnviar()) return;
    this.enviando.set(true);

    this.auth.iniciarSesion(this.usuario().trim(), this.contrasena()).subscribe({
      next: () => void this.router.navigateByUrl(this.returnUrl() || '/'),
      error: (e: unknown) => {
        this.enviando.set(false);
        this.error.set(
          e instanceof HttpErrorResponse && e.status === 401 ? 'Usuario o contraseña incorrectos.' : mensajeDeError(e),
        );
      },
    });
  }
}
