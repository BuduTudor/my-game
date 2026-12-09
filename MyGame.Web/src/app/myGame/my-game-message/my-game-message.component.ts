import { Component, Input, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { of } from 'rxjs';
import { delay } from 'rxjs/operators';
import { MyGameState } from '../models/my-game-state';

import { TranslatePipe } from '@ngx-translate/core';

@Component({
    selector: 'app-my-game-message',
    templateUrl: './my-game-message.component.html',
    styleUrls: ['./my-game-message.component.scss'],
    changeDetection: ChangeDetectionStrategy.Eager,
    imports: [TranslatePipe]
})
export class MyGameMessageComponent implements OnInit {
  @Input() state!: MyGameState;

  displayingThemes: boolean = false;

  constructor() { }

  ngOnInit(): void {
    if (this.state.presentingRound && !this.state.round.isFinal) {
      of(true)
        .pipe(
          delay(2000)
        )
        .subscribe(() => {
          this.displayingThemes = true;
        })
    }
  }
}
