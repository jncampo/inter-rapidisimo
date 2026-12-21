import { Injectable, signal } from '@angular/core';

export interface Notificacion {
  id: number;
  tipo: 'exito' | 'error' | 'info';
  texto: string;
}

@Injectable({ providedIn: 'root' })
export class NotificacionService {
  private secuencia = 0;
  private readonly _items = signal<Notificacion[]>([]);
  readonly items = this._items.asReadonly();

  exito(texto: string): void { this.agregar('exito', texto); }
  error(texto: string): void { this.agregar('error', texto); }
  info(texto: string): void { this.agregar('info', texto); }

  cerrar(id: number): void {
    this._items.update((lista) => lista.filter((n) => n.id !== id));
  }

  private agregar(tipo: Notificacion['tipo'], texto: string): void {
    const id = ++this.secuencia;
    this._items.update((lista) => [...lista, { id, tipo, texto }]);
    setTimeout(() => this.cerrar(id), 6000);
  }
}
