import { Component, computed, input, output } from '@angular/core';
import { PackageQuestionItem } from "@/src/app/packages/models/package-question-item";
import { emitAfter } from "@/src/app/sessions/utilities";

@Component({
  imports: [],
  selector: 'mg-session-question-text-item',
  styleUrl: './session-question-text-item.component.scss',
  templateUrl: './session-question-text-item.component.html',
})
export class SessionQuestionTextItemComponent {
  item = input.required<PackageQuestionItem>();
  finished = output<void>();

  lines = computed(() => (this.item().Value ?? '').split(/\r?\n/));

  constructor() {
    emitAfter(
      () => ((this.item().Value ?? '').length / 20) * 1000 + 2000,
      () => this.finished.emit()
    );
  }
}
