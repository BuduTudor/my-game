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
  clickable = input<boolean>(false);
  finished = output<void>();
  clicked = output<{ x: number, y: number }>();

  url = computed(() => assetUrl(this.item().Value));
  hasImage = computed(() => this.url() !== null);

  constructor() {
    emitAfter(() => this.item().Duration * 1000, () => this.finished.emit());
  }

  onClick(event: MouseEvent) {
    if (!this.clickable()) return;

    const image = event.currentTarget as HTMLImageElement;
    const rect = image.getBoundingClientRect();
    if (rect.width == 0 || rect.height == 0) return;

    const x = Math.min(1, Math.max(0, (event.clientX - rect.left) / rect.width));
    const y = Math.min(1, Math.max(0, (event.clientY - rect.top) / rect.height));
    this.clicked.emit({ x, y });
  }
}
