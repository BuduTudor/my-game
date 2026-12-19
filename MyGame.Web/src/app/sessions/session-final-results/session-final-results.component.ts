import { Component, computed, effect, inject, signal } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { ActivatedRoute } from '@angular/router';
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionPlayAreaState } from "@/src/app/sessions/models/session-play-area-state";
import { SessionPlayerStatistics, SessionStatistics } from "@/src/app/sessions/models/session-statistics";
import { SessionsService } from "@/src/app/sessions/sessions.service";
import { DEFAULT_AVATAR } from "@/src/app/shared/default-avatar";
import { ToastService } from "@/src/app/shared/toasts/toast.service";

@Component({
  imports: [TranslatePipe],
  selector: 'mg-session-final-results',
  templateUrl: './session-final-results.component.html',
})
export class SessionFinalResultsComponent {
  private sessionStateService = inject(SessionStateService);
  private sessionsService = inject(SessionsService);
  private route = inject(ActivatedRoute);
  private toastService = inject(ToastService);

  visible = computed(() => {
    const state = this.sessionStateService.state();
    return state.PlayAreaState == SessionPlayAreaState.DisplayingFinalResults;
  });
  statistics = signal<SessionStatistics | null>(null);
  private statisticsRequested = false;

  constructor() {
    effect(() => {
      if (this.visible() && !this.statisticsRequested) {
        this.statisticsRequested = true;
        this.loadStatistics();
      }
    });
  }

  private loadStatistics(): void {
    const sessionId = this.route.snapshot.paramMap.get('sessionId');
    if (sessionId == null) {
      this.statisticsRequested = false;
      return;
    }

    this.sessionsService.getSessionStatistics(sessionId).subscribe({
      next: statistics => this.statistics.set(statistics),
      error: () => {
        this.statisticsRequested = false;
        this.toastService.error('Game.CouldNotLoadStatistics');
      },
    });
  }

  protected avatar(player: SessionPlayerStatistics): string {
    return player.avatar ?? DEFAULT_AVATAR;
  }

  protected formatSigned(value: number): string {
    return value > 0 ? `+${value}` : `${value}`;
  }

  protected goodClass(value: number): string {
    const layout = 'mt-1 font-display text-2xl font-bold';
    return value > 0
      ? `${layout} text-neon-200 [text-shadow:0_0_12px_rgb(217_70_239_/_0.3)]`
      : `${layout} text-zinc-300`;
  }

  protected badClass(value: number): string {
    const layout = 'mt-1 font-display text-2xl font-bold';
    return value > 0
      ? `${layout} text-rose-300 [text-shadow:0_0_12px_rgb(244_63_94_/_0.35)]`
      : `${layout} text-zinc-300`;
  }

  protected signedClass(value: number): string {
    const layout = 'mt-1 font-display text-2xl font-bold';
    if (value > 0) return `${layout} text-neon-200 [text-shadow:0_0_12px_rgb(217_70_239_/_0.3)]`;
    if (value < 0) return `${layout} text-rose-300 [text-shadow:0_0_12px_rgb(244_63_94_/_0.35)]`;
    return `${layout} text-zinc-300`;
  }
}
