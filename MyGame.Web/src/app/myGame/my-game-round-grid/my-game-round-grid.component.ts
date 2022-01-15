import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { AuthenticationService } from 'src/app/authentication/authentication.service';
import { MyGameState, MyGameStateRoundTheme, MyGameStateRoundThemeQuestion } from '../models/my-game-state';
import { MyGameService } from '../my-game.service';

@Component({
  selector: 'app-my-game-round-grid',
  templateUrl: './my-game-round-grid.component.html',
  styleUrls: ['./my-game-round-grid.component.scss']
})
export class MyGameRoundGridComponent implements OnInit {
  @Input() state!: MyGameState;

  userId: string = '';

  constructor(
    private authenticationService: AuthenticationService,
    private myGameService: MyGameService
  ) { }

  ngOnInit(): void {
    this.userId = this.authenticationService.getUserId();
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
