export interface UsuarioAutenticado {
  nombreUsuario: string;
  nombreCompleto: string;
  rol: string;
}

/** Respuesta de POST /api/auth/login */
export interface LoginRespuesta {
  token: string;
  expiraUtc: string;
  usuario: UsuarioAutenticado;
}

export interface Sesion {
  token: string;
  expiraEn: number; // epoch ms
  usuario: UsuarioAutenticado;
}
