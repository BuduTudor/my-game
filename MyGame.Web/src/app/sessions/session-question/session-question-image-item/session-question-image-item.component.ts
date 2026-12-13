import { Component, computed, input, output } from '@angular/core';
import { PackageQuestionItem } from "@/src/app/packages/models/package-question-item";
import { assetUrl, emitAfter } from "@/src/app/sessions/utilities";
import { TranslatePipe } from "@ngx-translate/core";

@Component({
  imports: [
    TranslatePipe
  ],
  selector: 'mg-session-question-image-item',
  styleUrl: './session-question-image-item.component.scss',
  templateUrl: './session-question-image-item.component.html',
})
export class SessionQuestionImageItemComponent {
  item = input.required<PackageQuestionItem>();
  finished = output<void>();

  url = computed(() => assetUrl(this.item().Value));
  hasImage = computed(() => this.url() !== null);

  constructor() {
    emitAfter(() => this.item().Duration * 1000, () => this.finished.emit());
  }
}
