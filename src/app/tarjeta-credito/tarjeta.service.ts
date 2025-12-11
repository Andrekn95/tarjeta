import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

const baseUrl = 'http://localhost:5280/api';

@Injectable({ providedIn: 'root' })
export class TarjetaService {
  constructor(private http: HttpClient) {}

  // GET: Obtener todas las tarjetas
  getTarjetas(): Observable<any[]> {
    return this.http.get<any[]>(`${baseUrl}/tarjetas`);
  }

  // POST: Crear nueva tarjeta
  addTarjeta(tarjeta: any): Observable<any> {
    return this.http.post<any>(`${baseUrl}/tarjetas`, tarjeta);
  }

  // PUT: Actualizar tarjeta
  updateTarjeta(id: number, tarjeta: any): Observable<any> {
    return this.http.put<any>(`${baseUrl}/tarjetas/${id}`, tarjeta);
  }

  deleteTarjeta(id: number): Observable<any> {
    return this.http.delete<any>(`${baseUrl}/tarjetas/${id}`);
  }

}
