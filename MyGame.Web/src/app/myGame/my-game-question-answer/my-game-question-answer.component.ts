import { Component, Input, OnInit } from '@angular/core';
import { AuthenticationService } from 'src/app/authentication/authentication.service';
import { MyGameState } from '../models/my-game-state';
import { MyGameService } from '../my-game.service';

@Component({
    selector: 'app-my-game-question-answer',
    templateUrl: './my-game-question-answer.component.html',
    styleUrls: ['./my-game-question-answer.component.scss'],
    standalone: false
})
export class MyGameQuestionAnswerComponent implements OnInit {
  @Input() state!: MyGameState;

  userId!: string;

  constructor(
    private myGameService: MyGameService,
    private authenticationService: AuthenticationService
  ) { }

  ngOnInit(): void {
    this.userId = this.authenticationService.getUserId();
  }

  handleDecision(value: boolean) {
    this.myGameService
      .submitShowmanQuestionDecision(this.state.id, value)
      .subscribe(() => {});
  }
}
