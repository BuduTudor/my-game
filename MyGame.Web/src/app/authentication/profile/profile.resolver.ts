import { Observable } from 'rxjs';
import { Injectable } from '@angular/core';
import { ProfileService } from '../profile.service';
import { Profile } from '../models/profile';

@Injectable({
  providedIn: 'root'
})
export class ProfileResolver {
  constructor(public profileService: ProfileService) {}

  resolve(): Observable<Profile|null> {
    return this.profileService.getProfile();
  }
}