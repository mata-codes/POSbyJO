import { Injectable } from '@angular/core';

import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from './../../environments/environment';
import { ResponseApi } from '../Interfaces/response-api';
import { Venta as IVenta } from '../Interfaces/venta';

@Injectable({
  providedIn: 'root',
})
export class Venta {

  private urlApi: string = `${environment.endpoint}Rol/`;

  constructor(private http: HttpClient) { }

  lista(): Observable<ResponseApi> {

    return this.http.get<ResponseApi>(`${this.urlApi}Lista`)
  }

  Registrar(request: IVenta): Observable<ResponseApi> {

    return this.http.post<ResponseApi>(`${this.urlApi}Registrar`, request)
  }

  Historial(buscarPor: string,
    numeroVenta: string,
    fechaInicio: string,
    fechaFin: string): Observable<ResponseApi> {

    return this.http.get<ResponseApi>(`${this.urlApi}Historial?buscarPor=${buscarPor}&numeroVenta=${numeroVenta}&fechaInicio=${fechaInicio}&fechaFin=${fechaFin}`)
  }

  Reporte(
    fechaInicio: string,
    fechaFin: string): Observable<ResponseApi> {

    return this.http.get<ResponseApi>(`${this.urlApi}Reporte?fechaInicio=${fechaInicio}&fechaFin=${fechaFin}`)
  }
}

