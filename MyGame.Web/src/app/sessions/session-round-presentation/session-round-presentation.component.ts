import { Component, computed, inject } from '@angular/core';
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionPlayAreaState } from "@/src/app/sessions/models/session-play-area-state";

interface Theme {
  id: string;
  name: string;
}

@Component({
  imports: [],
  selector: 'mg-session-round-presentation',
  styleUrl: './session-round-presentation.component.scss',
  templateUrl: './session-round-presentation.component.html',
})
export class SessionRoundPresentationComponent {
  private sessionStateService = inject(SessionStateService);

  themes = computed<Theme[]>(() => {
    const state = this.sessionStateService.state();
    const round = this.sessionStateService.package().Rounds[state.CurrentRound - 1];
    return round?.Themes.map(theme => ({
      id: theme.Id,
      name: theme.Name
    })) ?? [];
  });

  canBeDisplayed = computed(() => this.sessionStateService.state().PlayAreaState == SessionPlayAreaState.PresentingRound)
}
