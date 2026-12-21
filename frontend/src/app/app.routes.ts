import { Routes } from '@angular/router';

import { autenticadoGuard, invitadoGuard } from './core/auth/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [invitadoGuard],
    loadComponent: () => import('./features/auth/login.page').then((m) => m.LoginPage),
    title: 'Iniciar sesión · Inter Rapidísimo',
  },
  {
    path: '',
    canActivate: [autenticadoGuard],
    loadComponent: () => import('./core/layout/shell.component').then((m) => m.ShellComponent),
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'envios/nuevo' },
      {
        path: 'envios/nuevo',
        loadComponent: () =>
          import('./features/envios/paginas/registro-envio.page').then((m) => m.RegistroEnvioPage),
        title: 'Registrar envío · Inter Rapidísimo',
      },
      {
        path: 'reportes/ventas',
        loadComponent: () =>
          import('./features/reportes/reporte-ventas.page').then((m) => m.ReporteVentasPage),
        title: 'Reporte de ventas · Inter Rapidísimo',
      },
    ],
  },
  { path: '**', redirectTo: '' },
];
