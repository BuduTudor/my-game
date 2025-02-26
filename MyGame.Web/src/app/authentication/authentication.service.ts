import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { tap } from 'rxjs/operators';
import { jwtDecode } from 'jwt-decode';
import { environment } from 'src/environments/environment';
import { AuthenticationResult } from './models/authentication-result';
import { CreateUser } from './models/create-user';
import { ProfileService } from './profile.service';

const getAuthenticationToken = () => {
  return localStorage.getItem('authenticationToken') || '';
}

@Injectable({
  providedIn: 'root'
})
export class AuthenticationService {
  constructor(
    private router: Router,
    private httpClient: HttpClient
  ) {
  }

  login(username: string, password: string) {
    return this.httpClient.post<AuthenticationResult>(`${environment.apiUrl}auth/login`, { username, password })
      .pipe(
        tap(x => {
          if (x.isSuccessful) {
            localStorage.setItem('authenticationToken', x.token);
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
            localStorage.setItem('authenticationToken', x.token);
            this.router.navigate(['/profile']);
          }
        })
      );
  }

  signOut() {
    localStorage.removeItem('authenticationToken');
    this.router.navigate(['/login']);
  }

  isLoggedIn(): boolean {
    return !!getAuthenticationToken();
  }

  getJwtToken(): string {
    return getAuthenticationToken();
  }

  getUserId(): string {
    return (jwtDecode(getAuthenticationToken()) as any).nameid;
  }
}
