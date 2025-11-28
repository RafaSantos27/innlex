import { Injectable } from '@angular/core';
import { Observable, map, tap } from 'rxjs';
import { AutocompleteDto } from '../../../../core/models/autocomplete-dto';
import { AuthService } from '../../../../core/services/auth.service';
import { HttpService } from '../../../../core/services/http.service';
import { LoginUserViewModel } from '../models/login-user.viewmodel';
import { RecoverPasswordViewModel } from '../models/recover-password-viewmodel';
import { ResetPasswordViewModel } from '../models/reset-password-viewmodel';

@Injectable({
  providedIn: 'root',
})
export class ContaService {
  endpoint: string = 'conta';

  constructor(private http: HttpService, private authService: AuthService) {}

  login(data: LoginUserViewModel): Observable<any> {
    return this.http.post(`${this.endpoint}/autenticar`, data).pipe(
      tap((response) => this.authService.setAuthenticatedUser(response.data)),
      map((response) => response.data)
    );
  }

  recoverPassword(data: RecoverPasswordViewModel): Observable<any> {
    return this.http
      .post(`${this.endpoint}/recuperar-senha`, data)
      .pipe(map((response) => response.data));
  }

  resetPassword(data: ResetPasswordViewModel): Observable<any> {
    return this.http
      .post(`${this.endpoint}/redefinir-senha`, data)
      .pipe(map((response) => response.data));
  }

  responsaveis(): Observable<AutocompleteDto[]> {
    return this.http
      .get(`${this.endpoint}/responsaveis`)
      .pipe(map((response) => response.data));
  }
}
