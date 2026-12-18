import { inject, Injectable, Injector } from '@angular/core';
import { HttpEvent, HttpInterceptor, HttpHandler, HttpRequest } from '@angular/common/http';
import { Router } from '@angular/router';

import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { AuthenticationService } from "@/src/app/authentication/authentication.service";
import { ProfileService } from "@/src/app/authentication/profile.service";

@Injectable()
export class TokenInterceptor implements HttpInterceptor {
  private injector = inject(Injector);
  private signingOut = false;

  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    return next.handle(req.clone({ withCredentials: true })).pipe(
      catchError(err => {
        if (err.status === 401 && !req.url.includes('auth/login') && !req.url.includes('auth/register')) {
          this.handleUnauthorized();
        }
        return throwError(() => err);
      })
    );
  }

  private handleUnauthorized(): void {
    if (this.signingOut) return;
    this.signingOut = true;

    const profileService = this.injector.get(ProfileService);
    const authenticationService = this.injector.get(AuthenticationService);

    profileService.resetProfile();
    authenticationService.signOut().subscribe({ error: () => {} });

    const router = this.injector.get(Router);
    if (router.url !== '/login') {
      router.navigate(['/login']);
    }
  }
}
