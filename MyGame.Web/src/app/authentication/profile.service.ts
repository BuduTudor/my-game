import { HttpClient } from '@angular/common/http';
import { computed, effect, Injectable, signal } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { catchError, tap } from 'rxjs/operators';
import { environment } from '@/src/environments/environment';
import { Profile } from './models/profile';
import { of, throwError } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ProfileService {
  private profile = signal<Profile|null>(null);
  public user = computed(() => this.profile());
  public language = computed(() => this.profile()?.language || 'en');
  public userId = computed(() => this.profile()?.id || '');

  constructor(
    private httpClient: HttpClient,
    private translateService: TranslateService
  ) {
    effect(() => {
      this.translateService.use(this.language());
    })
  }

  resetProfile() {
    this.profile.set(null);
  }

  getProfile() {
    if (this.profile() != null) {
      return of(this.profile());
    }

    return this.httpClient.get<Profile|null>(`${environment.apiUrl}profile`)
      .pipe(
        tap(x => {
          this.profile.set(x);
        }),
        catchError((error) => {
          if (error.status === 401)
            return of(null);

          return throwError(() => error);
        })
      );
  }

  updateProfile(profile: Profile) {
    return this.httpClient.post(`${environment.apiUrl}profile`, profile)
      .pipe(
        tap(() => {
          this.profile.set(profile);
        })
      );
  }
}
