import { CodigoTipoDocumento, ConfiguracionTarifa, PaqueteFormulario, PersonaFormulario } from './envio.modelos';

// Mismos patrones que el backend (Domain/Comun/Patrones.cs): se valida en ambos lados.
export const PATRONES = {
  letras: /^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+(?: [A-Za-zÁÉÍÓÚÜÑáéíóúüñ]+)*$/,
  telefono: /^[0-9]{7,10}$/,
  direccion: /^[A-Za-z0-9ÁÉÍÓÚÜÑáéíóúüñ#\-.,° ]+$/,
};

export const REGLAS_DOCUMENTO: Record<CodigoTipoDocumento, { patron: RegExp; ayuda: string; soloNumeros: boolean }> = {
  CC: { patron: /^[0-9]{6,10}$/, ayuda: 'Solo números, de 6 a 10 dígitos', soloNumeros: true },
  CE: { patron: /^[A-Za-z0-9]{6,12}$/, ayuda: 'Alfanumérico, de 6 a 12 caracteres', soloNumeros: false },
  NIT: { patron: /^[0-9]{9,10}$/, ayuda: 'Solo números, 9 o 10 dígitos (sin guion)', soloNumeros: true },
  PA: { patron: /^[A-Za-z0-9]{5,12}$/, ayuda: 'Alfanumérico, de 5 a 12 caracteres', soloNumeros: false },
};

export type ErroresPersona = Partial<Record<keyof PersonaFormulario, string>>;
export type ErroresPaquete = Partial<Record<keyof PaqueteFormulario | 'volumen', string>>;

export function validarPersona(p: PersonaFormulario): ErroresPersona {
  const errores: ErroresPersona = {};

  if (!p.tipoDocumento) {
    errores.tipoDocumento = 'Seleccione el tipo de documento.';
  } else if (!p.numeroDocumento.trim()) {
    errores.numeroDocumento = 'El número de documento es obligatorio.';
  } else if (!REGLAS_DOCUMENTO[p.tipoDocumento].patron.test(p.numeroDocumento.trim())) {
    errores.numeroDocumento = REGLAS_DOCUMENTO[p.tipoDocumento].ayuda + '.';
  }

  nombre(p.primerNombre, true, 'primerNombre', 'El primer nombre', errores);
  nombre(p.segundoNombre, false, 'segundoNombre', 'El segundo nombre', errores);
  nombre(p.primerApellido, true, 'primerApellido', 'El primer apellido', errores);
  nombre(p.segundoApellido, false, 'segundoApellido', 'El segundo apellido', errores);

  if (!p.ciudadDane) errores.ciudadDane = 'Seleccione la ciudad.';

  const direccion = p.direccion.trim();
  if (!direccion) errores.direccion = 'La dirección es obligatoria.';
  else if (!PATRONES.direccion.test(direccion)) errores.direccion = 'Solo letras, números, espacios y # - . , °';

  if (!p.telefono) errores.telefono = 'El teléfono es obligatorio.';
  else if (!PATRONES.telefono.test(p.telefono)) errores.telefono = 'Entre 7 y 10 dígitos, sin espacios.';

  return errores;
}

export function validarPaquete(
  p: PaqueteFormulario,
  volumenM3: number | null,
  config: ConfiguracionTarifa | null,
): ErroresPaquete {
  const errores: ErroresPaquete = {};

  positivo(p.largoM, 'largoM', 'El largo', errores);
  positivo(p.anchoM, 'anchoM', 'El ancho', errores);
  positivo(p.altoM, 'altoM', 'El alto', errores);
  positivo(p.pesoKg, 'pesoKg', 'El peso', errores);
  positivo(p.valorDeclarado, 'valorDeclarado', 'El valor declarado', errores);

  if (config) {
    const valor = Number(p.valorDeclarado);
    if (!errores.valorDeclarado && valor > config.topeValorDeclarado) {
      errores.valorDeclarado = `Supera el tope permitido de ${config.topeValorDeclarado.toLocaleString('es-CO')}.`;
    }
    if (volumenM3 !== null && volumenM3 > config.volumenMaximoM3) {
      errores.volumen = `El volumen (${volumenM3.toLocaleString('es-CO')} m³) supera el máximo de ${config.volumenMaximoM3.toLocaleString('es-CO')} m³.`;
    }
  }

  return errores;
}

export const sinErrores = (errores: object): boolean => Object.keys(errores).length === 0;

/** Convierte un texto numérico a número; null si está vacío o no es un número positivo. */
export function aNumeroPositivo(texto: string): number | null {
  if (!texto.trim()) return null;
  const n = Number(texto);
  return Number.isFinite(n) && n > 0 ? n : null;
}

function nombre(valor: string, obligatorio: boolean, campo: keyof PersonaFormulario, etiqueta: string, errores: ErroresPersona): void {
  const limpio = valor.trim();
  if (!limpio) {
    if (obligatorio) errores[campo] = `${etiqueta} es obligatorio.`;
    return;
  }
  if (!PATRONES.letras.test(limpio)) errores[campo] = `${etiqueta} solo admite letras.`;
}

function positivo(valor: string, campo: keyof PaqueteFormulario, etiqueta: string, errores: ErroresPaquete): void {
  if (!valor.trim()) errores[campo] = `${etiqueta} es obligatorio.`;
  else if (aNumeroPositivo(valor) === null) errores[campo] = `${etiqueta} debe ser mayor que 0.`;
}
