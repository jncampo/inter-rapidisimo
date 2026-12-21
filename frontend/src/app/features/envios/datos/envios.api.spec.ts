import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';

import { API_URL } from '../../../core/config/api.config';
import { CIUDADES_PRUEBA, CONFIG_PRUEBA, envioPrueba } from '../../../testing/datos-prueba';
import { RegistrarEnvioSolicitud } from '../dominio/envio.modelos';
import { EnviosApi } from './envios.api';

describe('EnviosApi', () => {
  const API = 'http://api.prueba/api';
  let api: EnviosApi;
  let backend: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), { provide: API_URL, useValue: API }],
    });
    api = TestBed.inject(EnviosApi);
    backend = TestBed.inject(HttpTestingController);
  });

  afterEach(() => backend.verify());

  it('registrar: POST /envios con la solicitud y devuelve el detalle', () => {
    const solicitud = { paquete: { pesoKg: 8 } } as RegistrarEnvioSolicitud;
    let numero = 0;
    api.registrar(solicitud).subscribe((e) => (numero = e.numeroRemesa));

    const req = backend.expectOne(`${API}/envios`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual(solicitud);
    req.flush(envioPrueba(1000001));
    expect(numero).toBe(1000001);
  });

  it('listar: GET /envios', () => {
    let cantidad = 0;
    api.listar().subscribe((v) => (cantidad = v.length));
    const req = backend.expectOne(`${API}/envios`);
    expect(req.request.method).toBe('GET');
    req.flush([envioPrueba(1000002), envioPrueba(1000001)]);
    expect(cantidad).toBe(2);
  });

  it('configuracionTarifas: GET /configuracion/tarifas', () => {
    let iva = 0;
    api.configuracionTarifas().subscribe((c) => (iva = c.porcentajeIva));
    backend.expectOne({ method: 'GET', url: `${API}/configuracion/tarifas` }).flush(CONFIG_PRUEBA);
    expect(iva).toBe(19);
  });

  it('ciudades y tiposDocumento: GET a los catálogos', () => {
    api.ciudades().subscribe();
    api.tiposDocumento().subscribe();
    backend.expectOne({ method: 'GET', url: `${API}/catalogos/ciudades` }).flush(CIUDADES_PRUEBA);
    backend.expectOne({ method: 'GET', url: `${API}/catalogos/tipos-documento` }).flush([]);
  });
});
