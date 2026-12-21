import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';

import { API_URL } from '../config/api.config';
import { AuthService } from './auth.service';

/**
 * Adjunta 'Authorization: Bearer <token>' a las peticiones hacia la API
 * y cierra la sesión automáticamente ante un 401 (token ausente, inválido o expirado).
 */
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const apiUrl = inject(API_URL);

  const esApi = req.url.startsWith(apiUrl);
  const esLogin = req.url.endsWith('/auth/login');
  const token = auth.token();

  const peticion = esApi && token && !esLogin
    ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
    : req;

  return next(peticion).pipe(
    catchError((error: unknown) => {
      if (error instanceof HttpErrorResponse && error.status === 401 && esApi && !esLogin) {
        auth.cerrarSesion('expirada');
      }
      return throwError(() => error);
    }),
  );
};
