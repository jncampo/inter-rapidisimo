import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';

import { NotificacionService } from '../notificaciones/notificacion.service';
import { erroresInterceptor } from './errores.interceptor';

describe('erroresInterceptor', () => {
  let http: HttpClient;
  let backend: HttpTestingController;
  const notificaciones = { error: vi.fn() };

  beforeEach(() => {
    notificaciones.error.mockClear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([erroresInterceptor])),
        provideHttpClientTesting(),
        { provide: NotificacionService, useValue: notificaciones },
      ],
    });
    http = TestBed.inject(HttpClient);
    backend = TestBed.inject(HttpTestingController);
  });

  afterEach(() => backend.verify());

  it('muestra el detail del ProblemDetails ante un 422 y re-lanza el error', () => {
    let recibido = 0;
    http.post('/api/envios', {}).subscribe({ error: (e) => (recibido = e.status) });
    backend.expectOne('/api/envios').flush(
      { status: 422, title: 'Regla de negocio incumplida', detail: 'Venta bloqueada: el volumen supera el límite.' },
      { status: 422, statusText: 'Unprocessable Entity' },
    );

    expect(notificaciones.error).toHaveBeenCalledWith('Venta bloqueada: el volumen supera el límite.');
    expect(recibido).toBe(422);
  });

  it('concatena los mensajes de validación de un 400', () => {
    http.post('/api/envios', {}).subscribe({ error: () => undefined });
    backend.expectOne('/api/envios').flush(
      { status: 400, errors: { 'Remitente.Telefono': ['El teléfono debe tener entre 7 y 10 dígitos.'] } },
      { status: 400, statusText: 'Bad Request' },
    );
    expect(notificaciones.error).toHaveBeenCalledWith('El teléfono debe tener entre 7 y 10 dígitos.');
  });

  it('avisa cuando no hay conexión con el servidor (status 0)', () => {
    http.get('/api/envios').subscribe({ error: () => undefined });
    backend.expectOne('/api/envios').error(new ProgressEvent('error'));
    expect(notificaciones.error).toHaveBeenCalledWith(expect.stringContaining('No hay conexión'));
  });

  it('no muestra aviso ante un 401 (lo gestiona el authInterceptor)', () => {
    http.get('/api/envios').subscribe({ error: () => undefined });
    backend.expectOne('/api/envios').flush(null, { status: 401, statusText: 'Unauthorized' });
    expect(notificaciones.error).not.toHaveBeenCalled();
  });

  it('no interviene en respuestas exitosas', () => {
    http.get('/api/envios').subscribe();
    backend.expectOne('/api/envios').flush([]);
    expect(notificaciones.error).not.toHaveBeenCalled();
  });
});
