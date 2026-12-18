import { Component, computed, input } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import type { AbstractControl } from '@angular/forms';
import { TranslatePipe } from '@ngx-translate/core';
import { distinctUntilChanged, map, merge, of, startWith, switchMap } from 'rxjs';

interface ErrorState {
  visible: boolean;
  params: Record<string, unknown> | null;
}

const HIDDEN: ErrorState = { visible: false, params: null };

@Component({
  selector: 'mg-form-error',
  imports: [TranslatePipe],
  template: `
    @let s = state();
    @if (s.visible) {
      <div class="mt-1 text-lg text-rose-400">{{ message() | translate: s.params }}</div>
    }
  `,
})
export class FormErrorComponent {
  readonly control = input<AbstractControl | null>(null);
  readonly message = input('');
  readonly error = input<string | null>(null);
  readonly touchedControl = input<AbstractControl | null>(null);

  private readonly config = computed(() => ({
    control: this.control(),
    touched: this.touchedControl() ?? this.control(),
    key: this.error(),
  }));

  protected readonly state = toSignal(
    toObservable(this.config).pipe(
      switchMap(({ control, touched, key }) => {
        if (!control || !touched) {
          return of(HIDDEN);
        }

        const events$ = touched === control
          ? control.events
          : merge(control.events, touched.events);

        return events$.pipe(
          startWith(null),
          map((): ErrorState => {
            if (!touched.touched) {
              return HIDDEN;
            }
            if (key) {
              const value = control.getError(key);
              return value == null
                ? HIDDEN
                : { visible: true, params: typeof value === 'object' ? value : null };
            }
            return control.invalid ? { visible: true, params: null } : HIDDEN;
          }),
        );
      }),
      distinctUntilChanged(
        (a, b) => a.visible === b.visible && JSON.stringify(a.params) === JSON.stringify(b.params),
      ),
    ),
    { initialValue: HIDDEN },
  );
}
