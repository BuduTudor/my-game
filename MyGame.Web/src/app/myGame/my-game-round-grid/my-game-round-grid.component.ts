import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { AuthenticationService } from 'src/app/authentication/authentication.service';
import { MyGameState, MyGameStateRoundTheme, MyGameStateRoundThemeQuestion } from '../models/my-game-state';

@Component({
  selector: 'app-my-game-round-grid',
  templateUrl: './my-game-round-grid.component.html',
  styleUrls: ['./my-game-round-grid.component.scss']
})
export class MyGameRoundGridComponent implements OnInit {
  @Input() state!: MyGameState;
  @Output() selection: EventEmitter<string> = new EventEmitter<string>();
  @Output() removal: EventEmitter<string> = new EventEmitter<string>();

  userId: string = '';

  constructor(
    private authenticationService: AuthenticationService
  ) { }

  ngOnInit(): void {
    this.userId = this.authenticationService.getUserId();
  }

  trackById(index: number, item: MyGameStateRoundThemeQuestion | MyGameStateRoundTheme) {
    return item.id;
  }

  selectQuestion(questionId: string) {
    this.selection.emit(questionId);
  }

  removeTheme(themeId: string) {
    this.removal.emit(themeId);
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
