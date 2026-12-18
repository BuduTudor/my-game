import { Component, computed, inject } from '@angular/core';
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionPlayAreaState } from "@/src/app/sessions/models/session-play-area-state";
import { ProfileService } from "@/src/app/authentication/profile.service";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";

interface Theme {
  id: string;
  name: string;
  removed: boolean;
  removable: boolean;
  selected: boolean;
}
@Component({
  imports: [],
  selector: 'mg-session-theme-removal',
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

  protected themeClass(theme: Theme): string {
    const layout = 'flex items-center justify-center text-center min-w-0 [overflow-wrap:break-word] text-3xl border border-white/10 rounded-sm flex-1 bg-zinc-900/40 text-neon-400';
    if (theme.selected) return `${layout} bg-neon-500 text-zinc-100 animate-selected-question`;
    if (theme.removable) return `${layout} cursor-pointer hover:bg-neon-400/10 hover:border-neon-400/50`;
    return `${layout} bg-zinc-900/40 text-neon-400`;
  }
}
