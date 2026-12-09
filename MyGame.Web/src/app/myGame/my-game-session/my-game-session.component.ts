import {Component, inject, OnDestroy, OnInit, ChangeDetectionStrategy} from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription, fromEvent, BehaviorSubject, Subject } from 'rxjs';
import { BsModalRef, BsModalService } from 'ngx-bootstrap/modal';

import { MyGameSidebarComponent } from '../my-game-sidebar/my-game-sidebar.component';
import { MyGameRoundGridComponent } from '../my-game-round-grid/my-game-round-grid.component';
import { MyGameMessageComponent } from '../my-game-message/my-game-message.component';
import { MyGameQuestionComponent } from '../my-game-question/my-game-question.component';
import { MyGameCorrectAnswerComponent } from '../my-game-correct-answer/my-game-correct-answer.component';
import { MyGamePlayerAnswerComponent } from '../my-game-player-answer/my-game-player-answer.component';
import { MyGameTimerComponent } from '../my-game-timer/my-game-timer.component';
import { MyGamePlayersComponent } from '../my-game-players/my-game-players.component';
import { SignalrService } from '@/src/app/shared/signalr/signalr.service';
import { SessionHub } from "../hubs/session.hub";
import { SessionStateService } from "../session-state.service";

@Component({
    selector: 'app-my-game-session',
    templateUrl: './my-game-session.component.html',
    styleUrls: ['./my-game-session.component.scss'],
    changeDetection: ChangeDetectionStrategy.Eager,
    imports: [
    MyGameSidebarComponent,
    // MyGameRoundGridComponent,
    // MyGameMessageComponent,
    // MyGameQuestionComponent,
    // MyGameCorrectAnswerComponent,
    // MyGamePlayerAnswerComponent,
    // MyGameTimerComponent,
    // MyGamePlayersComponent
]
})
export class MyGameSessionComponent implements OnInit, OnDestroy {
  private activatedRoute = inject(ActivatedRoute);
  private router = inject(Router);
  private signalrService = inject(SignalrService);
  private modalService = inject(BsModalService);
  private sessionStateService = inject(SessionStateService);
  private sessionId!: string;
  private sessionHub?: SessionHub;
  userId!: string;
  spaceSubscription?: Subscription;
  betModal?: BsModalRef | null;
  finalRoundBetModal?: BsModalRef | null;
  finalRoundAnswerModal?: BsModalRef | null;
  pauseSubject: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(false);
  selectedQuestionSubject: Subject<string> = new Subject<string>();
  //
  // get questionGridCanBeDisplayed(): boolean {
  //   return this.state.isStarted &&
  //     !this.state.presentingRound &&
  //     !this.state.displayingCorrectAnswer &&
  //     !this.state.displayingSponsoredMessage &&
  //     this.state.userMakingABet == null &&
  //     (
  //       this.state.currentQuestion == null ||
  //       this.state.userMakingABet != null ||
  //       this.state.userRemovingTheme != null ||
  //       (this.state.userSelectingPlayer != null && this.state.userSelectingPlayer == this.state.showman.id)
  //     );
  // }
  //
  // get messageCanBeDisplayed(): boolean {
  //   return this.state.isStarted &&
  //     (this.state.presentingRound || this.state.displayingSponsoredMessage);
  // }
  //
  // get questionCanBeDisplayed(): boolean {
  //   return this.state.isStarted &&
  //     this.state.currentQuestion != null &&
  //     !this.state.displayingCorrectAnswer &&
  //     !this.state.bettingOnFinalRound &&
  //     !this.state.displayingSponsoredMessage &&
  //     this.state.userAwaitingFinaleDecision == null;
  // }

  ngOnInit(): void {
    this.activatedRoute.params.subscribe(x => {
      this.sessionId = x.sessionId;
      this.joinSession();
    });
    // this.userId = this.profileService.userId();
    // this.spaceSubscription = fromEvent<KeyboardEvent>(document, 'keyup')
    //   .subscribe(x => {
    //     if (x.keyCode === 32) {
    //       this.handleSpaceClick();
    //     }
    //   });
  }

  ngOnDestroy(): void {
    this.spaceSubscription?.unsubscribe();
    this.sessionHub?.disconnect();
  }

  get sessionJoined() {
    return this.sessionHub != null;
  }

  // handleSpaceClick() {
  //   if (this.state.currentQuestion != null &&
  //     this.state.userAnsweringQuestion == null &&
  //     this.state.userMakingABet == null &&
  //     !this.state.isPaused &&
  //     !this.state.displayingCorrectAnswer
  //   ) {
  //     this.myGameService.answerQuestion(this.sessionId).subscribe(() => {});
  //   }
  // }

  private async joinSession() {
    try {
      const hub = await this.signalrService.createHubConnection('session');
      const sessionHub = new SessionHub(hub, this.sessionId);
      const joinResult = await sessionHub.join();
      if (!joinResult.Successful || joinResult.State == null) {
        this.router.navigate(['/sessions']);
        return;
      }

      this.sessionHub = sessionHub;
      this.sessionStateService.setState(joinResult.State);

    } catch (error) {
      console.error('Error joining session:', error);
      this.router.navigate(['/sessions']);
    }
  }

  // private async startHubListeners() {
  //   this.hubConnection.on('GameState', (value: MyGameState) => {
  //     this.state = value;
  //     this.pauseSubject.next(this.state.isPaused);
  //
  //     this.handleBetModal();
  //     this.handleFinalRoundBetModal();
  //     this.handleFinalRoundAnswerModal();
  //   });
  //
  //   this.hubConnection.on('PartialUpdate', value => {
  //     this.state = { ...this.state, ...value };
  //     this.pauseSubject.next(this.state.isPaused);
  //
  //     this.handleBetModal();
  //     this.handleFinalRoundBetModal();
  //     this.handleFinalRoundAnswerModal();
  //   });
  //   this.hubConnection.on('QuestionSelected', value => {
  //     this.selectedQuestionSubject.next(value);
  //   })
  //   await this.hubConnection.send('JoinSession', this.sessionId);
  // }
  //
  // private handleBetModal() {
  //   if (this.state.userMakingABet == this.userId && !this.betModal) {
  //     const player = this.state.players.find(x => x.id == this.userId);
  //     if (!player) return;
  //
  //     this.betModal = this.modalService.show(MyGameBetComponent, {
  //       initialState: {
  //         sessionId: this.sessionId,
  //         minValue: this.state.betPrice,
  //         maxValue: player.currentScore < this.state.betPrice ? this.state.betPrice : player.currentScore,
  //         mustMakeABet: player?.mustMakeABet || false,
  //         mustFullSend: player?.mustFullSend || false,
  //         pauseObservable: this.pauseSubject
  //       },
  //       class: 'modal-dialog-centered',
  //       backdrop: false,
  //       ignoreBackdropClick: true
  //     });
  //     this.betModal.onHide?.subscribe(() => {
  //       this.betModal = null;
  //     });
  //   }
  //
  //   if (this.state.userMakingABet == null && this.betModal != null) {
  //     this.betModal.hide();
  //   }
  // }
  //
  // private handleFinalRoundBetModal() {
  //   if (!this.state.bettingOnFinalRound) {
  //     this.finalRoundBetModal?.hide();
  //     this.finalRoundBetModal = null;
  //     return;
  //   }
  //
  //   if (!!this.finalRoundBetModal) return;
  //
  //   const player = this.state.players.find(x => x.id == this.userId);
  //   if (!player || !!player.betPrice || player.currentScore <= 0) return;
  //
  //   this.finalRoundBetModal = this.modalService.show(MyGameFinalRoundBetComponent, {
  //     initialState: {
  //       sessionId: this.sessionId,
  //       maxValue: player.currentScore,
  //       pauseObservable: this.pauseSubject
  //     },
  //     class: 'modal-dialog-centered',
  //     backdrop: false,
  //     ignoreBackdropClick: true
  //   });
  //   this.finalRoundBetModal.onHide?.subscribe(() => {
  //     this.finalRoundBetModal = null;
  //   });
  // }
  //
  // private handleFinalRoundAnswerModal() {
  //   if (!this.state.answeringFinalRound) {
  //     this.finalRoundAnswerModal?.hide();
  //     this.finalRoundAnswerModal = null;
  //     return;
  //   }
  //
  //   if (!!this.finalRoundAnswerModal) return;
  //
  //   const player = this.state.players.find(x => x.id == this.userId);
  //   if (!player || !!player.answer || player.currentScore <= 0) return;
  //
  //   this.finalRoundAnswerModal = this.modalService.show(MyGameFinalRoundAnswerComponent, {
  //     initialState: {
  //       sessionId: this.sessionId,
  //       pauseObservable: this.pauseSubject
  //     },
  //     class: 'modal-dialog-centered',
  //     backdrop: false,
  //     ignoreBackdropClick: true
  //   });
  //   this.finalRoundAnswerModal.onHide?.subscribe(() => {
  //     this.finalRoundAnswerModal = null;
  //   });
  // }
}
