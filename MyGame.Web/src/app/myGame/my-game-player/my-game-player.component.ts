import { ChangeDetectionStrategy, Component, Input, OnInit } from '@angular/core';
import { BsModalService } from 'ngx-bootstrap/modal';
import { MyGameState, MyGameStateParticipant } from '../models/my-game-state';
import { MyGameChangePlayerScoreComponent } from '../my-game-change-player-score/my-game-change-player-score.component';
import { MyGameService } from '../my-game.service';
import { NgClass } from '@angular/common';
import { TranslatePipe } from '@ngx-translate/core';
import { ProfileService } from '@/src/app/authentication/profile.service';
import { SessionParticipant } from "@/src/app/sessions/models/session-participant";

@Component({
    selector: 'app-my-game-player',
    templateUrl: './my-game-player.component.html',
    styleUrls: ['./my-game-player.component.scss'],
    imports: [NgClass, TranslatePipe],
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class MyGamePlayerComponent implements OnInit {
  @Input() player!: SessionParticipant;
  @Input() isShowman: boolean = false;

  userId!: string;

  constructor(
    private profileService: ProfileService,
    private myGameService: MyGameService,
    private modalService: BsModalService
  ) { }

  ngOnInit(): void {
    this.userId = this.profileService.userId();
  }

  // get isShowman(): boolean {
  //   return this.state.showman.id == this.player.id;
  // }

  get avatar(): string {
    return this.player.Avatar || 'https://static.wikia.nocookie.net/siivagunner/images/4/40/Gachimuchi.jpg';
  }

  get isSelecting(): boolean {
    return false;
    // return !this.state.displayingCorrectAnswer &&
    //     !this.state.presentingRound &&
    //     (
    //       this.state.userSelectingPlayer === this.player.id ||
    //       this.state.userSelectingQuestion === this.player.id ||
    //       this.state.userAnsweringQuestion === this.player.id ||
    //       this.state.userMakingABet === this.player.id ||
    //       this.state.userRemovingTheme === this.player.id ||
    //       (this.state.userAwaitingFinaleDecision != null && this.player.id === this.state.showman.id)
    //     );
  }
  //
  get isSelectable(): boolean {
    return false;
    // return !this.player.isDisconnected &&
    //   this.player.id != '' &&
    //   this.player.id !== this.state.showman.id &&
    //   this.player.id !== this.state.userSelectingPlayer &&
    //   this.state.userSelectingPlayer != null &&
    //   !this.state.displayingCorrectAnswer;
  }

  get canDisplayQuestionPrice(): boolean {
    return false;
    // return this.player.betPrice != null || this.player.passOnBet;
  }

  get canDisplayPlayerScoreOrReadiness(): boolean {
    return false;
    // return !!this.player.id &&
    //   !this.isShowman;
  }

  get canChangePlayerScore(): boolean {
    return false;
    // return !!this.player.id && this.state.isStarted && this.userId == this.state.showman.id;
  }

  get betValue(): string {
    return '';
    // return this.player.betHidden
    //   ? '######'
    //   : (this.player.passOnBet ? 'Game.Pass' : (this.player.isFullSend ? 'Game.FullSend' : this.player.betPrice?.toString())) || ''
  }

  onReadyClick() {
    // if (this.state.isPaused) return;
    // this.myGameService
    //   .ready(this.state.id)
    //   .subscribe(() => {});
  }

  onPlayerClick() {
    // if (this.state.isPaused) return;
    // this.myGameService
    //   .selectPlayer(this.state.id, this.player.id)
    //   .subscribe(() => {});
  }

  changePlayerScore() {
    // this.modalService.show(MyGameChangePlayerScoreComponent, {
    //   initialState: {
    //     playerId: this.player.id,
    //     playerName: this.player.nickName,
    //     playerScore: this.player.currentScore,
    //     sessionId: this.state.id
    //   }
    // });
  }
}
