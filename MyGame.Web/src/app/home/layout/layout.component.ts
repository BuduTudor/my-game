import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { ProfileComponent } from "@/src/app/authentication/profile/profile.component";
import { SessionsListComponent } from "@/src/app/sessions/sessions-list/sessions-list.component";
import { TranslatePipe } from "@ngx-translate/core";
import { btnClass } from "@/src/app/shared/forms/ui";

@Component({
  selector: 'app-layout',
  templateUrl: './layout.component.html',
  imports: [RouterOutlet, ProfileComponent, SessionsListComponent, TranslatePipe, RouterLink, RouterLinkActive]
})
export class LayoutComponent {

  protected readonly btnClass = btnClass;
}
