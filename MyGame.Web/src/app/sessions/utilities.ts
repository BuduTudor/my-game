import { effect } from '@angular/core';
import { environment } from '@/src/environments/environment';

export function assetUrl(content: string | null): string | null {
  return content !== null
    ? `${environment.baseUrl}${content ?? ''}`
    : null;
}

export function emitAfter(delayMs: () => number, done: () => void): void {
  effect(onCleanup => {
    const id = setTimeout(done, delayMs());
    onCleanup(() => clearTimeout(id));
  });
}
