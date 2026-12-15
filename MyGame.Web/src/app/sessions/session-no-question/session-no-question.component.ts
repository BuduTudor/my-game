import { Component, computed, inject } from '@angular/core';
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionPlayAreaState } from "@/src/app/sessions/models/session-play-area-state";
import { TranslatePipe } from "@ngx-translate/core";

@Component({
  imports: [
    TranslatePipe
  ],
  selector: 'mg-session-no-question',
  styleUrl: './session-no-question.component.scss',
  templateUrl: './session-no-question.component.html',
})
export class SessionNoQuestionComponent {
  private sessionStateService = inject(SessionStateService);

  visible = computed(() => {
    const state = this.sessionStateService.state();
    return state.PlayAreaState == SessionPlayAreaState.DisplayingNoQuestionMessage;
  });
}
