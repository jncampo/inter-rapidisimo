import { CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { Component, input, output } from '@angular/core';

import { EnvioDetalle } from '../dominio/envio.modelos';

export type TipoDocumentoImpresion = 'remesa' | 'factura';

/**
 * Formato de impresión de la remesa (guía) o de la factura.
 * La factura se emite SIEMPRE a nombre del remitente (regla de negocio).
 * Se muestra como modal; al imprimir, la hoja de estilos de impresión deja visible solo el documento.
 */
@Component({
  selector: 'app-documento-envio',
  imports: [CurrencyPipe, DatePipe, DecimalPipe],
  templateUrl: './documento-envio.component.html',
})
export class DocumentoEnvioComponent {
  readonly envio = input.required<EnvioDetalle>();
  readonly tipo = input.required<TipoDocumentoImpresion>();
  readonly cerrar = output<void>();

  protected imprimir(): void {
    window.print();
  }
}
