import { Directive, ElementRef, inject, input } from '@angular/core';

export type TipoRestriccion = 'letras' | 'numeros' | 'decimal' | 'alfanumerico' | 'direccion';

/**
 * Patrones de lo que se permite escribir (estado parcial mientras el usuario teclea).
 * La validación completa (obligatoriedad, longitud, formato final) la hace el formulario y luego el backend.
 */
const PERMITIDO: Record<TipoRestriccion, RegExp> = {
  letras: /^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ ]*$/,
  numeros: /^[0-9]*$/,
  decimal: /^[0-9]*(?:\.[0-9]{0,3})?$/,
  alfanumerico: /^[A-Za-z0-9]*$/,
  direccion: /^[A-Za-z0-9ÁÉÍÓÚÜÑáéíóúüñ#\-.,° ]*$/,
};

/**
 * Control estricto de teclado y pegado: bloquea en tiempo real cualquier carácter no permitido
 * antes de que llegue al input (beforeinput + paste), en lugar de borrarlo después.
 *
 * Uso: <input appRestringir="letras">
 */
@Directive({
  selector: 'input[appRestringir]',
  host: {
    '(beforeinput)': 'alEscribir($event)',
    '(paste)': 'alPegar($event)',
  },
})
export class RestringirEntradaDirective {
  readonly appRestringir = input.required<TipoRestriccion>();

  private readonly elemento = inject<ElementRef<HTMLInputElement>>(ElementRef);

  protected alEscribir(evento: Event): void {
    const e = evento as InputEvent;
    if (!e.data || e.inputType.startsWith('delete')) return;
    if (!this.esValido(this.valorResultante(e.data))) e.preventDefault();
  }

  protected alPegar(evento: Event): void {
    const e = evento as ClipboardEvent;
    const texto = e.clipboardData?.getData('text') ?? '';
    if (!this.esValido(this.valorResultante(texto))) e.preventDefault();
  }

  /** Valor que tendría el input si se aceptara el texto en la posición del cursor. */
  private valorResultante(insertado: string): string {
    const input = this.elemento.nativeElement;
    const inicio = input.selectionStart ?? input.value.length;
    const fin = input.selectionEnd ?? inicio;
    return input.value.slice(0, inicio) + insertado + input.value.slice(fin);
  }

  private esValido(valor: string): boolean {
    return PERMITIDO[this.appRestringir()].test(valor);
  }
}
