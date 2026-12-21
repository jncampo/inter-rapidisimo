import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';

import { API_URL } from '../config/api.config';
import { authInterceptor } from './auth.interceptor';
import { AuthService } from './auth.service';

describe('authInterceptor', () => {
  const API = 'http://api.prueba/api';
  let http: HttpClient;
  let backend: HttpTestingController;
  const token = signal<string | null>('token-jwt');
  const authFalso = { token, cerrarSesion: vi.fn() };

  beforeEach(() => {
    token.set('token-jwt');
    authFalso.cerrarSesion.mockClear();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
        { provide: API_URL, useValue: API },
        { provide: AuthService, useValue: authFalso },
      ],
    });
    http = TestBed.inject(HttpClient);
    backend = TestBed.inject(HttpTestingController);
  });

  afterEach(() => backend.verify());

  it('adjunta Authorization: Bearer a las peticiones hacia la API', () => {
    http.get(`${API}/envios`).subscribe();
    const req = backend.expectOne(`${API}/envios`);
    expect(req.request.headers.get('Authorization')).toBe('Bearer token-jwt');
    req.flush([]);
  });

  it('no adjunta el token en el login', () => {
    http.post(`${API}/auth/login`, {}).subscribe();
    const req = backend.expectOne(`${API}/auth/login`);
    expect(req.request.headers.has('Authorization')).toBe(false);
    req.flush({});
  });

  it('no envía el token a dominios externos', () => {
    http.get('https://otro-sitio.com/datos').subscribe();
    const req = backend.expectOne('https://otro-sitio.com/datos');
    expect(req.request.headers.has('Authorization')).toBe(false);
    req.flush({});
  });

  it('no adjunta el header si no hay sesión', () => {
    token.set(null);
    http.get(`${API}/envios`).subscribe();
    const req = backend.expectOne(`${API}/envios`);
    expect(req.request.headers.has('Authorization')).toBe(false);
    req.flush([]);
  });

  it('ante un 401 de la API cierra la sesión como expirada y re-lanza el error', () => {
    let estado = 0;
    http.get(`${API}/envios`).subscribe({ error: (e) => (estado = e.status) });
    backend.expectOne(`${API}/envios`).flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(authFalso.cerrarSesion).toHaveBeenCalledWith('expirada');
    expect(estado).toBe(401);
  });

  it('un 401 del login (credenciales erradas) NO cierra sesión', () => {
    http.post(`${API}/auth/login`, {}).subscribe({ error: () => undefined });
    backend.expectOne(`${API}/auth/login`).flush(null, { status: 401, statusText: 'Unauthorized' });
    expect(authFalso.cerrarSesion).not.toHaveBeenCalled();
  });
});
