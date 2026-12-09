import { Component, Input, OnChanges, OnInit, SimpleChanges, ChangeDetectionStrategy } from '@angular/core';
import { Subscription, timer } from 'rxjs';
import { MyGameState } from '../models/my-game-state';

@Component({
    selector: 'app-my-game-timer',
    templateUrl: './my-game-timer.component.html',
    changeDetection: ChangeDetectionStrategy.Eager,
    styleUrls: ['./my-game-timer.component.scss']
})
export class MyGameTimerComponent implements OnInit, OnChanges {
  @Input() state!: MyGameState;

  private timerSubscription?: Subscription | null;

  widthStyle: string = '0%';
  transitionStyle: string = 'width 0s linear';

  constructor() { }

  ngOnInit(): void {
  }

  ngOnChanges(changes: SimpleChanges): void {
    const previousTimer = (changes.state.previousValue as MyGameState)?.timer;
    const currentTimer = (changes.state.currentValue as MyGameState).timer;

    if (previousTimer != null &&
      currentTimer != null &&
      previousTimer.timeRemaining == currentTimer.timeRemaining &&
      previousTimer.totalTime == currentTimer.totalTime
    ) {
      return;
    }

    this.timerSubscription?.unsubscribe();
    this.timerSubscription = null;
    this.transitionStyle = 'width 0s linear';

    if (currentTimer === null ||
      currentTimer.timeRemaining <= 0 ||
      this.state.presentingRound ||
      this.state.displayingCorrectAnswer ||
      this.state.displayingSponsoredMessage
    ) {
      this.widthStyle = '0%';
      return;
    }

    let timeRemaining = currentTimer.timeRemaining;
    let totalTime = currentTimer.totalTime;
    if (Math.abs(timeRemaining - totalTime) < 500) {
      timeRemaining = totalTime;
    }

    this.widthStyle = `${(timeRemaining / totalTime) * 100}%`;

    if (this.state.isPaused) return;

    setTimeout(() => {
      this.transitionStyle = 'width 1s linear';

      this.timerSubscription = timer(0, 1000).subscribe(() => {
        timeRemaining -= 1000;

        if (timeRemaining < -500) {
          this.timerSubscription?.unsubscribe();
          this.timerSubscription = null;
          this.widthStyle = '0%';
        } else {
          this.widthStyle = `${(timeRemaining / totalTime) * 100}%`;
        }
      });
    }, 50);
  }
}
