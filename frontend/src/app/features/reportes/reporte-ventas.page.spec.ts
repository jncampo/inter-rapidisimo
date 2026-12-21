import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';

import { envioPrueba } from '../../testing/datos-prueba';
import { EnviosApi } from '../envios/datos/envios.api';
import { ReporteVentasPage } from './reporte-ventas.page';

describe('ReporteVentasPage', () => {
  let fixture: ComponentFixture<ReporteVentasPage>;
  const api = { listar: vi.fn() };

  const ventas = [
    envioPrueba(1000002, {
      destinatario: { ...envioPrueba().destinatario, ciudadNombre: 'Cali' },
      liquidacion: { ...envioPrueba().liquidacion, total: 54085.5 },
    }),
    envioPrueba(1000001),
  ];

  function crear() {
    TestBed.configureTestingModule({ imports: [ReporteVentasPage], providers: [{ provide: EnviosApi, useValue: api }] });
    fixture = TestBed.createComponent(ReporteVentasPage);
    fixture.detectChanges();
  }

  const texto = () => (fixture.nativeElement as HTMLElement).textContent ?? '';
  const filas = () => (fixture.nativeElement as HTMLElement).querySelectorAll('tbody tr');

  it('muestra una fila por venta con guía, origen, destino y acciones', () => {
    api.listar.mockReturnValue(of(ventas));
    crear();

    expect(filas().length).toBe(2);
    expect(texto()).toContain('1000002');
    expect(texto()).toContain('Bogotá D.C.');
    expect(texto()).toContain('Cali');
    expect(texto()).toContain('Imprimir guía');
    expect(texto()).toContain('Imprimir factura');
  });

  it('filtra por número de remesa o ciudad', () => {
    api.listar.mockReturnValue(of(ventas));
    crear();

    const buscador = (fixture.nativeElement as HTMLElement).querySelector('input.buscador') as HTMLInputElement;
    buscador.value = 'cali';
    buscador.dispatchEvent(new Event('input'));
    fixture.detectChanges();

    expect(filas().length).toBe(1);
    expect(texto()).toContain('1000002');
    expect(texto()).not.toContain('1000001');
  });

  it('abre la guía de la fila al pulsar "Imprimir guía"', () => {
    api.listar.mockReturnValue(of(ventas));
    crear();

    const boton = Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('button'))
      .find((b) => b.textContent?.includes('Imprimir guía')) as HTMLButtonElement;
    boton.click();
    fixture.detectChanges();

    expect(texto()).toContain('Remesa / Guía de transporte');
  });

  it('sin ventas muestra el mensaje vacío', () => {
    api.listar.mockReturnValue(of([]));
    crear();
    expect(texto()).toContain('No hay ventas registradas.');
  });

  it('si la API falla muestra el error', () => {
    api.listar.mockReturnValue(throwError(() => new HttpErrorResponse({ status: 0 })));
    crear();
    expect(texto()).toContain('No hay conexión con el servidor');
  });
});
