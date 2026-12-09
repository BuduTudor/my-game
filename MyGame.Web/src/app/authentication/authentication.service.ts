import { HttpClient } from '@angular/common/http';
import { effect, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { tap } from 'rxjs/operators';
import { environment } from '@/src/environments/environment';
import { AuthenticationResult } from './models/authentication-result';
import { CreateUser } from './models/create-user';

@Injectable({
  providedIn: 'root'
})
export class AuthenticationService {
  private authenticationToken = signal(localStorage.getItem('authenticationToken') || '');

  constructor(
    private router: Router,
    private httpClient: HttpClient
  ) {
    effect(() => {
      localStorage.setItem('authenticationToken', this.authenticationToken());
    })
  }

  login(username: string, password: string) {
    return this.httpClient.post<AuthenticationResult>(`${environment.apiUrl}auth/login`, { username, password })
      .pipe(
        tap(x => {
          if (x.isSuccessful) {
            this.authenticationToken.set(x.token);
            this.router.navigate(['/']);
          }
        })
      );
  }

  register(command: CreateUser) {
    return this.httpClient.post<AuthenticationResult>(`${environment.apiUrl}auth/register`, command)
      .pipe(
        tap(x => {
          if (x.isSuccessful) {
            this.authenticationToken.set(x.token);
          }
        })
      );
  }

  signOut() {
    this.authenticationToken.set('');
    this.router.navigate(['/login']);
  }

  isLoggedIn(): boolean {
    return !!this.authenticationToken();
  }

  getJwtToken(): string {
    return this.authenticationToken();
  }
}
