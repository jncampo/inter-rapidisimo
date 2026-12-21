import { ComponentFixture, TestBed } from '@angular/core/testing';
import { vi } from 'vitest';

import { envioPrueba, proveerRegionColombia } from '../../../testing/datos-prueba';
import { DocumentoEnvioComponent } from './documento-envio.component';

describe('DocumentoEnvioComponent (impresión de remesa y factura)', () => {
  let fixture: ComponentFixture<DocumentoEnvioComponent>;

  beforeEach(() => TestBed.configureTestingModule({ providers: proveerRegionColombia() }));

  function crear(tipo: 'remesa' | 'factura') {
    fixture = TestBed.createComponent(DocumentoEnvioComponent);
    fixture.componentRef.setInput('envio', envioPrueba(1000001));
    fixture.componentRef.setInput('tipo', tipo);
    fixture.detectChanges();
  }

  const texto = () => (fixture.nativeElement as HTMLElement).textContent ?? '';

  it('remesa: incluye número, remitente, destinatario, ciudades, direcciones, peso, volumen y valor declarado', () => {
    crear('remesa');
    const t = texto();
    expect(t).toContain('Remesa / Guía de transporte');
    expect(t).toContain('1000001');
    expect(t).toContain('María Peña');
    expect(t).toContain('Carlos Rodríguez');
    expect(t).toContain('Bogotá D.C.');
    expect(t).toContain('Medellín');
    expect(t).toContain('Cra 7 # 45-10');
    expect(t).toContain('Calle 10 # 43A-20');
    expect(t).toContain('8 kg');
    expect(t).toContain('0,1 m³');
    expect(t).toMatch(/600\.000/);
  });

  it('factura: siempre a nombre del remitente, con valor bruto, IVA y total', () => {
    crear('factura');
    const t = texto();
    expect(t).toContain('Factura de venta');
    expect(t).toContain('FV-1000001');
    expect(t).toContain('Facturado a (remitente)');
    expect(t).toContain('María Peña');
    expect(t).toMatch(/52\.275,00/);
    expect(t).toMatch(/9\.932,25/);
    expect(t).toMatch(/62\.207,25/);
  });

  it('"Imprimir" llama a window.print()', () => {
    const imprimir = vi.spyOn(window, 'print').mockImplementation(() => undefined);
    crear('factura');
    const boton = Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('button'))
      .find((b) => b.textContent?.trim() === 'Imprimir') as HTMLButtonElement;
    boton.click();
    expect(imprimir).toHaveBeenCalled();
    imprimir.mockRestore();
  });

  it('"Cerrar" emite el evento cerrar', () => {
    crear('remesa');
    let cerrado = false;
    fixture.componentInstance.cerrar.subscribe(() => (cerrado = true));
    const boton = Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('button'))
      .find((b) => b.textContent?.trim() === 'Cerrar') as HTMLButtonElement;
    boton.click();
    expect(cerrado).toBe(true);
  });
});
