import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { BsModalService } from 'ngx-bootstrap/modal';
import { AuthenticationService } from 'src/app/authentication/authentication.service';
import { MyGameState, MyGameStateParticipant } from '../models/my-game-state';
import { MyGameChangePlayerScoreComponent } from '../my-game-change-player-score/my-game-change-player-score.component';
import { MyGameService } from '../my-game.service';

@Component({
    selector: 'app-my-game-player',
    templateUrl: './my-game-player.component.html',
    styleUrls: ['./my-game-player.component.scss'],
    standalone: false
})
export class MyGamePlayerComponent implements OnInit {
  @Input() player!: MyGameStateParticipant;
  @Input() state!: MyGameState;
  @Input() avatars!: Map<string, string>;

  userId!: string;

  constructor(
    private authenticationService: AuthenticationService,
    private myGameService: MyGameService,
    private modalService: BsModalService
  ) { }

  ngOnInit(): void {
    this.userId = this.authenticationService.getUserId();
  }

  get isShowman(): boolean {
    return this.state.showman.id == this.player.id;
  }

  get avatar(): string {
    return this.avatars.has(this.player.id)
      ? (this.avatars.get(this.player.id) || '')
      : 'https://static.wikia.nocookie.net/siivagunner/images/4/40/Gachimuchi.jpg';
  }

  get isSelecting(): boolean {
    return !this.state.displayingCorrectAnswer &&
        !this.state.presentingRound &&
        (
          this.state.userSelectingPlayer === this.player.id ||
          this.state.userSelectingQuestion === this.player.id ||
          this.state.userAnsweringQuestion === this.player.id ||
          this.state.userMakingABet === this.player.id ||
          this.state.userRemovingTheme === this.player.id ||
          (this.state.userAwaitingFinaleDecision != null && this.player.id === this.state.showman.id)
        );
  }

  get isSelectable(): boolean {
    return !this.player.isDisconnected &&
      this.player.id != '' &&
      this.player.id !== this.state.showman.id &&
      this.player.id !== this.state.userSelectingPlayer &&
      this.state.userSelectingPlayer != null &&
      !this.state.displayingCorrectAnswer;
  }

  get canDisplayQuestionPrice(): boolean {
    return this.player.betPrice != null || this.player.passOnBet;
  }

  get canDisplayPlayerScoreOrReadiness(): boolean {
    return !!this.player.id &&
      !this.isShowman;
  }

  get canChangePlayerScore(): boolean {
    return !!this.player.id && this.state.isStarted && this.userId == this.state.showman.id;
  }

  get betValue(): string {
    return this.player.betHidden
      ? '######'
      : (this.player.passOnBet ? 'Game.Pass' : (this.player.isFullSend ? 'Game.FullSend' : this.player.betPrice?.toString())) || ''
  }

  onReadyClick() {
    if (this.state.isPaused) return;
    this.myGameService
      .ready(this.state.id)
      .subscribe(() => {});
  }

  onPlayerClick() {
    if (this.state.isPaused) return;
    this.myGameService
      .selectPlayer(this.state.id, this.player.id)
      .subscribe(() => {});
  }

  changePlayerScore() {
    this.modalService.show(MyGameChangePlayerScoreComponent, {
      initialState: {
        playerId: this.player.id,
        playerName: this.player.nickName,
        playerScore: this.player.currentScore,
        sessionId: this.state.id
      }
    });
  }
}
