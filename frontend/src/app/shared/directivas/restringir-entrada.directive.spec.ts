import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RestringirEntradaDirective } from './restringir-entrada.directive';

@Component({
  imports: [RestringirEntradaDirective],
  template: `
    <input id="letras" appRestringir="letras" />
    <input id="numeros" appRestringir="numeros" />
    <input id="decimal" appRestringir="decimal" />
    <input id="direccion" appRestringir="direccion" />
    <input id="alfanumerico" appRestringir="alfanumerico" />
  `,
})
class AnfitrionComponent {}

describe('RestringirEntradaDirective', () => {
  let fixture: ComponentFixture<AnfitrionComponent>;

  beforeEach(() => {
    fixture = TestBed.createComponent(AnfitrionComponent);
    fixture.detectChanges();
  });

  const input = (id: string) => fixture.nativeElement.querySelector(`#${id}`) as HTMLInputElement;

  /** Simula escribir `texto` al final del valor actual y devuelve si el navegador lo dejaría pasar. */
  function escribir(id: string, texto: string, valorActual = ''): boolean {
    const el = input(id);
    el.value = valorActual;
    el.setSelectionRange(valorActual.length, valorActual.length);
    const evento = new InputEvent('beforeinput', { data: texto, inputType: 'insertText', cancelable: true });
    el.dispatchEvent(evento);
    return !evento.defaultPrevented;
  }

  function pegar(id: string, texto: string): boolean {
    const evento = new Event('paste', { cancelable: true });
    Object.defineProperty(evento, 'clipboardData', { value: { getData: () => texto } });
    input(id).dispatchEvent(evento);
    return !evento.defaultPrevented;
  }

  it('letras: acepta tildes, ñ y espacios; bloquea números y símbolos', () => {
    expect(escribir('letras', 'á', 'Mar')).toBe(true);
    expect(escribir('letras', 'ñ', 'Pe')).toBe(true);
    expect(escribir('letras', ' ', 'De')).toBe(true);
    expect(escribir('letras', '3', 'Juan')).toBe(false);
    expect(escribir('letras', '@', 'Ana')).toBe(false);
  });

  it('números: solo dígitos', () => {
    expect(escribir('numeros', '7', '300')).toBe(true);
    expect(escribir('numeros', 'a', '300')).toBe(false);
    expect(escribir('numeros', ' ', '300')).toBe(false);
    expect(escribir('numeros', '-', '300')).toBe(false);
  });

  it('decimal: un solo punto y máximo 3 decimales', () => {
    expect(escribir('decimal', '.', '0')).toBe(true);
    expect(escribir('decimal', '5', '0.')).toBe(true);
    expect(escribir('decimal', '.', '0.5')).toBe(false);
    expect(escribir('decimal', '9', '0.125')).toBe(false);
    expect(escribir('decimal', ',', '0')).toBe(false);
  });

  it('dirección: permite # y -, bloquea otros símbolos', () => {
    expect(escribir('direccion', '#', 'Cra 7 ')).toBe(true);
    expect(escribir('direccion', '-', 'Cra 7 # 45')).toBe(true);
    expect(escribir('direccion', '$', 'Cra 7')).toBe(false);
  });

  it('alfanumérico: letras y números sin espacios', () => {
    expect(escribir('alfanumerico', 'A', 'AB12')).toBe(true);
    expect(escribir('alfanumerico', ' ', 'AB12')).toBe(false);
  });

  it('bloquea pegar texto con caracteres no permitidos', () => {
    expect(pegar('numeros', '3001234567')).toBe(true);
    expect(pegar('numeros', '300 123 4567')).toBe(false);
    expect(pegar('letras', 'María José')).toBe(true);
    expect(pegar('letras', 'María123')).toBe(false);
  });

  it('no interfiere al borrar', () => {
    const el = input('numeros');
    el.value = '123';
    const evento = new InputEvent('beforeinput', { inputType: 'deleteContentBackward', cancelable: true });
    el.dispatchEvent(evento);
    expect(evento.defaultPrevented).toBe(false);
  });
});
