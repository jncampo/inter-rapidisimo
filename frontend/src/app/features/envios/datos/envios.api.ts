import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

import { API_URL } from '../../../core/config/api.config';
import { Ciudad, ConfiguracionTarifa, EnvioDetalle, RegistrarEnvioSolicitud, TipoDocumento } from '../dominio/envio.modelos';

/** Adaptador HTTP del dominio de envíos (el único lugar que conoce las URLs del backend). */
@Injectable({ providedIn: 'root' })
export class EnviosApi {
  private readonly http = inject(HttpClient);
  private readonly api = inject(API_URL);

  registrar(solicitud: RegistrarEnvioSolicitud): Observable<EnvioDetalle> {
    return this.http.post<EnvioDetalle>(`${this.api}/envios`, solicitud);
  }

  listar(): Observable<EnvioDetalle[]> {
    return this.http.get<EnvioDetalle[]>(`${this.api}/envios`);
  }

  configuracionTarifas(): Observable<ConfiguracionTarifa> {
    return this.http.get<ConfiguracionTarifa>(`${this.api}/configuracion/tarifas`);
  }

  ciudades(): Observable<Ciudad[]> {
    return this.http.get<Ciudad[]>(`${this.api}/catalogos/ciudades`);
  }

  tiposDocumento(): Observable<TipoDocumento[]> {
    return this.http.get<TipoDocumento[]>(`${this.api}/catalogos/tipos-documento`);
  }
}
