import { Component, Input, OnChanges, OnInit, SimpleChanges } from '@angular/core';
import { MyGameState, MyGameStateParticipant } from '../models/my-game-state';

@Component({
  selector: 'app-my-game-players',
  templateUrl: './my-game-players.component.html',
  styleUrls: ['./my-game-players.component.scss']
})
export class MyGamePlayersComponent implements OnInit, OnChanges {
  @Input() state!: MyGameState;
  @Input() avatars!: Map<string, string>;

  players: MyGameStateParticipant[] = [];

  constructor() { }

  ngOnInit(): void {
  }

  ngOnChanges(changes: SimpleChanges): void {
    for (let i = 0; i < this.state.maximumNumberOfPlayers; ++i) {
      let player = this.state.players[i] || {
        id: '',
        currentScore: 0,
        nickName: '',
        isDisconnected: false,
        isReady: false,
        isFullSend: false,
        betPrice: null
      };
      this.players[i] = player;
    }
  }
}
