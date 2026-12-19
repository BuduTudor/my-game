import { Injectable, signal } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class MediaVolumeService {
  private readonly _volume = signal(1);
  readonly volume = this._volume.asReadonly();

  set(value: number): void {
    this._volume.set(Math.min(Math.max(value, 0), 1));
  }
}
