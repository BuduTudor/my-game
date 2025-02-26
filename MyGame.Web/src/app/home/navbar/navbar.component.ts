import { Component, OnInit } from '@angular/core';
import { AuthenticationService } from 'src/app/authentication/authentication.service';
import { Profile } from 'src/app/authentication/models/profile';
import { ProfileService } from 'src/app/authentication/profile.service';

@Component({
    selector: 'app-navbar',
    templateUrl: './navbar.component.html',
    styleUrls: ['./navbar.component.scss'],
    standalone: false
})
export class NavbarComponent implements OnInit {
  profile!: Profile | null;
  isCollapsed = true;

  constructor(
    private authenticationService: AuthenticationService,
    private profileService: ProfileService
  ) { }

  get isLoggedIn() {
    return this.authenticationService.isLoggedIn();
  }

  ngOnInit(): void {
    if (!this.isLoggedIn) return;

    this.profileService.profileSubscription.subscribe(x => {
      this.profile = x;
    });
  }

  signOut(): void {
    this.authenticationService.signOut();
    this.profileService.resetProfile();
  }
}
