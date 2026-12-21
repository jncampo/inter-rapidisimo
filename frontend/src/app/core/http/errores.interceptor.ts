import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';

import { NotificacionService } from '../notificaciones/notificacion.service';
import { mensajeDeError } from './problem-details';

/**
 * Manejo global de errores HTTP: muestra un aviso y re-lanza el error para que
 * cada pantalla pueda además reaccionar (por ejemplo, marcar el formulario).
 * El 401 lo gestiona el authInterceptor (redirección al login).
 */
export const erroresInterceptor: HttpInterceptorFn = (req, next) => {
  const notificaciones = inject(NotificacionService);

  return next(req).pipe(
    catchError((error: unknown) => {
      if (error instanceof HttpErrorResponse && error.status !== 401) {
        notificaciones.error(mensajeDeError(error));
      }
      return throwError(() => error);
    }),
  );
};
