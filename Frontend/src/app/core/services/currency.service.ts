import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
import { Observable, map } from 'rxjs';
import { Currency } from '../models/currency.model';
import {
  ConversionRequest,
  ConversionResponse
} from '../models/conversion-request.model';
import {
  PagedConversionHistory
} from '../models/conversion-history.model';

@Injectable({
  providedIn: 'root'
})
export class CurrencyService {
  private apiUrl = environment.apiBaseUrl;

  constructor(private http: HttpClient) {}

  getCurrencies(): Observable<Currency[]> {
    return this.http.get<any>(`${this.apiUrl}/currencies`).pipe(
      map(res => Object.entries(res.data).map(([code, name]) => ({ code, name }) as Currency))
    );
  }

  convertCurrency(data: ConversionRequest): Observable<ConversionResponse> {
    return this.http.post<ConversionResponse>(`${this.apiUrl}/conversion`, data);
  }

  getConversionHistory(pageNumber: number, pageSize: number): Observable<PagedConversionHistory> {
    return this.http.get<PagedConversionHistory>(`${this.apiUrl}/conversion/history`, {
      params: { pageNumber, pageSize }
    });
  }
}
