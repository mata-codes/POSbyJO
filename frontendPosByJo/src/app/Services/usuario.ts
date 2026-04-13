import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from './../../environments/environment';
import { ResponseApi } from '../Interfaces/response-api';
import { Login } from '../Interfaces/login';
import { Usuario as IUsuario } from '../Interfaces/usuario';

@Injectable({
  providedIn: 'root',
})
export class Usuario {

  private urlApi: string = `${environment.endpoint}Usuario/`;

  constructor(private http: HttpClient) { }
  iniciarSesion(request: Login): Observable<ResponseApi> {

    return this.http.post<ResponseApi>(`${this.urlApi}IniciarSesion`, request)
  }

  lista(): Observable<ResponseApi> {

    return this.http.get<ResponseApi>(`${this.urlApi}Lista`)
  }

  guardar(request: IUsuario): Observable<ResponseApi> {

    return this.http.post<ResponseApi>(`${this.urlApi}Guardar`, request)
  }

  Editar(request: IUsuario): Observable<ResponseApi> {

    return this.http.put<ResponseApi>(`${this.urlApi}Editar`, request)
  }

  Eliminar(Id: number): Observable<ResponseApi> {

    return this.http.delete<ResponseApi>(`${this.urlApi}Eliminar${Id}`)
  }
}
