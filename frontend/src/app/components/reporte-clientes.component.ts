import { Component, OnInit, computed, signal } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { ApiService, ClientesPorDia } from '../services/api.service';

@Component({
  selector: 'app-reporte-clientes',
  standalone: true,
  imports: [CommonModule],
  providers: [DatePipe],
  template: `
    <div class="card">
      <h2>Clientes atendidos por dia</h2>
      <div *ngIf="mensajeError" style="color:#fca5a5">{{ mensajeError }}</div>
      <table class="grid">
        <thead>
          <tr>
            <th>Fecha</th>
            <th>Cantidad</th>
          </tr>
        </thead>
        <tbody>
          <tr *ngFor="let r of datos()">
            <td>{{ r.fecha | date:'yyyy-MM-dd' }}</td>
            <td>{{ r.cantidad }}</td>
          </tr>
        </tbody>
      </table>
      <label>Total clientes atendidos</label>
      <input type="text" [value]="total()" readonly />
    </div>
  `
})
export class ReporteClientesComponent implements OnInit {
  datos = signal<ClientesPorDia[]>([]);
  mensajeError = '';
  total = computed(() => this.datos().reduce((acc, r) => acc + r.cantidad, 0));

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.api.getClientesPorDia().subscribe({
      next: (data) => this.datos.set(data),
      error: () => (this.mensajeError = 'No se pudo cargar el reporte')
    });
  }
}
