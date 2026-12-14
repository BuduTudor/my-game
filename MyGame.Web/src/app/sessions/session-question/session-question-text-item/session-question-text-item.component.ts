import { Component, computed, inject, input, output } from '@angular/core';
import { PackageQuestionItem } from "@/src/app/packages/models/package-question-item";
import { emitAfter } from "@/src/app/sessions/utilities";
import { SessionStateService } from "@/src/app/sessions/session-state.service";

@Component({
  imports: [],
  selector: 'mg-session-question-text-item',
  styleUrl: './session-question-text-item.component.scss',
  templateUrl: './session-question-text-item.component.html',
})
export class SessionQuestionTextItemComponent {
  private sessionStateService = inject(SessionStateService);
  item = input.required<PackageQuestionItem>();
  finished = output<void>();

  lines = computed(() => {
    const question = this.sessionStateService.question();
    const item = this.item();
    let value = this.item().Value ?? '';
    for (const option of question?.AnswerOptions ?? []) {
      if (option.Name == item.Value) {
        value = option.Value ?? value;
      }
    }

    return value.split(/\r?\n/)
  });

  constructor() {
    emitAfter(
      () => this.item().Duration * 1000,
      () => this.finished.emit()
    );
  }
}
