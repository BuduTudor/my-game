import { Component, computed, inject, input, signal } from '@angular/core';
import { SessionDetails } from "@/src/app/sessions/models/session-details";
import { TranslatePipe } from "@ngx-translate/core";
import { ProfileService } from "@/src/app/authentication/profile.service";
import { btnClass } from "@/src/app/shared/forms/ui";
import { DEFAULT_AVATAR } from "@/src/app/shared/default-avatar";
import { ActivatedRoute, RouterLink } from "@angular/router";
import { toSignal } from "@angular/core/rxjs-interop";

@Component({
  imports: [
    TranslatePipe,
    RouterLink
  ],
  selector: 'mg-session-details',
  styleUrl: './session-details.component.scss',
  templateUrl: './session-details.component.html',
})
export class SessionDetailsComponent {
  private profileService = inject(ProfileService);
  private route = inject(ActivatedRoute);
  private data = toSignal(this.route.data, {requireSync: true});

  session = computed(() => this.data().sessionDetails as SessionDetails);

  canJoin = computed(() => {
    const session = this.session();
    if (session == null) return null;

    const me = this.profileService.userId();
    return session.showman.id === me ||
      session.players.some(p => p.id === me) ||
      session.players.length < session.maximumNumberOfPlayers;
  });
  protected readonly btnClass = btnClass;
  protected readonly defaultAvatar = DEFAULT_AVATAR;
}
