import { ConfiguracionTarifa } from './envio.modelos';
import { calcularVolumen, preliquidar } from './liquidacion';

const config: ConfiguracionTarifa = {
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

describe('preliquidar (escenarios del enunciado)', () => {
  it('Ejemplo 1: 4 kg, $80.000 → $54.085,50', () => {
    expect(preliquidar(config, 4, 80000)?.total).toBe(54085.5);
  });

  it('Ejemplo 2: 8 kg, $600.000 → $62.207,25', () => {
    expect(preliquidar(config, 8, 600000)?.total).toBe(62207.25);
  });

  it('Ejemplo 3: 15 kg, $1.200.000 → $80.444', () => {
    expect(preliquidar(config, 15, 1200000)?.total).toBe(80444);
  });

  it('bloquea valores declarados por encima del tope', () => {
    expect(preliquidar(config, 4, 1500001)).toBeNull();
  });

  it('calcula el volumen en m³', () => {
    expect(calcularVolumen(1.5, 1, 0.9)).toBe(1.35);
  });
});
