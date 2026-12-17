import { inject, Injectable } from '@angular/core';
import { HttpEvent, HttpInterceptor, HttpHandler, HttpRequest } from '@angular/common/http';

import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { AuthenticationService } from "@/src/app/authentication/authentication.service";

@Injectable()
export class TokenInterceptor implements HttpInterceptor {
  private authenticationService = inject(AuthenticationService)

  intercept(req: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    return next.handle(req.clone({ withCredentials: true })).pipe(
      catchError(err => {
        if (err.status === 401 && !req.url.includes('auth/login')) {
          this.authenticationService.signOut();
        }
        return throwError(() => err);
      })
    );
  }
}
