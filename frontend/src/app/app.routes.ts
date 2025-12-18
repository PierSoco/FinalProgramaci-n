import { Routes } from '@angular/router';
import { TiposDeCorteComponent } from './components/tipos-de-corte.component';
import { ClientesComponent } from './components/clientes.component';
import { ReporteClientesComponent } from './components/reporte-clientes.component';

export const routes: Routes = [
  { path: '', redirectTo: 'tipos', pathMatch: 'full' },
  { path: 'tipos', component: TiposDeCorteComponent },
  { path: 'clientes', component: ClientesComponent },
  { path: 'reporte', component: ReporteClientesComponent }
];
