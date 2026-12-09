import { ChangeDetectionStrategy, Component, signal } from '@angular/core';
import { AuthenticationService } from '@/src/app/authentication/authentication.service';
import { ProfileService } from '@/src/app/authentication/profile.service';
import { CollapseDirective } from 'ngx-bootstrap/collapse';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
  selector: 'app-navbar',
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.scss'],
  imports: [CollapseDirective, RouterLink, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class NavbarComponent {
  profile = this.profileService.user;
  isCollapsed = signal(true);

  constructor(
    private authenticationService: AuthenticationService,
    private profileService: ProfileService
  ) { }

  get isLoggedIn() {
    return this.authenticationService.isLoggedIn();
  }

  signOut(): void {
    this.authenticationService.signOut();
    this.profileService.resetProfile();
  }
}
