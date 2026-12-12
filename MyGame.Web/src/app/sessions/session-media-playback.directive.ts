import { DestroyRef, Directive, effect, ElementRef, inject, input } from '@angular/core';

@Directive({
  selector: 'audio[mgPlayback], video[mgPlayback]',
  host: { '(canplay)': 'sync()' }
})
export class SessionMediaPlaybackDirective {
  readonly playing = input.required<boolean>({ alias: 'mgPlayback' });

  private readonly media = inject<ElementRef<HTMLMediaElement>>(ElementRef).nativeElement;

  constructor() {
    effect(() => {
      this.playing();
      this.sync();
    });
    inject(DestroyRef).onDestroy(() => this.media.pause());
  }

  sync(): void {
    if (this.playing() && !this.media.ended) {
      this.media.play().catch(() => {
        console.error('Failed to play media');
      });
    } else {
      this.media.pause();
    }
  }
}
