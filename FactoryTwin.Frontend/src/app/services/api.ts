
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { API_BASE_URL } from '../core/config/api.config';

@Injectable({
  providedIn: 'root'
})
export class Api {

  constructor(private http: HttpClient) {}

  private url(endpoint: string): string {
    return `${API_BASE_URL}/${endpoint.replace(/^\/+/, '')}`;
  }

  get<T>(endpoint: string): Observable<T> {
    return this.http.get<T>(this.url(endpoint));
  }

  post<T>(endpoint: string, dados: unknown): Observable<T> {
    return this.http.post<T>(this.url(endpoint), dados);
  }

  put<T>(endpoint: string, dados: unknown): Observable<T> {
    return this.http.put<T>(this.url(endpoint), dados);
  }

  delete<T>(endpoint: string): Observable<T> {
    return this.http.delete<T>(this.url(endpoint));
  }
}
