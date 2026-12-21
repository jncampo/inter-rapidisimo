import { ConfiguracionTarifa } from './envio.modelos';

export interface Preliquidacion {
  valorBruto: number;
  porcentajeRecargo: number;
  cargoValorDeclarado: number;
  subtotal: number;
  porcentajeIva: number;
  valorIva: number;
  total: number;
}

/**
 * Pre-cálculo informativo para el operador (HU-03). Usa los parámetros que entrega la API.
 * El valor oficial lo recalcula SIEMPRE el dominio del backend al registrar la venta (cero confianza en el cliente).
 */
export function preliquidar(config: ConfiguracionTarifa, pesoKg: number, valorDeclarado: number): Preliquidacion | null {
  const rango = config.rangos.find((r) => valorDeclarado > r.valorDesde && valorDeclarado <= r.valorHasta);
  if (!rango || valorDeclarado > config.topeValorDeclarado) return null;

  const valorBruto = calcularValorBruto(config, pesoKg);
  const cargoValorDeclarado = redondear((valorBruto * rango.porcentaje) / 100);
  const subtotal = redondear(valorBruto + cargoValorDeclarado);
  const valorIva = redondear((subtotal * config.porcentajeIva) / 100);

  return {
    valorBruto,
    porcentajeRecargo: rango.porcentaje,
    cargoValorDeclarado,
    subtotal,
    porcentajeIva: config.porcentajeIva,
    valorIva,
    total: redondear(subtotal + valorIva),
  };
}

/** Hasta el peso base: tarifa base. Por encima: + valor por cada kilo adicional (la fracción cuenta como kilo completo). */
export function calcularValorBruto(config: ConfiguracionTarifa, pesoKg: number): number {
  if (pesoKg <= config.pesoBaseKg) return config.tarifaBase;
  const kilosAdicionales = Math.ceil(redondear(pesoKg - config.pesoBaseKg, 6));
  return config.tarifaBase + kilosAdicionales * config.valorKgAdicional;
}

export function calcularVolumen(largo: number, ancho: number, alto: number): number {
  return redondear(largo * ancho * alto, 6);
}

function redondear(valor: number, decimales = 2): number {
  const factor = 10 ** decimales;
  return Math.round((valor + Number.EPSILON) * factor) / factor;
}
