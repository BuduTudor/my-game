import { Component, computed, inject } from '@angular/core';
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionPlayAreaState } from "@/src/app/sessions/models/session-play-area-state";
import { TranslatePipe } from "@ngx-translate/core";

@Component({
  imports: [
    TranslatePipe
  ],
  selector: 'mg-session-secret-question-message',
  styleUrl: './session-secret-question-message.component.scss',
  templateUrl: './session-secret-question-message.component.html',
})
export class SessionSecretQuestionMessageComponent {
  private sessionStateService = inject(SessionStateService);

  visible = computed(() => {
    const state = this.sessionStateService.state();
    return state.PlayAreaState == SessionPlayAreaState.DisplayingSecretQuestionMessage;
  });
  price = computed(() => {
    return this.sessionStateService.state().QuestionPrice;
  })
}
