import { Component, computed, inject, linkedSignal } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionActionKind } from "@/src/app/sessions/models/session-action-kind";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";
import { PackageAnswerType } from "@/src/app/packages/models/package-answer-type";
import { ProfileService } from "@/src/app/authentication/profile.service";
import { NgClass } from "@angular/common";

@Component({
  imports: [TranslatePipe, NgClass],
  selector: 'mg-session-question-answer-input',
  styleUrl: './session-question-answer-input.component.scss',
  templateUrl: './session-question-answer-input.component.html',
})
export class SessionQuestionAnswerInputComponent {
  private sessionStateService = inject(SessionStateService);
  private profileService = inject(ProfileService);
  protected readonly PackageAnswerType = PackageAnswerType;

  visible = computed(() => {
    const state = this.sessionStateService.state();
    const question = this.sessionStateService.question();
    if (question == null) return false;

    const me = this.profileService.userId();
    const player = state.Players.find(x => x.Id == me);

    if (question.AnswerType == PackageAnswerType.Selection) return player != null && !player.Tried;

    if (question.AnswerType == PackageAnswerType.Number) return state.Action.Kind == SessionActionKind.Answer &&
      (state.Action.Actor == null || state.Action.Actor == me);

    return false;
  });

  canExecuteActions = computed(() => {
    const state = this.sessionStateService.state();
    const me = this.profileService.userId();
    const player = state.Players.find(x => x.Id == me);

    return state.RunningState == SessionRunningState.Running &&
      player != null &&
      !player.Tried &&
      state.Action.Kind == SessionActionKind.Answer &&
      (state.Action.Actor == null || state.Action.Actor == me);
  });

  numberResponse = linkedSignal<boolean, number | null>({
    source: this.visible,
    computation: () => null
  })
  numberSubmitted = linkedSignal<boolean, boolean>({
    source: this.visible,
    computation: () => false
  })
  chosenOption = linkedSignal<boolean, number | null>({
    source: this.visible,
    computation: () => null
  })

  get question() {
    return this.sessionStateService.question;
  }

  onNumberInput(event: Event) {
    if (!this.canExecuteActions()) return;

    const raw = (event.target as HTMLInputElement).value;
    if (raw === '') {
      this.numberResponse.set(null);
      return;
    }

    const parsed = Number(raw);
    this.numberResponse.set(Number.isNaN(parsed) ? null : parsed);
  }

  submitNumber() {
    if (!this.canExecuteActions() || this.numberSubmitted() || this.numberResponse() == null) return;

    this.sessionStateService.sessionHub()?.submitAnswer(null, String(this.numberResponse()));
    this.numberSubmitted.set(true);
  }

  selectOption(index: number) {
    if (!this.canExecuteActions() || this.chosenOption() != null) return;

    this.sessionStateService.sessionHub()?.submitAnswer(index, null);
    this.chosenOption.set(index);
  }
}
