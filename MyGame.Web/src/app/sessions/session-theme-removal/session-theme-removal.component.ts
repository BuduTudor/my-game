import { Component, computed, inject } from '@angular/core';
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionPlayAreaState } from "@/src/app/sessions/models/session-play-area-state";
import { ProfileService } from "@/src/app/authentication/profile.service";
import { NgClass } from "@angular/common";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";

interface Theme {
  id: string;
  name: string;
  removed: boolean;
  removable: boolean;
  selected: boolean;
}
@Component({
  imports: [
    NgClass
  ],
  selector: 'mg-session-theme-removal',
  styleUrl: './session-theme-removal.component.scss',
  templateUrl: './session-theme-removal.component.html',
})
export class SessionThemeRemovalComponent {
  private sessionStateService = inject(SessionStateService);
  private profileService = inject(ProfileService);

  visible = computed(() => {
    const state = this.sessionStateService.state();
    return state.PlayAreaState === SessionPlayAreaState.RemovingFinalThemes;
  });

  themes = computed<Theme[]>(() => {
    const state = this.sessionStateService.state();
    const pack = this.sessionStateService.package();
    const me = this.profileService.userId();

    if (state.CurrentRound < pack.Rounds.length) return [];

    return pack.Rounds[state.CurrentRound - 1].Themes.map(x => ({
      id: x.Id,
      name: x.Name,
      removed: state.AnsweredQuestions.includes(x.Id),
      removable: state.Action.Actor === me && !state.AnsweredQuestions.includes(x.Id),
      selected: state.CurrentQuestion === x.Id
    }))
  });

  canRemoveTheme = computed(() => {
    const state = this.sessionStateService.state();
    const me = this.profileService.userId();

    return state.RunningState == SessionRunningState.Running && state.Action.Actor === me;
  });

  removeTheme(theme: Theme) {
    if (!this.canRemoveTheme()) return;

    this.sessionStateService.sessionHub()?.removeFinaleTheme(theme.id);
  }
}
