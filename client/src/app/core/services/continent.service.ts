import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { Continent, CreateContinent, UpdateContinent } from '../models/continent.model';

@Injectable({ providedIn: 'root' })
export class ContinentService {
  private http = inject(HttpClient);
  private baseUrl = `${environment.apiUrl}/continents`;

  getAll(): Observable<ApiResponse<Continent[]>> {
    return this.http.get<ApiResponse<Continent[]>>(this.baseUrl);
  }

  getById(id: number): Observable<ApiResponse<Continent>> {
    return this.http.get<ApiResponse<Continent>>(`${this.baseUrl}/${id}`);
  }

  create(dto: CreateContinent): Observable<ApiResponse<Continent>> {
    return this.http.post<ApiResponse<Continent>>(this.baseUrl, dto);
  }

  update(id: number, dto: UpdateContinent): Observable<ApiResponse<Continent>> {
    return this.http.put<ApiResponse<Continent>>(`${this.baseUrl}/${id}`, dto);
  }

  delete(id: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(`${this.baseUrl}/${id}`);
  }
}
