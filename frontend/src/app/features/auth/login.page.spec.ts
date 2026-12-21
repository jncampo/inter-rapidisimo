import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';

import { AuthService } from '../../core/auth/auth.service';
import { LoginPage } from './login.page';

describe('LoginPage', () => {
  let fixture: ComponentFixture<LoginPage>;
  let router: Router;
  const auth = { iniciarSesion: vi.fn() };

  beforeEach(() => {
    auth.iniciarSesion.mockReset();
    TestBed.configureTestingModule({
      imports: [LoginPage],
      providers: [provideRouter([]), { provide: AuthService, useValue: auth }],
    });
    fixture = TestBed.createComponent(LoginPage);
    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigateByUrl').mockResolvedValue(true);
    fixture.detectChanges();
  });

  const el = () => fixture.nativeElement as HTMLElement;
  const inputs = () => el().querySelectorAll('input');
  const boton = () => el().querySelector('button[type="submit"]') as HTMLButtonElement;

  function escribir(input: HTMLInputElement, valor: string) {
    input.value = valor;
    input.dispatchEvent(new Event('input'));
    fixture.detectChanges();
  }

  function enviar() {
    el().querySelector('form')!.dispatchEvent(new Event('submit'));
    fixture.detectChanges();
  }

  it('deshabilita "Ingresar" hasta escribir usuario y contraseña', () => {
    expect(boton().disabled).toBe(true);
    escribir(inputs()[0], 'operador');
    expect(boton().disabled).toBe(true);
    escribir(inputs()[1], 'Inter2026*');
    expect(boton().disabled).toBe(false);
  });

  it('inicia sesión con el usuario sin espacios y navega a la URL de retorno', () => {
    auth.iniciarSesion.mockReturnValue(of(undefined));
    fixture.componentRef.setInput('returnUrl', '/reportes/ventas');
    escribir(inputs()[0], '  operador  ');
    escribir(inputs()[1], 'Inter2026*');

    enviar();

    expect(auth.iniciarSesion).toHaveBeenCalledWith('operador', 'Inter2026*');
    expect(router.navigateByUrl).toHaveBeenCalledWith('/reportes/ventas');
  });

  it('sin URL de retorno navega al inicio', () => {
    auth.iniciarSesion.mockReturnValue(of(undefined));
    escribir(inputs()[0], 'operador');
    escribir(inputs()[1], 'Inter2026*');
    enviar();
    expect(router.navigateByUrl).toHaveBeenCalledWith('/');
  });

  it('con credenciales erradas (401) muestra el mensaje y no navega', () => {
    auth.iniciarSesion.mockReturnValue(throwError(() => new HttpErrorResponse({ status: 401 })));
    escribir(inputs()[0], 'operador');
    escribir(inputs()[1], 'mala');

    enviar();

    expect(el().textContent).toContain('Usuario o contraseña incorrectos.');
    expect(router.navigateByUrl).not.toHaveBeenCalled();
    expect(boton().disabled).toBe(false);
  });

  it('avisa cuando la sesión expiró', () => {
    fixture.componentRef.setInput('motivo', 'expirada');
    fixture.detectChanges();
    expect(el().textContent).toContain('Su sesión expiró');
  });
});
