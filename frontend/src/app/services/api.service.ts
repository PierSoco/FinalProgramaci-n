import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface TipoDeCorte {
  idTipoDeCorte: number;
  tipoDeCorte: string;
  precioServicio: number;
}

export interface Cliente {
  idCliente: number;
  tipoDoc: string;
  documento: string;
  apellido: string;
  nombre: string;
  domicilio?: string;
  idLocalidad: number;
  localidad: string;
  telefonoFijo?: string;
  telefonoCelular?: string;
  facebook?: string;
  twitter?: string;
}

export interface ClientesPorDia {
  fecha: string;
  cantidad: number;
}

// Ajusta el puerto según donde esté corriendo el backend.
const API_URL = 'http://localhost:5001';

@Injectable({ providedIn: 'root' })
export class ApiService {
  constructor(private http: HttpClient) {}

  // Tipos de corte
  getTipos(): Observable<TipoDeCorte[]> {
    return this.http.get<TipoDeCorte[]>(`${API_URL}/api/tiposdecorte`);
  }

  createTipo(payload: Omit<TipoDeCorte, 'idTipoDeCorte'>) {
    return this.http.post<TipoDeCorte>(`${API_URL}/api/tiposdecorte`, payload);
  }

  updateTipo(id: number, payload: Omit<TipoDeCorte, 'idTipoDeCorte'>) {
    return this.http.put<TipoDeCorte>(`${API_URL}/api/tiposdecorte/${id}`, payload);
  }

  deleteTipo(id: number) {
    return this.http.delete(`${API_URL}/api/tiposdecorte/${id}`);
  }

  // Clientes
  getClientes(): Observable<Cliente[]> {
    return this.http.get<Cliente[]>(`${API_URL}/api/clientes`);
  }

  createCliente(payload: Omit<Cliente, 'idCliente' | 'localidad'>) {
    return this.http.post(`${API_URL}/api/clientes`, payload);
  }

  updateCliente(id: number, payload: Omit<Cliente, 'idCliente' | 'localidad'>) {
    return this.http.put(`${API_URL}/api/clientes/${id}`, payload);
  }

  deleteCliente(id: number) {
    return this.http.delete(`${API_URL}/api/clientes/${id}`);
  }

  // Reporte
  getClientesPorDia(): Observable<ClientesPorDia[]> {
    return this.http.get<ClientesPorDia[]>(`${API_URL}/api/reportes/clientes-por-dia`);
  }
}
