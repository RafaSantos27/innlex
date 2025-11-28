import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from './../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class HttpService {
  public apiUrl: string = '';

  constructor(private httpClient: HttpClient) {
    this.getApiUrl();
  }

  private getApiUrl(): void {
    this.apiUrl = environment.apiUrl;

    if (this.apiUrl != '' && this.apiUrl.slice(this.apiUrl.length - 1) != '/')
      this.apiUrl += '/';
  }

  private getHeader = (): HttpHeaders  => new HttpHeaders().set('Content-Type', 'application/json; charset=utf-8');

  get(
    endpoint: string,
    params: HttpParams = new HttpParams(),
    fullEndpoint: boolean = false
  ): Observable<any> {
    const headers = this.getHeader();

    return this.httpClient.get(
      `${!fullEndpoint ? this.apiUrl : ''}${endpoint}`,
      { params, headers, withCredentials: true }
    );
  }

  post(
    endpoint: string,
    data: object = {},
    params: HttpParams = new HttpParams(),
    fullEndpoint: boolean = false
  ): Observable<any> {
    const headers = this.getHeader();

    return this.httpClient.post(
      `${!fullEndpoint ? this.apiUrl : ''}${endpoint}`,
      JSON.stringify(data),
      { params, headers, withCredentials: true }
    );
  }

  put(
    endpoint: string,
    data: object = {},
    params: HttpParams = new HttpParams(),
    fullEndpoint: boolean = false
  ): Observable<any> {
    const headers = this.getHeader();

    return this.httpClient.put(
      `${!fullEndpoint ? this.apiUrl : ''}${endpoint}`,
      JSON.stringify(data),
      { params, headers, withCredentials: true }
    );
  }

  delete(
    endpoint: string,
    params: HttpParams = new HttpParams(),
    fullEndpoint: boolean = false
  ): Observable<any> {
    const headers = this.getHeader();

    return this.httpClient.delete(
      `${!fullEndpoint ? this.apiUrl : ''}${endpoint}`,
      { params, headers, withCredentials: true }
    );
  }
}
