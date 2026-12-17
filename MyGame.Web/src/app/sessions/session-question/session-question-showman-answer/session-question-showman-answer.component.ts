import { Component, computed, inject } from '@angular/core';
import { TranslatePipe } from "@ngx-translate/core";
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { ProfileService } from "@/src/app/authentication/profile.service";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";
import { PackageAnswerType } from "@/src/app/packages/models/package-answer-type";
import { SessionActionKind } from "@/src/app/sessions/models/session-action-kind";
import { SessionPlayAreaState } from "@/src/app/sessions/models/session-play-area-state";
import { btnClass } from "@/src/app/shared/forms/ui";

@Component({
  imports: [
    TranslatePipe
  ],
  selector: 'mg-session-question-showman-answer',
  styleUrl: './session-question-showman-answer.component.scss',
  templateUrl: './session-question-showman-answer.component.html',
})
export class SessionQuestionShowmanAnswerComponent {
  private sessionStateService = inject(SessionStateService);
  private profileService = inject(ProfileService);

  canDisplayAnswer = computed(() =>
    this.sessionStateService.state().Showman.Id === this.profileService.userId() &&
    this.question() != null);
  canDisplayDecisionControls = computed(() => {
    const state = this.sessionStateService.state()

    if (state.Action.Kind === SessionActionKind.Decide) return state.Showman.Id === this.profileService.userId();

    return state.PlayAreaState == SessionPlayAreaState.DisplayingSelectedQuestion &&
      state.Action.Actor != null &&
      state.Action.Kind == SessionActionKind.Answer &&
      this.question()?.AnswerType != PackageAnswerType.Selection;
  });
  canDecide = computed(() => {
    return this.canDisplayDecisionControls() &&
      this.sessionStateService.state().RunningState == SessionRunningState.Running;
  });

  get question() {
    return this.sessionStateService.question;
  }

  decide(correct: boolean) {
    if (!this.canDecide()) return;

    this.sessionStateService.sessionHub()?.submitAnswerCorrectness(correct);
  }

  protected readonly btnClass = btnClass;
}
