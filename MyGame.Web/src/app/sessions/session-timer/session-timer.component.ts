import { afterRenderEffect, Component, computed, DestroyRef, ElementRef, inject, viewChild } from '@angular/core';
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";
import { SessionTimer } from "@/src/app/sessions/models/session-timer";

@Component({
  imports: [],
  selector: 'mg-session-timer',
  styleUrl: './session-timer.component.scss',
  templateUrl: './session-timer.component.html',
})
export class SessionTimerComponent {
  private sessionStateService = inject(SessionStateService);

  private bar = viewChild.required<ElementRef<HTMLElement>>('bar');
  private animation: Animation | null = null;
  private timer = computed(() => this.sessionStateService.state().Timer);
  private isRunning = computed(
    () => this.sessionStateService.state().RunningState === SessionRunningState.Running
  );

  private timerSignature = computed(() => {
    const timer = this.timer();
    return [
      timer.StartedAt?.[0]?.getTime(),
      timer.PausedAt?.[0]?.getTime(),
      timer.RemainingDuration,
      timer.TotalDuration,
      this.isRunning()
    ].join('|');
  });
  private lastSignature: string | null = null;

  constructor() {
    afterRenderEffect(() => {
      const signature = this.timerSignature();
      if (signature === this.lastSignature) return;
      this.lastSignature = signature;

      const timer = this.timer();
      const running = this.isRunning();
      const element = this.bar().nativeElement;

      this.stopAnimation();

      const remaining = this.remainingMilliseconds(timer);

      const fraction = timer.TotalDuration > 0
        ? Math.min(Math.max(remaining / timer.TotalDuration, 0), 1)
        : 0;
      const startWidth = `${fraction * 100}%`;

      element.style.width = startWidth;

      if (!running || remaining <= 0) {
        return;
      }

      this.animation = element.animate(
        [{ width: startWidth }, { width: '0%' }],
        { duration: remaining, easing: 'linear', fill: 'forwards' }
      );
    });

    inject(DestroyRef).onDestroy(() => this.stopAnimation());
  }

  private remainingMilliseconds(timer: SessionTimer): number {
    if (timer.PausedAt != null) {
      return Math.max(0, timer.RemainingDuration);
    }

    const startedAt = timer.StartedAt[0].getTime();
    if (Number.isNaN(startedAt)) {
      return Math.max(0, timer.RemainingDuration);
    }

    const elapsed = Date.now() - startedAt;
    return Math.max(0, timer.RemainingDuration - Math.max(0, elapsed));
  }

  private stopAnimation() {
    this.animation?.cancel();
    this.animation = null;
  }
}
