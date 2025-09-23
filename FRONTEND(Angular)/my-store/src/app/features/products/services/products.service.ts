import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { PagedResponse, ProductCreate, ProductRead, ProductUpdate } from '../models/product.model';

@Injectable({ providedIn: 'root' })
export class ProductsService {
  private readonly base = '/api/products'; // gracias al proxy

  constructor(private http: HttpClient) {}

  getPaged(page = 1, size = 10): Observable<PagedResponse<ProductRead>> {
    return this.http.get<PagedResponse<ProductRead>>(`${this.base}?page=${page}&size=${size}`);
  }

  getById(id: number): Observable<ProductRead> {
    return this.http.get<ProductRead>(`${this.base}/${id}`);
  }

  create(dto: ProductCreate): Observable<ProductRead> {
    return this.http.post<ProductRead>(this.base, dto);
  }

  update(id: number, dto: ProductUpdate): Observable<void> {
    return this.http.put<void>(`${this.base}/${id}`, dto);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
