import { Component, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { NonNullableFormBuilder, FormGroup, FormControl, ReactiveFormsModule } from '@angular/forms';
import { BsModalRef } from 'ngx-bootstrap/modal';
import { MyGameService } from '../my-game.service';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
    selector: 'app-my-game-change-player-score',
    templateUrl: './my-game-change-player-score.component.html',
    styleUrls: ['./my-game-change-player-score.component.scss'],
    changeDetection: ChangeDetectionStrategy.Eager,
    imports: [ReactiveFormsModule, TranslatePipe]
})
export class MyGameChangePlayerScoreComponent implements OnInit {
  scoreForm!: FormGroup<{
    score: FormControl<number>
  }>;
  sessionId!: string;
  playerName!: string;
  playerScore!: number;
  playerId!: string;

  constructor(
    public bsModalRef: BsModalRef,
    private formBuilder: NonNullableFormBuilder,
    private myGameService: MyGameService
  ) { }

  ngOnInit(): void {
    this.scoreForm = this.formBuilder.group({
      score: this.playerScore
    });
  }

  changeScore() {
    // this.myGameService.changePlayerScore(this.sessionId, {
    //   playerId: this.playerId,
    //   score: this.scoreForm.value.score || this.playerScore
    // }).subscribe(() => {
    //   this.bsModalRef.hide();
    // });
  }

  cancel() {
    this.bsModalRef.hide();
  }
}
