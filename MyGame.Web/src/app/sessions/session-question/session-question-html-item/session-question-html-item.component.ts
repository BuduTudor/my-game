import { Component, computed, inject, input, output } from '@angular/core';
import { PackageQuestionItem } from "@/src/app/packages/models/package-question-item";
import { assetUrl, emitAfter } from "@/src/app/sessions/utilities";
import { TranslatePipe } from "@ngx-translate/core";
import { DomSanitizer } from "@angular/platform-browser";

@Component({
  imports: [
    TranslatePipe
  ],
  selector: 'mg-session-question-html-item',
  styleUrl: './session-question-html-item.component.scss',
  templateUrl: './session-question-html-item.component.html',
})
export class SessionQuestionHtmlItemComponent {
  private readonly sanitizer = inject(DomSanitizer);
  item = input.required<PackageQuestionItem>();
  finished = output<void>();

  url = computed(() => {
    const path = assetUrl(this.item().Value);
    return path != null
      ? this.sanitizer.bypassSecurityTrustResourceUrl(path)
      : null;
  });
  hasHtml = computed(() => this.url() !== null);

  constructor() {
    emitAfter(() => this.item().Duration * 1000, () => this.finished.emit());
  }
}
