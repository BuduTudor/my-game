import { Component, computed, inject, input, output, signal } from '@angular/core';
import { PackageQuestionItem } from "@/src/app/packages/models/package-question-item";
import { assetUrl } from "@/src/app/sessions/utilities";
import { SessionMediaPlaybackDirective } from "@/src/app/sessions/session-media-playback.directive";
import { TranslatePipe } from "@ngx-translate/core";
import { MediaVolumeService } from "@/src/app/sessions/media-volume.service";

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
  private mediaVolumeService = inject(MediaVolumeService);
  item = input.required<PackageQuestionItem>();
  playing = input.required<boolean>();
  finished = output<void>();
  errored = signal(false);
  readonly volume = computed(() => this.mediaVolumeService.volume());

  url = computed(() => assetUrl(this.item().Value));
  hasVideo = computed(() => this.url() !== null && !this.errored());

  onMediaError(): void {
    this.errored.set(true);
    this.finished.emit();
  }
}
