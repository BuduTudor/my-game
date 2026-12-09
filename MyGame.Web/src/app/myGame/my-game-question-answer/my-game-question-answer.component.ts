import { Component, Input, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { AuthenticationService } from '@/src/app/authentication/authentication.service';
import { MyGameState } from '../models/my-game-state';
import { MyGameService } from '../my-game.service';

import { TranslatePipe } from '@ngx-translate/core';
import { ProfileService } from '@/src/app/authentication/profile.service';

@Component({
    selector: 'app-my-game-question-answer',
    templateUrl: './my-game-question-answer.component.html',
    styleUrls: ['./my-game-question-answer.component.scss'],
    changeDetection: ChangeDetectionStrategy.Eager,
    imports: [TranslatePipe]
})
export class MyGameQuestionAnswerComponent implements OnInit {
  @Input() state!: MyGameState;

  userId!: string;

  constructor(
    private myGameService: MyGameService,
    private profileService: ProfileService
  ) { }

  ngOnInit(): void {
    this.userId = this.profileService.userId();
  }

  handleDecision(value: boolean) {
    // this.myGameService
    //   .submitShowmanQuestionDecision(this.state.id, value)
    //   .subscribe(() => {});
  }
}
