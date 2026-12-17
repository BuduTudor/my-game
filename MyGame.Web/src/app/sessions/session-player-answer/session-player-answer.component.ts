import { Component, computed, inject } from '@angular/core';
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionPlayAreaState } from "@/src/app/sessions/models/session-play-area-state";

@Component({
  imports: [],
  selector: 'mg-session-player-answer',
  styleUrl: './session-player-answer.component.scss',
  templateUrl: './session-player-answer.component.html',
})
export class SessionPlayerAnswerComponent {
  private sessionStateService = inject(SessionStateService);

  visible = computed(() => {
    const state = this.sessionStateService.state();

    return state.PlayAreaState == SessionPlayAreaState.DisplayingPlayerAnswer;
  });

  answer = computed(() => {
    const state = this.sessionStateService.state();
    const player = state.Players.find(x => x.Id == state.Action.Target);

    return player != null ? (player.WrittenAnswer ?? player.PointAnswer) : '';
  });
}
