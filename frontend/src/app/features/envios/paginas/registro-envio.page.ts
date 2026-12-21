import { CurrencyPipe, DecimalPipe } from '@angular/common';
import { Component, computed, effect, ElementRef, inject, signal, viewChild } from '@angular/core';
import { forkJoin } from 'rxjs';

import { mensajeDeError } from '../../../core/http/problem-details';
import { NotificacionService } from '../../../core/notificaciones/notificacion.service';
import { RestringirEntradaDirective } from '../../../shared/directivas/restringir-entrada.directive';
import { DocumentoEnvioComponent, TipoDocumentoImpresion } from '../componentes/documento-envio.component';
import { PersonaFormComponent } from '../componentes/persona-form.component';
import { EnviosApi } from '../datos/envios.api';
import {
  Ciudad,
  ConfiguracionTarifa,
  EnvioDetalle,
  PaqueteFormulario,
  PersonaFormulario,
  PersonaSolicitud,
  RegistrarEnvioSolicitud,
  TipoDocumento,
  paqueteVacio,
  personaVacia,
} from '../dominio/envio.modelos';
import { calcularVolumen, preliquidar } from '../dominio/liquidacion';
import { aNumeroPositivo, sinErrores, validarPaquete, validarPersona } from '../dominio/validaciones';

/** HU-02, HU-03 y HU-04: captura, liquidación reactiva y confirmación de la venta. */
@Component({
  selector: 'app-registro-envio',
  host: { '(window:focus)': 'recargarTarifas()' },
  imports: [PersonaFormComponent, RestringirEntradaDirective, DocumentoEnvioComponent, CurrencyPipe, DecimalPipe],
  templateUrl: './registro-envio.page.html',
})
export class RegistroEnvioPage {
  private readonly api = inject(EnviosApi);
  private readonly notificaciones = inject(NotificacionService);

  // ---------- Catálogos y parámetros (desde BD vía API) ----------
  protected readonly ciudades = signal<Ciudad[]>([]);
  protected readonly tiposDocumento = signal<TipoDocumento[]>([]);
  protected readonly config = signal<ConfiguracionTarifa | null>(null);
  protected readonly errorCarga = signal<string | null>(null);

  // ---------- Estado del formulario ----------
  protected readonly remitente = signal<PersonaFormulario>(personaVacia());
  protected readonly destinatario = signal<PersonaFormulario>(personaVacia());
  protected readonly paquete = signal<PaqueteFormulario>(paqueteVacio());
  protected readonly intentoEnviar = signal(false);
  protected readonly enviando = signal(false);
  protected readonly errorServidor = signal<string | null>(null);

  // ---------- Resultado ----------
  protected readonly envioRegistrado = signal<EnvioDetalle | null>(null);
  protected readonly documentoAbierto = signal<TipoDocumentoImpresion | null>(null);

  // ---------- Derivados (recalculados automáticamente con computed) ----------
  protected readonly numeros = computed(() => {
    const p = this.paquete();
    return {
      largo: aNumeroPositivo(p.largoM),
      ancho: aNumeroPositivo(p.anchoM),
      alto: aNumeroPositivo(p.altoM),
      peso: aNumeroPositivo(p.pesoKg),
      valor: aNumeroPositivo(p.valorDeclarado),
    };
  });

  protected readonly volumenM3 = computed(() => {
    const { largo, ancho, alto } = this.numeros();
    return largo && ancho && alto ? calcularVolumen(largo, ancho, alto) : null;
  });

  protected readonly erroresPaquete = computed(() => validarPaquete(this.paquete(), this.volumenM3(), this.config()));

  protected readonly preliquidacion = computed(() => {
    const cfg = this.config();
    const { peso, valor } = this.numeros();
    if (!cfg || !peso || !valor || this.erroresPaquete().volumen) return null;
    return preliquidar(cfg, peso, valor);
  });

  protected readonly ventaBloqueada = computed(() => {
    const e = this.erroresPaquete();
    return e.volumen ?? (e.valorDeclarado?.startsWith('Supera') ? e.valorDeclarado : null);
  });

  protected readonly formularioValido = computed(
    () =>
      sinErrores(validarPersona(this.remitente())) &&
      sinErrores(validarPersona(this.destinatario())) &&
      sinErrores(this.erroresPaquete()),
  );

  private readonly panelConfirmacion = viewChild<ElementRef<HTMLElement>>('confirmacion');

  constructor() {
    this.cargarDatos();

    // Al confirmarse la venta, lleva la vista al número de remesa.
    effect(() => {
      if (this.envioRegistrado()) {
        this.panelConfirmacion()?.nativeElement.scrollIntoView({ behavior: 'smooth', block: 'start' });
      }
    });
  }

  protected cargarDatos(): void {
    this.errorCarga.set(null);
    forkJoin({
      config: this.api.configuracionTarifas(),
      ciudades: this.api.ciudades(),
      tipos: this.api.tiposDocumento(),
    }).subscribe({
      next: ({ config, ciudades, tipos }) => {
        this.config.set(config);
        this.ciudades.set(ciudades);
        this.tiposDocumento.set(tipos);
      },
      error: (e: unknown) => this.errorCarga.set(mensajeDeError(e)),
    });
  }

  /**
   * Vuelve a leer los parámetros de BD (al regresar a la pestaña y tras cada venta),
   * para que un cambio hecho directamente en la base se refleje en el pre-cálculo sin recargar la página.
   */
  protected recargarTarifas(): void {
    this.api.configuracionTarifas().subscribe({ next: (config) => this.config.set(config), error: () => undefined });
  }

  protected actualizarPaquete(campo: keyof PaqueteFormulario, evento: Event): void {
    const valor = (evento.target as HTMLInputElement).value;
    this.paquete.update((p) => ({ ...p, [campo]: valor }));
  }

  protected errorPaquete(campo: keyof PaqueteFormulario): string | null {
    const p = this.paquete()[campo];
    return this.intentoEnviar() || p !== '' ? (this.erroresPaquete()[campo] ?? null) : null;
  }

  protected registrar(): void {
    this.intentoEnviar.set(true);
    this.errorServidor.set(null);
    if (!this.formularioValido() || this.enviando()) return;

    this.enviando.set(true);
    this.api.registrar(this.construirSolicitud()).subscribe({
      next: (envio) => {
        const totalEstimado = this.preliquidacion()?.total;
        this.envioRegistrado.set(envio);
        this.notificaciones.exito(`Venta registrada. Remesa N.º ${envio.numeroRemesa}.`);
        if (totalEstimado !== undefined && totalEstimado !== envio.liquidacion.total) {
          this.notificaciones.info('Las tarifas cambiaron en el servidor: se aplicaron los parámetros vigentes.');
        }
        this.enviando.set(false);
        this.recargarTarifas();
      },
      error: (e: unknown) => {
        this.errorServidor.set(mensajeDeError(e));
        this.enviando.set(false);
      },
    });
  }

  protected nuevaVenta(): void {
    this.remitente.set(personaVacia());
    this.destinatario.set(personaVacia());
    this.paquete.set(paqueteVacio());
    this.intentoEnviar.set(false);
    this.errorServidor.set(null);
    this.envioRegistrado.set(null);
    this.documentoAbierto.set(null);
    this.cargarDatos(); // vuelve a leer parámetros: si cambiaron en BD, el pre-cálculo se actualiza
  }

  private construirSolicitud(): RegistrarEnvioSolicitud {
    const n = this.numeros();
    return {
      remitente: aSolicitud(this.remitente()),
      destinatario: aSolicitud(this.destinatario()),
      paquete: { largoM: n.largo!, anchoM: n.ancho!, altoM: n.alto!, pesoKg: n.peso!, valorDeclarado: n.valor! },
    };
  }
}

function aSolicitud(p: PersonaFormulario): PersonaSolicitud {
  const opcional = (v: string) => (v.trim() ? v.trim() : null);
  return {
    tipoDocumento: p.tipoDocumento,
    numeroDocumento: p.numeroDocumento.trim(),
    primerNombre: p.primerNombre.trim(),
    segundoNombre: opcional(p.segundoNombre),
    primerApellido: p.primerApellido.trim(),
    segundoApellido: opcional(p.segundoApellido),
    ciudadDane: p.ciudadDane,
    direccion: p.direccion.trim(),
    telefono: p.telefono,
  };
}
