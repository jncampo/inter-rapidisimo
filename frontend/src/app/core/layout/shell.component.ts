import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';

import { AuthService } from '../auth/auth.service';

@Component({
  selector: 'app-shell',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    <header class="barra no-imprimir">
      <div class="barra__marca">Inter <strong>Rapidísimo</strong></div>
      <nav class="barra__nav">
        <a routerLink="/envios/nuevo" routerLinkActive="activo">Registrar envío</a>
        <a routerLink="/reportes/ventas" routerLinkActive="activo">Reporte de ventas</a>
      </nav>
      <div class="barra__usuario">
        <span>{{ auth.usuario()?.nombreCompleto }}</span>
        <button type="button" class="boton boton--secundario" (click)="auth.cerrarSesion()">Salir</button>
      </div>
    </header>
    <main class="contenido">
      <router-outlet />
    </main>
  `,
})
export class ShellComponent {
  protected readonly auth = inject(AuthService);
}
