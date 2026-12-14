import { Component, computed, inject } from '@angular/core';
import { TranslatePipe } from "@ngx-translate/core";
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionPlayAreaState } from "@/src/app/sessions/models/session-play-area-state";

@Component({
  imports: [
    TranslatePipe
  ],
  selector: 'mg-session-no-risk-question-message',
  styleUrl: './session-no-risk-question-message.component.scss',
  templateUrl: './session-no-risk-question-message.component.html',
})
export class SessionNoRiskQuestionMessageComponent {
  private sessionStateService = inject(SessionStateService);

  visible = computed(() => {
    const state = this.sessionStateService.state();
    return state.PlayAreaState == SessionPlayAreaState.DisplayingNoRiskMessage;
  });
}
