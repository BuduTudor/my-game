import { Component, Input, OnChanges, OnInit, SimpleChanges } from '@angular/core';
import { AuthenticationService } from 'src/app/authentication/authentication.service';
import { MyGameState, MyGameStateParticipant } from '../models/my-game-state';
import { MyGameService } from '../my-game.service';

@Component({
    selector: 'app-my-game-players',
    templateUrl: './my-game-players.component.html',
    styleUrls: ['./my-game-players.component.scss'],
    standalone: false
})
export class MyGamePlayersComponent implements OnInit, OnChanges {
  @Input() state!: MyGameState;
  @Input() avatars!: Map<string, string>;

  players: MyGameStateParticipant[] = [];

  userId!: string;

  constructor(
    private authenticationService: AuthenticationService,
    private myGameService: MyGameService
  ) { }

  get canAddPlayers(): boolean {
    return this.userId == this.state.showman.id && this.state.maximumNumberOfPlayers < 8;
  }

  ngOnInit(): void {
    this.userId = this.authenticationService.getUserId();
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

  addPlayer() {
    this.myGameService.addPlayer(this.state.id).subscribe(() => {});
  }
}
