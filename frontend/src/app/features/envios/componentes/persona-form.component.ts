import { Component, computed, input, model, signal } from '@angular/core';

import { RestringirEntradaDirective, TipoRestriccion } from '../../../shared/directivas/restringir-entrada.directive';
import { Ciudad, PersonaFormulario, TipoDocumento } from '../dominio/envio.modelos';
import { REGLAS_DOCUMENTO, validarPersona } from '../dominio/validaciones';

/** Bloque reutilizable de datos de remitente o destinatario. Estado bidireccional con model(). */
@Component({
  selector: 'app-persona-form',
  imports: [RestringirEntradaDirective],
  templateUrl: './persona-form.component.html',
})
export class PersonaFormComponent {
  readonly titulo = input.required<string>();
  readonly prefijo = input.required<string>();
  readonly ciudades = input.required<Ciudad[]>();
  readonly tiposDocumento = input.required<TipoDocumento[]>();
  readonly mostrarTodosLosErrores = input(false);

  readonly persona = model.required<PersonaFormulario>();

  private readonly tocados = signal<ReadonlySet<string>>(new Set());

  protected readonly errores = computed(() => validarPersona(this.persona()));

  protected readonly reglaDocumento = computed(() => {
    const tipo = this.persona().tipoDocumento;
    return tipo ? REGLAS_DOCUMENTO[tipo] : null;
  });

  protected readonly restriccionDocumento = computed<TipoRestriccion>(() =>
    this.reglaDocumento()?.soloNumeros ? 'numeros' : 'alfanumerico',
  );

  protected actualizar(campo: keyof PersonaFormulario, evento: Event): void {
    const valor = (evento.target as HTMLInputElement | HTMLSelectElement).value;
    this.persona.update((p) => {
      const siguiente = { ...p, [campo]: valor } as PersonaFormulario;
      // Al cambiar el tipo, el número anterior ya no aplica a la nueva regla de formato.
      if (campo === 'tipoDocumento') siguiente.numeroDocumento = '';
      return siguiente;
    });
  }

  protected tocar(campo: keyof PersonaFormulario): void {
    this.tocados.update((s) => new Set(s).add(campo));
  }

  protected error(campo: keyof PersonaFormulario): string | null {
    const visible = this.mostrarTodosLosErrores() || this.tocados().has(campo);
    return visible ? (this.errores()[campo] ?? null) : null;
  }
}
