import { Component, computed, inject, linkedSignal } from '@angular/core';
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionPlayAreaState } from "@/src/app/sessions/models/session-play-area-state";
import { PackageQuestionItem } from "@/src/app/packages/models/package-question-item";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";
import { SessionActionKind } from "@/src/app/sessions/models/session-action-kind";
import { MediaType } from "@/src/app/packages/models/media-type";
import { PackageAnswerType } from "@/src/app/packages/models/package-answer-type";
import { ProfileService } from "@/src/app/authentication/profile.service";
import {
  SessionQuestionTextItemComponent
} from "@/src/app/sessions/session-question/session-question-text-item/session-question-text-item.component";
import {
  SessionQuestionImageItemComponent
} from "@/src/app/sessions/session-question/session-question-image-item/session-question-image-item.component";
import {
  SessionQuestionAudioItemComponent
} from "@/src/app/sessions/session-question/session-question-audio-item/session-question-audio-item.component";
import {
  SessionQuestionVideoItemComponent
} from "@/src/app/sessions/session-question/session-question-video-item/session-question-video-item.component";
import {
  SessionQuestionHtmlItemComponent
} from "@/src/app/sessions/session-question/session-question-html-item/session-question-html-item.component";
import {
  SessionQuestionAnswerInputComponent
} from "@/src/app/sessions/session-question/session-question-answer-input/session-question-answer-input.component";
import { TranslateService } from "@ngx-translate/core";

const sameItems = (a: PackageQuestionItem[], b: PackageQuestionItem[]) => a.length == b.length && a.every((item, index) => item.Id == b[index].Id);

@Component({
  imports: [
    SessionQuestionTextItemComponent,
    SessionQuestionImageItemComponent,
    SessionQuestionAudioItemComponent,
    SessionQuestionVideoItemComponent,
    SessionQuestionHtmlItemComponent,
    SessionQuestionAnswerInputComponent
  ],
  selector: 'mg-session-question',
  styleUrl: './session-question.component.scss',
  templateUrl: './session-question.component.html',
})
export class SessionQuestionComponent {
  private sessionStateService = inject(SessionStateService);
  private profileService = inject(ProfileService);
  private translateService = inject(TranslateService);

  visible = computed(() => {
    const state = this.sessionStateService.state();
    return (state.PlayAreaState == SessionPlayAreaState.DisplayingSelectedQuestion) &&
      this.question() != null;
  });
  private items = computed(() => {
    const question = this.question();
    return question == null ? [] : question.QuestionItems;
  }, { equal: sameItems });
  private itemIndex = linkedSignal({ source: this.items, computation: () => 0 });
  currentItem = computed(() => this.items()[this.itemIndex()]);

  playing = computed(() => {
    const state = this.sessionStateService.state();
    return this.question() != null &&
      state.RunningState == SessionRunningState.Running &&
      state.Action.Kind != SessionActionKind.Answer;
  });

  price = computed(() => this.sessionStateService.state().QuestionPrice ?? this.question()?.DisplayPrice ?? 0)

  pointTarget = computed(() => {
    const state = this.sessionStateService.state();
    const question = this.question();
    if (question == null || question.AnswerType != PackageAnswerType.Point) return false;

    const me = this.profileService.userId();
    const player = state.Players.find(x => x.Id == me);

    return state.RunningState == SessionRunningState.Running &&
      player != null &&
      !player.Tried &&
      player.PointAnswer == null &&
      state.Action.Kind == SessionActionKind.WriteAnswer &&
      (state.Action.Actor == null || state.Action.Actor == me);
  });


  header = computed(() => {
    this.profileService.language();

    const question = this.question();
    if (question == null) return '';

    let result = this.translateService.instant('Game.Price') + ': ' + question.DisplayPrice;
    if (question.Theme != null)
      result += ' - ' + this.translateService.instant('Game.Theme') + ': ' + question.Theme;
    if (question.Comments != null)
      result += ' - ' + this.translateService.instant('Game.Comments') + ': ' + question.Comments;

    if (question.QuestionItems.length >= 2 &&
        question.QuestionItems[0].MediaType === MediaType.Text &&
        question.QuestionItems[1].MediaType !== MediaType.Text)
    {
      result += ' - ' + question.QuestionItems[0].Value;
    }
    return result;
  });

  onPointClicked(point: { x: number, y: number }) {
    if (!this.pointTarget()) return;

    this.sessionStateService.sessionHub()?.submitAnswer(null, `${point.x},${point.y}`);
  }

  get question() {
    return this.sessionStateService.question;
  }

  onPartFinished() {
    const items = this.items();
    let next = this.itemIndex() + 1;

    while (next < items.length && items[next].Value == null) {
      ++next;
    }

    if (next < items.length) {
      this.itemIndex.set(next);
    }
  }

  protected readonly MediaType = MediaType;
}
