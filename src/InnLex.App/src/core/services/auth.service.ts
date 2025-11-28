import { Injectable, NgZone } from '@angular/core';

import { Router } from '@angular/router';
import { jwtDecode } from 'jwt-decode';
import { BehaviorSubject, Observable } from 'rxjs';
import { DadosUsuarioDto } from '../models/dados-usuario-dto';
import { VerificaPermissaoViewModel } from '../models/verifica-permissao-view-model';
import { HttpService } from './http.service';
import { LocalStorageService } from './local-storage.service';

export const TOKEN_KEY = 'TOKEN';
export const REFRESH_TOKEN_KEY = 'REFRESH-TOKEN';
export const USER_KEY = 'USER';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  constructor(
    private localStorageService: LocalStorageService,
    private http: HttpService,
    private router: Router,
    private ngZone: NgZone
  ) {}

  authenticatedUserSubject = new BehaviorSubject<DadosUsuarioDto>(
    this.localStorageService.getItem(USER_KEY) as DadosUsuarioDto
  );

  authenticatedUser = (): Observable<DadosUsuarioDto> =>
    this.authenticatedUserSubject;

  setAuthenticatedUser(data: DadosUsuarioDto): void {
    this.localStorageService.setItem(USER_KEY, data);
    this.localStorageService.setItem(TOKEN_KEY, data.token);
    this.authenticatedUserSubject.next(data);
  }

  removeAuthenticateUser(): void {
    this.localStorageService.removeItem(USER_KEY);
    this.localStorageService.removeItem(TOKEN_KEY);
  }

  private isTokenValid(token: string): boolean {
    try {
      const decodedToken: any = jwtDecode(token);
      const currentTime = Math.floor(Date.now() / 1000);
      return decodedToken.exp > currentTime;
    } catch (error) {
      return false;
    }
  }

  isAuthenticated(): Observable<boolean> {
    return new Observable((subscriber) => {
      const token = this.localStorageService.getItem(TOKEN_KEY) as string;
      const isValid = this.isTokenValid(token);

      subscriber.next(isValid);
      subscriber.complete();
    });
  }

  hasPermission(permissions: string[]): Observable<boolean> {
    const data: VerificaPermissaoViewModel = {
      permissoes: permissions,
    };

    return new Observable((subscriber) => {
      this.http.post('conta/verifica-permissao', data).subscribe({
        next: () => subscriber.next(true),
        error: () => subscriber.next(false),
      });
    });
  }

  logout() {
    this.removeAuthenticateUser();

    this.ngZone.run(() =>
      this.router
        .navigate(['conta/acesso'])
        .then(() => window.location.reload())
    );
  }

  getToken = (): string => this.localStorageService.getItem(TOKEN_KEY);
}
