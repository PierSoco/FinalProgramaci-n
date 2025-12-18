import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ApiService, Cliente } from '../services/api.service';

const DOCS = ['DIN', 'CUIT', 'CUIL', 'PAS', 'PASAPORTE', 'CI', 'LE', 'LC'];

@Component({
  selector: 'app-clientes',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div class="card">
      <h2>Clientes</h2>
      <form (ngSubmit)="guardar()" [formGroup]="form">
        <label>Tipo documento</label>
        <select formControlName="tipoDoc">
          <option *ngFor="let d of tiposDocumento()" [value]="d">{{ d }}</option>
        </select>

        <label>Documento</label>
        <input type="text" formControlName="documento" required />

        <label>Apellido</label>
        <input type="text" formControlName="apellido" required />

        <label>Nombre</label>
        <input type="text" formControlName="nombre" required />

        <label>Domicilio</label>
        <input type="text" formControlName="domicilio" />

        <label>Codigo de localidad</label>
        <input type="number" formControlName="idLocalidad" required />

        <label>Telefono fijo</label>
        <input type="text" formControlName="telefonoFijo" />

        <label>Telefono celular</label>
        <input type="text" formControlName="telefonoCelular" />

        <label>Facebook</label>
        <input type="text" formControlName="facebook" />

        <label>Twitter</label>
        <input type="text" formControlName="twitter" />

        <div class="toolbar">
          <button type="submit">{{ selectedId ? 'Actualizar' : 'Crear' }}</button>
          <button type="button" class="secondary" (click)="cancelar()">Limpiar</button>
        </div>
        <div *ngIf="mensajeError" style="color:#fca5a5">{{ mensajeError }}</div>
      </form>
    </div>

    <div class="card">
      <h3>Listado</h3>
      <table class="grid">
        <thead>
          <tr>
            <th>ID</th>
            <th>Doc</th>
            <th>Apellido</th>
            <th>Nombre</th>
            <th>Localidad</th>
            <th>Telefonos</th>
            <th>Acciones</th>
          </tr>
        </thead>
        <tbody>
          <tr *ngFor="let c of clientes()">
            <td>{{ c.idCliente }}</td>
            <td>{{ c.tipoDoc }} {{ c.documento }}</td>
            <td>{{ c.apellido }}</td>
            <td>{{ c.nombre }}</td>
            <td>{{ c.localidad }} ({{ c.idLocalidad }})</td>
            <td>
              {{ c.telefonoFijo || '-' }} / {{ c.telefonoCelular || '-' }}
            </td>
            <td class="actions">
              <button type="button" class="secondary" (click)="editar(c)">Editar</button>
              <button type="button" (click)="eliminar(c)">Eliminar</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  `
})
export class ClientesComponent implements OnInit {
  clientes = signal<Cliente[]>([]);
  selectedId: number | null = null;
  mensajeError = '';

  form = this.fb.group({
    tipoDoc: ['DIN', Validators.required],
    documento: ['', Validators.required],
    apellido: ['', Validators.required],
    nombre: ['', Validators.required],
    domicilio: [''],
    idLocalidad: [1, Validators.required],
    telefonoFijo: [''],
    telefonoCelular: [''],
    facebook: [''],
    twitter: ['']
  });

  constructor(private fb: FormBuilder, private api: ApiService) {}

  ngOnInit(): void {
    this.cargar();
  }

  cargar() {
    this.api.getClientes().subscribe({
      next: (data) => this.clientes.set(data),
      error: () => (this.mensajeError = 'No se pudo cargar clientes')
    });
  }

  editar(cliente: Cliente) {
    this.selectedId = cliente.idCliente;
    this.form.patchValue(cliente);
    this.mensajeError = '';
  }

  cancelar() {
    this.selectedId = null;
    this.form.reset({ tipoDoc: 'DIN', idLocalidad: 1 });
    this.mensajeError = '';
  }

  guardar() {
    if (this.form.invalid) return;
    const payload = this.form.value as any;
    const request = this.selectedId
      ? this.api.updateCliente(this.selectedId, payload)
      : this.api.createCliente(payload);

    request.subscribe({
      next: () => {
        this.cancelar();
        this.cargar();
      },
      error: (err) => (this.mensajeError = err?.error ?? 'Error al guardar')
    });
  }

  eliminar(cliente: Cliente) {
    if (!confirm('Eliminar cliente?')) return;
    this.api.deleteCliente(cliente.idCliente).subscribe({
      next: () => this.cargar(),
      error: (err) => (this.mensajeError = err?.error ?? 'No se pudo eliminar')
    });
  }

  tiposDocumento() {
    return DOCS;
  }
}
