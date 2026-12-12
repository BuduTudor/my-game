import { Component, computed, input, output } from '@angular/core';
import { PackageQuestionItem } from "@/src/app/packages/models/package-question-item";
import { assetUrl } from "@/src/app/sessions/utilities";
import { SessionMediaPlaybackDirective } from "@/src/app/sessions/session-media-playback.directive";
import { TranslatePipe } from "@ngx-translate/core";

@Component({
  imports: [
    SessionMediaPlaybackDirective,
    TranslatePipe
  ],
  selector: 'mg-session-question-video-item',
  styleUrl: './session-question-video-item.component.scss',
  templateUrl: './session-question-video-item.component.html',
})
export class SessionQuestionVideoItemComponent {
  item = input.required<PackageQuestionItem>();
  playing = input.required<boolean>();
  finished = output<void>();

  url = computed(() => assetUrl(this.item().Value));
  hasVideo = computed(() => this.url() !== null);
}
