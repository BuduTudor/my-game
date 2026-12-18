import { Component, computed, inject, linkedSignal } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionActionKind } from "@/src/app/sessions/models/session-action-kind";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";
import { PackageAnswerType } from "@/src/app/packages/models/package-answer-type";
import { SessionPlayAreaState } from "@/src/app/sessions/models/session-play-area-state";
import { ProfileService } from "@/src/app/authentication/profile.service";
import { NgClass } from "@angular/common";
import { PackageQuestionType } from "@/src/app/packages/models/package-question-type";
import { btnClass, inputClass } from "@/src/app/shared/forms/ui";
import { FormsModule } from "@angular/forms";

@Component({
  imports: [TranslatePipe, NgClass, FormsModule],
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

    if (question.AnswerType == PackageAnswerType.Selection) {
      return me == state.Showman.Id
        ? state.PlayAreaState == SessionPlayAreaState.DisplayingSelectedQuestion
        : player != null && player.ChosenOption == null;
    }

    if (question.AnswerType == PackageAnswerType.Number) return state.Action.Kind == SessionActionKind.WriteAnswer &&
      (state.Action.Actor == null || state.Action.Actor == me) &&
      player != null &&
      player.ChosenOption == null;

    if (question.AnswerType == PackageAnswerType.Point) return false;

    return player != null &&
      player.WrittenAnswer == null &&
      (question.QuestionType === PackageQuestionType.WithStakeForAll || question.QuestionType === PackageQuestionType.ForAll) &&
      state.Action.Kind == SessionActionKind.WriteAnswer;
  });

  canExecuteActions = computed(() => {
    const state = this.sessionStateService.state();
    const me = this.profileService.userId();
    const player = state.Players.find(x => x.Id == me);

    return state.RunningState == SessionRunningState.Running &&
      player != null &&
      !player.Tried &&
      (state.Action.Kind == SessionActionKind.WriteAnswer || state.Action.Kind == SessionActionKind.ChooseOption) &&
      (state.Action.Actor == null || state.Action.Actor == me);
  });

  textInput = linkedSignal<boolean, string | null>({
    source: this.visible,
    computation: () => null
  });
  numberInput = linkedSignal<boolean, number | null>({
    source: this.visible,
    computation: () => null
  });

  get question() {
    return this.sessionStateService.question;
  }

  onTextInput(event: Event) {
    if (!this.canExecuteActions()) return;

    const raw = (event.target as HTMLInputElement).value;
    if (raw === '') {
      this.textInput.set(null);
      return;
    }

    this.textInput.set(raw);
  }

  onNumberInput(event: Event) {
    if (!this.canExecuteActions()) return;

    const raw = (event.target as HTMLInputElement).value;
    if (raw === '') {
      this.numberInput.set(null);
      return;
    }

    const parsed = Number(raw);
    this.numberInput.set(Number.isNaN(parsed) ? null : parsed);
  }

  submitText() {
    if (!this.canExecuteActions() || this.textInput() == null) return;

    this.sessionStateService.sessionHub()?.submitAnswer(null, this.textInput());
  }

  submitNumber() {
    if (!this.canExecuteActions() || this.numberInput() == null) return;

    this.sessionStateService.sessionHub()?.submitAnswer(this.numberInput(), null);
  }

  selectOption(index: number) {
    if (!this.canExecuteActions()) return;

    this.sessionStateService.sessionHub()?.submitAnswer(index, null);
  }

  protected readonly btnClass = btnClass;
  protected readonly inputClass = inputClass;
}
