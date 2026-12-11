import { afterRenderEffect, Component, computed, DestroyRef, ElementRef, inject, viewChild } from '@angular/core';
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";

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

  constructor() {
    afterRenderEffect(() => {
      const timer = this.timer();
      const running = this.isRunning();
      const element = this.bar().nativeElement;

      this.stopAnimation();

      const fraction = timer.TotalDuration > 0
        ? Math.min(Math.max(timer.RemainingDuration / timer.TotalDuration, 0), 1)
        : 0;
      const startWidth = `${fraction * 100}%`;

      element.style.width = startWidth;

      if (!running || timer.RemainingDuration <= 0) {
        return;
      }

      this.animation = element.animate(
        [{ width: startWidth }, { width: '0%' }],
        { duration: timer.RemainingDuration, easing: 'linear', fill: 'forwards' }
      );
    });

    inject(DestroyRef).onDestroy(() => this.stopAnimation());
  }

  private stopAnimation() {
    this.animation?.cancel();
    this.animation = null;
  }
}
