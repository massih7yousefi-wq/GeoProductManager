import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { Hierarchy } from '../models/hierarchy.model';

@Injectable({ providedIn: 'root' })
export class HierarchyService {
  private http = inject(HttpClient);
  private baseUrl = `${environment.apiUrl}/hierarchy`;

  getHierarchy(): Observable<ApiResponse<Hierarchy[]>> {
    return this.http.get<ApiResponse<Hierarchy[]>>(this.baseUrl);
  }
}
