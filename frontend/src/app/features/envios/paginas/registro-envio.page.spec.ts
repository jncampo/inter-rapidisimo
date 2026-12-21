import { WritableSignal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { vi } from 'vitest';

import { NotificacionService } from '../../../core/notificaciones/notificacion.service';
import { CIUDADES_PRUEBA, CONFIG_PRUEBA, envioPrueba, personaValida, TIPOS_PRUEBA } from '../../../testing/datos-prueba';
import { EnviosApi } from '../datos/envios.api';
import { EnvioDetalle, PaqueteFormulario, PersonaFormulario, RegistrarEnvioSolicitud } from '../dominio/envio.modelos';
import { Preliquidacion } from '../dominio/liquidacion';
import { RegistroEnvioPage } from './registro-envio.page';

/** Vista de prueba de los miembros protegidos del componente (estado basado en signals). */
interface EstadoRegistro {
  remitente: WritableSignal<PersonaFormulario>;
  destinatario: WritableSignal<PersonaFormulario>;
  paquete: WritableSignal<PaqueteFormulario>;
  volumenM3: () => number | null;
  preliquidacion: () => Preliquidacion | null;
  ventaBloqueada: () => string | null;
  formularioValido: () => boolean;
  envioRegistrado: () => EnvioDetalle | null;
  registrar(): void;
}

describe('RegistroEnvioPage', () => {
  let fixture: ComponentFixture<RegistroEnvioPage>;
  let pagina: EstadoRegistro;
  const api = {
    configuracionTarifas: vi.fn(() => of(CONFIG_PRUEBA)),
    ciudades: vi.fn(() => of(CIUDADES_PRUEBA)),
    tiposDocumento: vi.fn(() => of(TIPOS_PRUEBA)),
    registrar: vi.fn((_: RegistrarEnvioSolicitud) => of(envioPrueba())),
  };

  beforeEach(() => {
    Object.values(api).forEach((f) => f.mockClear());
    // jsdom no implementa scrollIntoView (lo usa el effect que lleva a la confirmación).
    Element.prototype.scrollIntoView = vi.fn();

    TestBed.configureTestingModule({
      imports: [RegistroEnvioPage],
      providers: [
        { provide: EnviosApi, useValue: api },
        { provide: NotificacionService, useValue: { exito: vi.fn(), info: vi.fn(), error: vi.fn() } },
      ],
    });
    fixture = TestBed.createComponent(RegistroEnvioPage);
    pagina = fixture.componentInstance as unknown as EstadoRegistro;
    fixture.detectChanges();
  });

  const paquete = (p: Partial<PaqueteFormulario>) =>
    pagina.paquete.set({ largoM: '0.5', anchoM: '0.5', altoM: '0.4', pesoKg: '8', valorDeclarado: '600000', ...p });

  it('carga parámetros y catálogos desde la API al iniciar', () => {
    expect(api.configuracionTarifas).toHaveBeenCalled();
    expect(api.ciudades).toHaveBeenCalled();
    expect(api.tiposDocumento).toHaveBeenCalled();
    expect(fixture.nativeElement.textContent).toContain('Medellín');
  });

  it('pre-calcula reactivamente la liquidación del Ejemplo 2 (computed)', () => {
    paquete({});
    expect(pagina.volumenM3()).toBe(0.1);
    expect(pagina.preliquidacion()).toMatchObject({
      valorBruto: 51000, porcentajeRecargo: 2.5, cargoValorDeclarado: 1275, subtotal: 52275, valorIva: 9932.25, total: 62207.25,
    });
  });

  it('bloquea la venta si el volumen supera el límite', () => {
    paquete({ largoM: '1.5', anchoM: '1', altoM: '0.9' });
    expect(pagina.ventaBloqueada()).toContain('supera el máximo');
    expect(pagina.preliquidacion()).toBeNull();
  });

  it('bloquea la venta si el valor declarado supera el tope', () => {
    paquete({ valorDeclarado: '1500001' });
    expect(pagina.ventaBloqueada()).toContain('Supera el tope');
  });

  it('no llama a la API si el formulario es inválido', () => {
    paquete({});
    pagina.registrar();
    expect(pagina.formularioValido()).toBe(false);
    expect(api.registrar).not.toHaveBeenCalled();
  });

  it('con datos válidos envía la solicitud mapeada y muestra el número de remesa', () => {
    pagina.remitente.set(personaValida({ segundoNombre: '  ' }));
    pagina.destinatario.set(personaValida({ numeroDocumento: '80123456', primerNombre: 'Carlos', ciudadDane: '05001' }));
    paquete({});

    pagina.registrar();
    fixture.detectChanges();

    expect(api.registrar).toHaveBeenCalledTimes(1);
    const solicitud = api.registrar.mock.calls[0][0];
    expect(solicitud.remitente.segundoNombre).toBeNull();          // opcional vacío viaja como null
    expect(solicitud.destinatario.ciudadDane).toBe('05001');
    expect(solicitud.paquete).toEqual({ largoM: 0.5, anchoM: 0.5, altoM: 0.4, pesoKg: 8, valorDeclarado: 600000 });

    expect(pagina.envioRegistrado()?.numeroRemesa).toBe(1000001);
    expect(fixture.nativeElement.textContent).toContain('1000001');
    expect(fixture.nativeElement.textContent).toContain('Imprimir remesa');
    expect(fixture.nativeElement.textContent).toContain('Generar factura');
  });
});
