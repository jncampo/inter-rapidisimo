import { HttpErrorResponse } from '@angular/common/http';

/** Contrato de error del backend (RFC 7807). */
export interface ProblemDetails {
  type?: string;
  title?: string;
  status?: number;
  detail?: string;
  codigo?: string;
  errors?: Record<string, string[]>;
}

/** Convierte cualquier error HTTP en un mensaje legible para el usuario. */
export function mensajeDeError(error: unknown): string {
  if (!(error instanceof HttpErrorResponse)) return 'Ocurrió un error inesperado.';
  if (error.status === 0) return 'No hay conexión con el servidor. Verifique que la API esté en ejecución.';

  const problema = error.error as ProblemDetails | null;
  const mensajesValidacion = problema?.errors ? Object.values(problema.errors).flat() : [];

  if (mensajesValidacion.length > 0) return mensajesValidacion.join(' ');
  return problema?.detail ?? problema?.title ?? `Error ${error.status}.`;
}
