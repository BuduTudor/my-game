import { Component, computed, inject, input } from '@angular/core';
import { NgClass } from '@angular/common';
import { TranslatePipe } from '@ngx-translate/core';
import { ProfileService } from '@/src/app/authentication/profile.service';
import { SessionParticipant } from "@/src/app/sessions/models/session-participant";
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";

@Component({
  selector: 'mg-session-player',
  templateUrl: './session-player.component.html',
  styleUrls: ['./session-player.component.scss'],
  imports: [NgClass, TranslatePipe]
})
export class SessionPlayerComponent {
  private profileService = inject(ProfileService);
  private sessionStateService = inject(SessionStateService);

  player = input.required<SessionParticipant>();
  showman = input<boolean>(false);

  avatar = computed(() => this.player().Avatar || 'https://static.wikia.nocookie.net/siivagunner/images/4/40/Gachimuchi.jpg');
  userId = computed(() => this.profileService.userId());
  isSelecting = computed(() => this.state().NextActionExecutedBy == this.player().Id);
  isSelectable = computed(() => this.state().CurrentActionSelectablePlayers.includes(this.player().Id));
  canDisplayReadiness = computed(() => {
    const state = this.state();
    return state.RunningState == SessionRunningState.NotStarted &&
      this.player().Id != state.Showman.Id &&
      state.Players.some(x => x.Id == this.player().Id);
  });
  canChangeReadiness = computed(() => {
    return this.canDisplayReadiness() && this.player().Id == this.userId();
  });
  canDisplayPlayerScore = computed(() => {
    const state = this.state();
    return state.RunningState != SessionRunningState.NotStarted &&
      this.player().Id != state.Showman.Id &&
      state.Players.some(x => x.Id == this.player().Id);
  });
  canChangePlayerScore = computed(() => {
    const state = this.state();
    return state.Showman.Id == this.player().Id;
  });
  canDisplayBetValue = computed(() => {
    return false;
  });
  betValue = computed(() => {
    return '';
  })

  get state() {
    return this.sessionStateService.state;
  }

  onReadyClick() {
    if (!this.canChangeReadiness()) return;

    this.sessionStateService.sessionHub()?.changePlayerReadiness();
  }

  onPlayerClick() {
    if (!this.isSelectable()) return;

    this.sessionStateService.sessionHub()?.selectPlayer(this.player().Id);
  }

  changePlayerScore() {
    if (!this.canChangePlayerScore()) return;
  }
}
