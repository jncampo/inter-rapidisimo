import { Component, inject } from '@angular/core';

import { NotificacionService } from './notificacion.service';

@Component({
  selector: 'app-notificaciones',
  template: `
    <div class="notificaciones no-imprimir" aria-live="polite">
      @for (n of servicio.items(); track n.id) {
        <div class="notificacion" [class]="'notificacion notificacion--' + n.tipo" role="status">
          <span>{{ n.texto }}</span>
          <button type="button" class="notificacion__cerrar" (click)="servicio.cerrar(n.id)" aria-label="Cerrar">×</button>
        </div>
      }
    </div>
  `,
})
export class NotificacionesComponent {
  protected readonly servicio = inject(NotificacionService);
}
