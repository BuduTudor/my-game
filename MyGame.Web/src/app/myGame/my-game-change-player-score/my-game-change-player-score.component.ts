import { Component, OnInit } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup } from '@angular/forms';
import { BsModalRef } from 'ngx-bootstrap/modal';
import { MyGameService } from '../my-game.service';

@Component({
  selector: 'app-my-game-change-player-score',
  templateUrl: './my-game-change-player-score.component.html',
  styleUrls: ['./my-game-change-player-score.component.scss']
})
export class MyGameChangePlayerScoreComponent implements OnInit {
  scoreForm!: UntypedFormGroup;
  sessionId!: string;
  playerName!: string;
  playerScore!: number;
  playerId!: string;

  constructor(
    public bsModalRef: BsModalRef,
    private formBuilder: UntypedFormBuilder,
    private myGameService: MyGameService
  ) { }

  ngOnInit(): void {
    this.scoreForm = this.formBuilder.group({
      score: this.playerScore
    });
  }

  changeScore() {
    this.myGameService.changePlayerScore(this.sessionId, {
      playerId: this.playerId,
      score: this.scoreForm.get('score')?.value || this.playerScore
    }).subscribe(() => {
      this.bsModalRef.hide();
    });
  }

  cancel() {
    this.bsModalRef.hide();
  }
}
