import { Component, computed, inject, linkedSignal } from '@angular/core';
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionPlayAreaState } from "@/src/app/sessions/models/session-play-area-state";
import { PackageQuestionItem } from "@/src/app/packages/models/package-question-item";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";
import { SessionActionKind } from "@/src/app/sessions/models/session-action-kind";
import { MediaType } from "@/src/app/packages/models/media-type";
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

const sameItems = (a: PackageQuestionItem[], b: PackageQuestionItem[]) => a.length == b.length && a.every((item, index) => item.Id == b[index].Id);

@Component({
  imports: [
    SessionQuestionTextItemComponent,
    SessionQuestionImageItemComponent,
    SessionQuestionAudioItemComponent,
    SessionQuestionVideoItemComponent,
    SessionQuestionHtmlItemComponent
  ],
  selector: 'mg-session-question',
  styleUrl: './session-question.component.scss',
  templateUrl: './session-question.component.html',
})
export class SessionQuestionComponent {
  private sessionStateService = inject(SessionStateService);

  question = computed(() => {
    const questions = this.sessionStateService.questions();
    const state = this.sessionStateService.state();
    return state.CurrentQuestion != null && questions.has(state.CurrentQuestion)
      ? questions.get(state.CurrentQuestion)!
      : null;
  });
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
