import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ApiService, TipoDeCorte } from '../services/api.service';

@Component({
  selector: 'app-tipos-de-corte',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './tipos-de-corte.component.html'
})
export class TiposDeCorteComponent implements OnInit {
  tipos = signal<TipoDeCorte[]>([]);
  selectedId: number | null = null;
  mensajeError = '';

  form = this.fb.group({
    tipoDeCorte: ['', [Validators.required, Validators.maxLength(80)]],
    precioServicio: [0, [Validators.required, Validators.min(0.01)]]
  });

  constructor(private fb: FormBuilder, private api: ApiService) {}

  ngOnInit(): void {
    this.cargar();
  }

  cargar() {
    this.api.getTipos().subscribe({
      next: (data) => this.tipos.set(data),
      error: () => (this.mensajeError = 'No se pudo cargar tipos de corte')
    });
  }

  editar(tipo: TipoDeCorte) {
    this.selectedId = tipo.idTipoDeCorte;
    this.form.patchValue(tipo);
    this.mensajeError = '';
  }

  cancelar() {
    this.selectedId = null;
    this.form.reset({ tipoDeCorte: '', precioServicio: 0 });
    this.mensajeError = '';
  }

  guardar() {
    if (this.form.invalid) return;
    const payload = this.form.value as Omit<TipoDeCorte, 'idTipoDeCorte'>;
    const request = this.selectedId
      ? this.api.updateTipo(this.selectedId, payload)
      : this.api.createTipo(payload);

    request.subscribe({
      next: () => {
        this.cancelar();
        this.cargar();
      },
      error: (err) => (this.mensajeError = err?.error ?? 'Error al guardar')
    });
  }

  eliminar(tipo: TipoDeCorte) {
    if (!confirm('¿Seguro que desea eliminar?')) return;
    this.api.deleteTipo(tipo.idTipoDeCorte).subscribe({
      next: () => this.cargar(),
      error: (err) => (this.mensajeError = err?.error ?? 'No se pudo eliminar')
    });
  }
}
