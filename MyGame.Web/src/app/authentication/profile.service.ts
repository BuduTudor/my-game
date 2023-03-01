import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { TranslateService } from '@ngx-translate/core';
import { BehaviorSubject, of } from 'rxjs';
import { tap } from 'rxjs/operators';
import { environment } from 'src/environments/environment';
import { Profile } from './models/profile';

@Injectable({
  providedIn: 'root'
})
export class ProfileService {
  profile!: Profile | null;
  profileSubscription: BehaviorSubject<Profile | null> = new BehaviorSubject<Profile | null>(null);
  language = 'en';
  languages = ['en', 'ru'];

  constructor(
    private httpClient: HttpClient,
    private translateService: TranslateService
  ) { }

  resetProfile() {
    this.profile = null;
    this.profileSubscription.next(null);
  }

  loadProfile() {
    return new Promise<boolean>((resolve) => {
      this.getProfile()
        .subscribe({
          next: () => {
            this.setLanguage();
            resolve(true);
          },
          error: () => {
            this.setLanguage();
            resolve(true);
          }
        });
    });
  }

  getProfile() {
    if (this.profile != null) {
      this.setLanguage();
      return of(this.profile);
    }

    return this.httpClient.get<Profile>(`${environment.apiUrl}profile`)
      .pipe(
        tap(x => {
          this.profile = x;
          this.profileSubscription.next(x);
          this.setLanguage();
        })
      );
  }

  updateProfile(profile: Profile) {
    return this.httpClient.post(`${environment.apiUrl}profile`, profile)
      .pipe(
        tap(() => {
          this.profile = profile;
          this.profileSubscription.next(profile);
          this.setLanguage();
        })
      );
  }

  private setLanguage() {
    if (this.profile == null) {
      const browserLanguage = 'ru-RU';//navigator.language;
      this.language = this.languages.filter(x => browserLanguage.startsWith(x))[0] || 'en';
    } else {
      this.language = this.profile.language;
    }
    this.translateService.use(this.language);
  }
}
