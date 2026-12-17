import { inject, Injectable } from '@angular/core';
import { Router, UrlTree } from '@angular/router';
import { Observable } from 'rxjs';
import { ProfileService } from "@/src/app/authentication/profile.service";

@Injectable({
  providedIn: 'root'
})
export class UnauthenticatedOnlyGuard  {
  private profileService = inject(ProfileService);
  private router = inject(Router);

  canActivate(): Observable<boolean | UrlTree> | Promise<boolean | UrlTree> | boolean | UrlTree {
    return this.profileService.user() === null || this.router.createUrlTree(['/']);
  }
}
