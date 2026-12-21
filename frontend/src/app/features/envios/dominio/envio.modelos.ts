export type CodigoTipoDocumento = 'CC' | 'CE' | 'NIT' | 'PA';

export interface TipoDocumento {
  codigo: CodigoTipoDocumento;
  nombre: string;
}

export interface Ciudad {
  codigoDane: string;
  nombre: string;
  departamento: string;
}

export interface RangoRecargo {
  codigo: string;
  valorDesde: number;
  valorHasta: number;
  porcentaje: number;
}

/** Parámetros vigentes (GET /api/configuracion/tarifas). Nada está quemado en el frontend. */
export interface ConfiguracionTarifa {
  tarifaBase: number;
  pesoBaseKg: number;
  valorKgAdicional: number;
  topeValorDeclarado: number;
  volumenMaximoM3: number;
  porcentajeIva: number;
  rangos: RangoRecargo[];
}

// ---------- Estado del formulario (texto tal como lo escribe el usuario) ----------

export interface PersonaFormulario {
  tipoDocumento: CodigoTipoDocumento | '';
  numeroDocumento: string;
  primerNombre: string;
  segundoNombre: string;
  primerApellido: string;
  segundoApellido: string;
  ciudadDane: string;
  direccion: string;
  telefono: string;
}

export interface PaqueteFormulario {
  largoM: string;
  anchoM: string;
  altoM: string;
  pesoKg: string;
  valorDeclarado: string;
}

export const personaVacia = (): PersonaFormulario => ({
  tipoDocumento: 'CC',
  numeroDocumento: '',
  primerNombre: '',
  segundoNombre: '',
  primerApellido: '',
  segundoApellido: '',
  ciudadDane: '',
  direccion: '',
  telefono: '',
});

export const paqueteVacio = (): PaqueteFormulario => ({
  largoM: '',
  anchoM: '',
  altoM: '',
  pesoKg: '',
  valorDeclarado: '',
});

// ---------- Contratos HTTP ----------

export interface PersonaSolicitud {
  tipoDocumento: string;
  numeroDocumento: string;
  primerNombre: string;
  segundoNombre: string | null;
  primerApellido: string;
  segundoApellido: string | null;
  ciudadDane: string;
  direccion: string;
  telefono: string;
}

export interface RegistrarEnvioSolicitud {
  remitente: PersonaSolicitud;
  destinatario: PersonaSolicitud;
  paquete: { largoM: number; anchoM: number; altoM: number; pesoKg: number; valorDeclarado: number };
}

export interface PersonaDetalle {
  tipoDocumento: string;
  numeroDocumento: string;
  primerNombre: string;
  segundoNombre: string | null;
  primerApellido: string;
  segundoApellido: string | null;
  nombreCompleto: string;
  ciudadDane: string;
  ciudadNombre: string;
  departamento: string;
  direccion: string;
  telefono: string;
}

export interface EnvioDetalle {
  numeroRemesa: number;
  fechaCreacionUtc: string;
  remitente: PersonaDetalle;
  destinatario: PersonaDetalle;
  paquete: { largoM: number; anchoM: number; altoM: number; volumenM3: number; pesoKg: number; valorDeclarado: number };
  liquidacion: {
    valorBruto: number;
    porcentajeRecargo: number;
    cargoValorDeclarado: number;
    subtotal: number;
    porcentajeIva: number;
    valorIva: number;
    total: number;
  };
}
