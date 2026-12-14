import { Component, computed, inject, linkedSignal } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { ProfileService } from "@/src/app/authentication/profile.service";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";
import { SessionActionKind } from "@/src/app/sessions/models/session-action-kind";

@Component({
  imports: [TranslatePipe],
  selector: 'mg-session-question-price',
  styleUrl: './session-question-price.component.scss',
  templateUrl: './session-question-price.component.html',
})
export class SessionQuestionPriceComponent {
  private sessionStateService = inject(SessionStateService);
  private profileService = inject(ProfileService);

  question = computed(() => {
    const questions = this.sessionStateService.questions();
    const state = this.sessionStateService.state();
    return state.CurrentQuestion != null && questions.has(state.CurrentQuestion)
      ? questions.get(state.CurrentQuestion)!
      : null;
  });

  priceSet = computed(() => this.question()?.PriceNumberSet ?? null);

  visible = computed(() => {
    const state = this.sessionStateService.state();
    return state.Action.Kind == SessionActionKind.ChoosePrice &&
      state.Action.Actor == this.profileService.userId() &&
      this.priceSet() != null;
  });

  price = linkedSignal({
    source: this.visible,
    computation: () => this.priceSet()?.Minimum ?? 0
  });

  min = computed(() => this.priceSet()?.Minimum ?? 0);
  max = computed(() => this.priceSet()?.Maximum ?? 0);
  step = computed(() => this.priceSet()?.Step ?? 0);
  canReducePrice = computed(() => this.canExecuteActions() && this.price() > this.min());
  canIncreasePrice = computed(() => this.canExecuteActions() && this.price() < this.max());
  canExecuteActions = computed(() => this.sessionStateService.state().RunningState == SessionRunningState.Running)

  changePrice(direction: number) {
    if (!this.canExecuteActions()) return;

    const step = this.step();
    if (step <= 0) return;

    this.price.update(p => Math.max(this.min(), Math.min(this.max(), p + direction * step)));
  }

  setPrice(value: number) {
    if (!this.canExecuteActions()) return;

    this.price.update(() => Math.max(this.min(), Math.min(this.max(), value)));
  }

  submit() {
    if (!this.canExecuteActions()) return;

    this.sessionStateService.sessionHub()?.submitQuestionPrice(this.price());
  }
}
