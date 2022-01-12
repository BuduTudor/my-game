import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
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

  constructor(
    private httpClient: HttpClient
  ) { }

  resetProfile() {
    this.profile = null;
  }

  loadProfile() {
    this.getProfile().subscribe(() => {});
  }

  getProfile() {
    if (this.profile != null) return of(this.profile);

    return this.httpClient.get<Profile>(`${environment.apiUrl}profile`)
      .pipe(
        tap(x => {
          this.profile = x;
          this.profileSubscription.next(x);
        })
      );
  }

  updateProfile(profile: Profile) {
    return this.httpClient.post(`${environment.apiUrl}profile`, profile)
      .pipe(
        tap(() => {
          this.profileSubscription.next(profile);
        })
      );
  }
}
