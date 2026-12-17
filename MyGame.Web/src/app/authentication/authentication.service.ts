import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { environment } from '@/src/environments/environment';
import { CreateUser } from "@/src/app/authentication/models/create-user";

@Injectable({
  providedIn: 'root'
})
export class AuthenticationService {
  private router = inject(Router);
  private httpClient = inject(HttpClient);

  login(username: string, password: string) {
    return this.httpClient.post(`${environment.apiUrl}auth/login`, { username, password });
  }

  register(command: CreateUser) {
    return this.httpClient.post(`${environment.apiUrl}auth/register`, command);
  }

  signOut() {
    return this.httpClient.post(`${environment.apiUrl}auth/logout`, {});
  }
}
