import { Component, Input, OnDestroy, OnInit } from '@angular/core';
import { Observable, Subscription } from 'rxjs';
import { AuthenticationService } from 'src/app/authentication/authentication.service';
import { MyGameState, MyGameStateRoundTheme, MyGameStateRoundThemeQuestion } from '../models/my-game-state';
import { MyGameService } from '../my-game.service';

@Component({
    selector: 'app-my-game-round-grid',
    templateUrl: './my-game-round-grid.component.html',
    styleUrls: ['./my-game-round-grid.component.scss'],
    standalone: false
})
export class MyGameRoundGridComponent implements OnInit, OnDestroy {
  @Input() state!: MyGameState;
  @Input() selectedQuestionObservable!: Observable<string>;

  selectedQuestion: string = '';

  userId: string = '';

  private subscription: Subscription | null = null;

  constructor(
    private authenticationService: AuthenticationService,
    private myGameService: MyGameService
  ) { }

  ngOnInit(): void {
    this.userId = this.authenticationService.getUserId();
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
    this.myGameService
      .selectQuestion(this.state.id, questionId)
      .subscribe(() => {});
  }

  removeTheme(themeId: string) {
    this.myGameService
      .removeTheme(this.state.id, themeId)
      .subscribe(() => {});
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
