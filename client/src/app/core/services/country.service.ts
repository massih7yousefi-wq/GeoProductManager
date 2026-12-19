import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { Country, CreateCountry, UpdateCountry } from '../models/country.model';

@Injectable({ providedIn: 'root' })
export class CountryService {
  private http = inject(HttpClient);
  private baseUrl = `${environment.apiUrl}/countries`;

  getAll(): Observable<ApiResponse<Country[]>> {
    return this.http.get<ApiResponse<Country[]>>(this.baseUrl);
  }

  getById(id: number): Observable<ApiResponse<Country>> {
    return this.http.get<ApiResponse<Country>>(`${this.baseUrl}/${id}`);
  }

  getByContinent(continentId: number): Observable<ApiResponse<Country[]>> {
    return this.http.get<ApiResponse<Country[]>>(`${this.baseUrl}/by-continent/${continentId}`);
  }

  create(dto: CreateCountry): Observable<ApiResponse<Country>> {
    return this.http.post<ApiResponse<Country>>(this.baseUrl, dto);
  }

  update(id: number, dto: UpdateCountry): Observable<ApiResponse<Country>> {
    return this.http.put<ApiResponse<Country>>(`${this.baseUrl}/${id}`, dto);
  }

  delete(id: number): Observable<ApiResponse<boolean>> {
    return this.http.delete<ApiResponse<boolean>>(`${this.baseUrl}/${id}`);
  }
}
