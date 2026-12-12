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
  selector: 'mg-session-question-audio-item',
  styleUrl: './session-question-audio-item.component.scss',
  templateUrl: './session-question-audio-item.component.html',
})
export class SessionQuestionAudioItemComponent {
  item = input.required<PackageQuestionItem>();
  playing = input.required<boolean>();
  finished = output<void>();

  url = computed(() => assetUrl(this.item().Value));
  hasAudio = computed(() => this.url() !== null);
}
