import { Component, Input, OnInit } from '@angular/core';
import { MyGameState } from '../models/my-game-state';

@Component({
    selector: 'app-my-game-player-answer',
    templateUrl: './my-game-player-answer.component.html',
    styleUrls: ['./my-game-player-answer.component.scss'],
    standalone: false
})
export class MyGamePlayerAnswerComponent implements OnInit {
  @Input() state!: MyGameState;

  constructor() { }

  ngOnInit(): void {
  }

  get answer(): string {
    const player = this.state.players.find(x => x.id == this.state.userAwaitingFinaleDecision);
    if (!player) return '';
    return player.answer || 'No Answer';
  }
}
