import {
  Component,
  inject,
  computed
} from '@angular/core';

import { ProfileService } from '@/src/app/authentication/profile.service';
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionPlayerComponent } from "@/src/app/sessions/session-player/session-player.component";
import { TranslatePipe } from "@ngx-translate/core";

@Component({
  selector: 'mg-session-players',
  templateUrl: './session-players.component.html',
  imports: [
    SessionPlayerComponent,
    TranslatePipe
  ]
})
export class SessionPlayersComponent {
  private sessionStateService = inject(SessionStateService);
  private profileService = inject(ProfileService);

  canAddPlayers = computed(() => this.profileService.userId() == this.state().Showman.Id && this.state().MaximumNumberOfPlayers < 8);
  players = computed(() => {
    const players = [...this.state().Players];

    for (let i = players.length;  i < this.state().MaximumNumberOfPlayers; ++i) {
      players.push({
        Id: i.toString(),
        DisplayName: '',
        Score: 0,
        IsReady: false,
        IsDisconnected: false,
        Free: true,
        HasIntention: false,
        Tried: false,
        PassedBet: false,
        Passed: false,
        BetAmount: null,
        FullSend: false,
        ChosenOption: null,
        WrittenAnswer: null,
        PointAnswer: null,
        AnswerCorrect: null
      });
    }
    return players;
  });

  get state() {
    return this.sessionStateService.state;
  }

  addPlayer() {
    if (!this.canAddPlayers()) return;

    this.sessionStateService.sessionHub()?.addPlayer();
  }
}
