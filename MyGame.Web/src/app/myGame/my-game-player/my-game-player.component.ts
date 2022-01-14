import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { AuthenticationService } from 'src/app/authentication/authentication.service';
import { MyGameState, MyGameStateParticipant } from '../models/my-game-state';

@Component({
  selector: 'app-my-game-player',
  templateUrl: './my-game-player.component.html',
  styleUrls: ['./my-game-player.component.scss']
})
export class MyGamePlayerComponent implements OnInit {
  @Input() player!: MyGameStateParticipant;
  @Input() state!: MyGameState;
  @Input() avatars!: Map<string, string>;
  @Output() ready: EventEmitter<string> = new EventEmitter();
  @Output() selected: EventEmitter<string> = new EventEmitter();

  userId!: string;

  constructor(
    private authenticationService: AuthenticationService
  ) { }

  ngOnInit(): void {
    this.userId = this.authenticationService.getUserId();
  }

  get isShowman(): boolean {
    return !!this.player.id && this.state.showman.id == this.player.id;
  }

  get isUser(): boolean {
    return !!this.player.id &&
      this.player.id == this.userId &&
      this.state.showman.id != this.userId;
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
    return this.player.betPrice != null;
  }

  onReadyClick() {
    this.ready.emit('');
  }

  onPlayerClick() {
    this.selected.emit(this.player.id);
  }
}
