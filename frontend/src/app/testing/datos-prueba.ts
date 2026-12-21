import { Ciudad, ConfiguracionTarifa, EnvioDetalle, PersonaFormulario, TipoDocumento } from '../features/envios/dominio/envio.modelos';

/** Datos compartidos por las pruebas (parámetros del enunciado y Ejemplo 2). */
export const CONFIG_PRUEBA: ConfiguracionTarifa = {
  tarifaBase: 45000,
  pesoBaseKg: 5,
  valorKgAdicional: 2000,
  topeValorDeclarado: 1500000,
  volumenMaximoM3: 1.2,
  porcentajeIva: 19,
  rangos: [
    { codigo: 'RVD_01', valorDesde: 0, valorHasta: 100000, porcentaje: 1 },
    { codigo: 'RVD_02', valorDesde: 100000, valorHasta: 500000, porcentaje: 1.5 },
    { codigo: 'RVD_03', valorDesde: 500000, valorHasta: 750000, porcentaje: 2.5 },
    { codigo: 'RVD_04', valorDesde: 750000, valorHasta: 1000000, porcentaje: 3 },
    { codigo: 'RVD_05', valorDesde: 1000000, valorHasta: 1500000, porcentaje: 4 },
  ],
};

export const CIUDADES_PRUEBA: Ciudad[] = [
  { codigoDane: '11001', nombre: 'Bogotá D.C.', departamento: 'Bogotá D.C.' },
  { codigoDane: '05001', nombre: 'Medellín', departamento: 'Antioquia' },
];

export const TIPOS_PRUEBA: TipoDocumento[] = [
  { codigo: 'CC', nombre: 'Cédula de ciudadanía' },
  { codigo: 'CE', nombre: 'Cédula de extranjería' },
  { codigo: 'NIT', nombre: 'NIT' },
  { codigo: 'PA', nombre: 'Pasaporte' },
];

export function personaValida(cambios: Partial<PersonaFormulario> = {}): PersonaFormulario {
  return {
    tipoDocumento: 'CC',
    numeroDocumento: '1020304050',
    primerNombre: 'María',
    segundoNombre: '',
    primerApellido: 'Peña',
    segundoApellido: '',
    ciudadDane: '11001',
    direccion: 'Cra 7 # 45-10',
    telefono: '3001234567',
    ...cambios,
  };
}

export function envioPrueba(numeroRemesa = 1000001, cambios: Partial<EnvioDetalle> = {}): EnvioDetalle {
  return {
    numeroRemesa,
    fechaCreacionUtc: '2026-12-21T04:06:21Z',
    remitente: {
      tipoDocumento: 'CC', numeroDocumento: '1020304050', primerNombre: 'María', segundoNombre: null,
      primerApellido: 'Peña', segundoApellido: null, nombreCompleto: 'María Peña',
      ciudadDane: '11001', ciudadNombre: 'Bogotá D.C.', departamento: 'Bogotá D.C.',
      direccion: 'Cra 7 # 45-10', telefono: '3001234567',
    },
    destinatario: {
      tipoDocumento: 'CC', numeroDocumento: '80123456', primerNombre: 'Carlos', segundoNombre: null,
      primerApellido: 'Rodríguez', segundoApellido: null, nombreCompleto: 'Carlos Rodríguez',
      ciudadDane: '05001', ciudadNombre: 'Medellín', departamento: 'Antioquia',
      direccion: 'Calle 10 # 43A-20', telefono: '6045551234',
    },
    paquete: { largoM: 0.5, anchoM: 0.5, altoM: 0.4, volumenM3: 0.1, pesoKg: 8, valorDeclarado: 600000 },
    liquidacion: {
      valorBruto: 51000, porcentajeRecargo: 2.5, cargoValorDeclarado: 1275, subtotal: 52275,
      porcentajeIva: 19, valorIva: 9932.25, total: 62207.25,
    },
    ...cambios,
  };
}

// ---------- Configuración regional colombiana (la misma de app.config.ts) ----------
import { registerLocaleData } from '@angular/common';
import localeEsCo from '@angular/common/locales/es-CO';
import { DEFAULT_CURRENCY_CODE, LOCALE_ID, Provider } from '@angular/core';

/** Providers para que los pipes de moneda/número/fecha formateen como en la app (es-CO, COP). */
export function proveerRegionColombia(): Provider[] {
  registerLocaleData(localeEsCo, 'es-CO');
  return [
    { provide: LOCALE_ID, useValue: 'es-CO' },
    { provide: DEFAULT_CURRENCY_CODE, useValue: 'COP' },
  ];
}
