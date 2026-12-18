import { Component, computed, inject, linkedSignal } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionPlayAreaState } from "@/src/app/sessions/models/session-play-area-state";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";
import { SessionActionKind } from "@/src/app/sessions/models/session-action-kind";
import { PackageQuestionItem } from "@/src/app/packages/models/package-question-item";
import { PackageAnswerType } from "@/src/app/packages/models/package-answer-type";
import { MediaType } from "@/src/app/packages/models/media-type";
import { assetUrl } from "@/src/app/sessions/utilities";
import {
  SessionQuestionAudioItemComponent
} from "@/src/app/sessions/session-question/session-question-audio-item/session-question-audio-item.component";
import {
  SessionQuestionImageItemComponent
} from "@/src/app/sessions/session-question/session-question-image-item/session-question-image-item.component";
import {
  SessionQuestionTextItemComponent
} from "@/src/app/sessions/session-question/session-question-text-item/session-question-text-item.component";
import {
  SessionQuestionVideoItemComponent
} from "@/src/app/sessions/session-question/session-question-video-item/session-question-video-item.component";
import {
  SessionQuestionHtmlItemComponent
} from "@/src/app/sessions/session-question/session-question-html-item/session-question-html-item.component";

const sameItems = (a: PackageQuestionItem[], b: PackageQuestionItem[]) => a.length == b.length && a.every((item, index) => item.Id == b[index].Id);

const parsePoint = (value: string | null | undefined, maxParts: number): { x: number, y: number } | null => {
  if (value == null || value.trim() == '') return null;

  const parts = value.split(',');
  if (parts.length < 2 || parts.length > maxParts) return null;

  const x = Number(parts[0]);
  const y = Number(parts[1]);
  if (!Number.isFinite(x) || !Number.isFinite(y)) return null;

  return { x, y };
};

@Component({
  imports: [
    TranslatePipe,
    SessionQuestionAudioItemComponent,
    SessionQuestionImageItemComponent,
    SessionQuestionTextItemComponent,
    SessionQuestionVideoItemComponent,
    SessionQuestionHtmlItemComponent
  ],
  selector: 'mg-session-question-answer',
  styleUrl: './session-question-answer.component.scss',
  templateUrl: './session-question-answer.component.html',
})
export class SessionQuestionAnswerComponent {
  private sessionStateService = inject(SessionStateService);

  visible = computed(() => {
    const state = this.sessionStateService.state();
    return state.PlayAreaState == SessionPlayAreaState.DisplayingAnswer && this.sessionStateService.question() != null;
  });
  private items = computed(() => {
    const question = this.sessionStateService.question();
    return question == null ? [] : (question.AnswerItems.length == 0 ? [{ MediaType: MediaType.Text, Id: question.Id, Value: question?.RightAnswer, Duration: 0 }] : question.AnswerItems);
  }, { equal: sameItems });
  private itemIndex = linkedSignal({ source: this.items, computation: () => 0 });
  currentItem = computed(() => this.items()[this.itemIndex()]);

  playing = computed(() => {
    const state = this.sessionStateService.state();
    return this.sessionStateService.question() != null &&
      state.RunningState == SessionRunningState.Running &&
      state.Action.Kind != SessionActionKind.Answer;
  });

  isPointReveal = computed(() => {
    const question = this.sessionStateService.question();
    return question != null && question.AnswerType == PackageAnswerType.Point;
  });
  rightAnswer = computed(() => {
    const answer = this.sessionStateService.question()?.RightAnswer;
    return answer == null || answer.trim() === '' ? null : answer;
  });
  canDisplayRightAnswerHeader = computed(() => {
    const question = this.sessionStateService.question();
    return this.visible() && !this.isPointReveal() && this.rightAnswer() != null &&
      (question?.AnswerItems.length ?? 0) > 0;
  });
  pointImage = computed(() => {
    const question = this.sessionStateService.question();
    const image = question?.QuestionItems.find(x => x.MediaType == MediaType.Image);
    return image != null ? assetUrl(image.Value) : null;
  });
  rightPoint = computed(() => parsePoint(this.sessionStateService.question()?.RightAnswer, 3));
  pointDeviation = computed(() => this.sessionStateService.question()?.AnswerDeviation ?? 0.02);
  pointAnswers = computed(() => {
    const state = this.sessionStateService.state();
    return state.Players.flatMap(player => {
      const point = parsePoint(player.PointAnswer, 2);
      return point == null ? [] : [{ player, point }];
    });
  });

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
