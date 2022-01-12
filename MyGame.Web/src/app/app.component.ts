import { Component } from '@angular/core';
import { AuthenticationService } from './authentication/authentication.service';
import { ProfileService } from './authentication/profile.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent {
  constructor(
    private profileService: ProfileService,
    private authenticationService: AuthenticationService
  ) {}

  ngOnInit() {
    if (this.authenticationService.isLoggedIn()) {
      this.profileService.loadProfile();
    }
  }
}
