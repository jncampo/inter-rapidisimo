import { CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';

import { mensajeDeError } from '../../core/http/problem-details';
import { DocumentoEnvioComponent, TipoDocumentoImpresion } from '../envios/componentes/documento-envio.component';
import { EnviosApi } from '../envios/datos/envios.api';
import { EnvioDetalle } from '../envios/dominio/envio.modelos';

/** HU-05: grid de ventas con reimpresión de guía y factura. */
@Component({
  selector: 'app-reporte-ventas',
  imports: [DocumentoEnvioComponent, CurrencyPipe, DatePipe, DecimalPipe],
  templateUrl: './reporte-ventas.page.html',
})
export class ReporteVentasPage {
  private readonly api = inject(EnviosApi);

  protected readonly ventas = signal<EnvioDetalle[]>([]);
  protected readonly cargando = signal(true);
  protected readonly error = signal<string | null>(null);
  protected readonly filtro = signal('');
  protected readonly seleccion = signal<{ envio: EnvioDetalle; tipo: TipoDocumentoImpresion } | null>(null);

  protected readonly ventasFiltradas = computed(() => {
    const texto = this.filtro().trim().toLowerCase();
    if (!texto) return this.ventas();
    return this.ventas().filter(
      (v) =>
        v.numeroRemesa.toString().includes(texto) ||
        v.remitente.ciudadNombre.toLowerCase().includes(texto) ||
        v.destinatario.ciudadNombre.toLowerCase().includes(texto) ||
        v.remitente.nombreCompleto.toLowerCase().includes(texto),
    );
  });

  protected readonly totalVendido = computed(() =>
    this.ventasFiltradas().reduce((suma, v) => suma + v.liquidacion.total, 0),
  );

  constructor() {
    this.cargar();
  }

  protected cargar(): void {
    this.cargando.set(true);
    this.error.set(null);
    this.api.listar().subscribe({
      next: (ventas) => {
        this.ventas.set(ventas);
        this.cargando.set(false);
      },
      error: (e: unknown) => {
        this.error.set(mensajeDeError(e));
        this.cargando.set(false);
      },
    });
  }

  protected filtrar(evento: Event): void {
    this.filtro.set((evento.target as HTMLInputElement).value);
  }
}
