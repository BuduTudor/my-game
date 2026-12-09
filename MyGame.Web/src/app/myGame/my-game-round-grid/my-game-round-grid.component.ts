import { Component, Input, OnDestroy, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { Observable, Subscription } from 'rxjs';
import { MyGameState, MyGameStateRoundTheme, MyGameStateRoundThemeQuestion } from '../models/my-game-state';
import { MyGameService } from '../my-game.service';
import { NgClass } from '@angular/common';
import { ProfileService } from '@/src/app/authentication/profile.service';

@Component({
    selector: 'app-my-game-round-grid',
    templateUrl: './my-game-round-grid.component.html',
    styleUrls: ['./my-game-round-grid.component.scss'],
    changeDetection: ChangeDetectionStrategy.Eager,
    imports: [NgClass]
})
export class MyGameRoundGridComponent implements OnInit, OnDestroy {
  @Input() state!: MyGameState;
  @Input() selectedQuestionObservable!: Observable<string>;

  selectedQuestion: string = '';

  userId: string = '';

  private subscription: Subscription | null = null;

  constructor(
    private profileService: ProfileService,
    private myGameService: MyGameService
  ) { }

  ngOnInit(): void {
    this.userId = this.profileService.userId();
    this.subscription = this.selectedQuestionObservable.subscribe(x => {
      this.selectedQuestion = x;
    });
  }

  ngOnDestroy(): void {
    this.subscription?.unsubscribe();
  }

  trackById(index: number, item: MyGameStateRoundThemeQuestion | MyGameStateRoundTheme) {
    return item.id;
  }

  selectQuestion(questionId: string) {
    // this.myGameService
    //   .selectQuestion(this.state.id, questionId)
    //   .subscribe(() => {});
  }

  removeTheme(themeId: string) {
    // this.myGameService
    //   .removeTheme(this.state.id, themeId)
    //   .subscribe(() => {});
  }

  get canSelectQuestions(): boolean {
    return this.state.isStarted &&
      !this.state.isPaused &&
      this.state.userSelectingQuestion === this.userId;
  }

  get canRemoveTheme(): boolean {
    return this.state.isStarted &&
      !this.state.isPaused &&
      this.state.userRemovingTheme === this.userId;
  }
}
