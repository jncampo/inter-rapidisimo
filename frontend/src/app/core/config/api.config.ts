import { InjectionToken } from '@angular/core';

/** URL base de la API. Se inyecta (no se importa como constante) para poder sobrescribirla en pruebas o por ambiente. */
export const API_URL = new InjectionToken<string>('API_URL', {
  providedIn: 'root',
  factory: () => 'http://localhost:5080/api',
});
