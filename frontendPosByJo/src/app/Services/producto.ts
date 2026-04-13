import { Injectable } from '@angular/core';


import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from './../../environments/environment';
import { ResponseApi } from '../Interfaces/response-api';


import { Producto as IProducto } from '../Interfaces/producto';


@Injectable({
  providedIn: 'root',
})
export class Producto {


  private urlApi: string = `${environment.endpoint}Rol/`;

  constructor(private http: HttpClient) { }

  lista(): Observable<ResponseApi> {

    return this.http.get<ResponseApi>(`${this.urlApi}Lista`)
  }



  guardar(request: IProducto): Observable<ResponseApi> {

    return this.http.post<ResponseApi>(`${this.urlApi}Guardar`, request)
  }

  Editar(request: IProducto): Observable<ResponseApi> {

    return this.http.put<ResponseApi>(`${this.urlApi}Editar`, request)
  }

  Eliminar(Id: number): Observable<ResponseApi> {

    return this.http.delete<ResponseApi>(`${this.urlApi}Eliminar${Id}`)
  }
}
