import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { MyGameService } from '../my-game.service';
import * as signalR from '@microsoft/signalr';
import { environment } from 'src/environments/environment';
import { AuthenticationService } from 'src/app/authentication/authentication.service';
import { MyGameState } from '../models/my-game-state';
import { MyGameParticipantAvatar } from '../models/my-game-participant-avatar';
import { Subscription, fromEvent, BehaviorSubject, Subject } from 'rxjs';
import { BsModalRef, BsModalService } from 'ngx-bootstrap/modal';
import { MyGameBetComponent } from '../my-game-bet/my-game-bet.component';
import { MyGameFinalRoundAnswerComponent } from '../my-game-final-round-answer/my-game-final-round-answer.component';
import { MyGameFinalRoundBetComponent } from '../my-game-final-round-bet/my-game-final-round-bet.component';
import { NgIf } from '@angular/common';
import { MyGameSidebarComponent } from '../my-game-sidebar/my-game-sidebar.component';
import { MyGameRoundGridComponent } from '../my-game-round-grid/my-game-round-grid.component';
import { MyGameMessageComponent } from '../my-game-message/my-game-message.component';
import { MyGameQuestionComponent } from '../my-game-question/my-game-question.component';
import { MyGameCorrectAnswerComponent } from '../my-game-correct-answer/my-game-correct-answer.component';
import { MyGamePlayerAnswerComponent } from '../my-game-player-answer/my-game-player-answer.component';
import { MyGameTimerComponent } from '../my-game-timer/my-game-timer.component';
import { MyGamePlayersComponent } from '../my-game-players/my-game-players.component';
import { ProfileService } from 'src/app/authentication/profile.service';

@Component({
    selector: 'app-my-game-session',
    templateUrl: './my-game-session.component.html',
    styleUrls: ['./my-game-session.component.scss'],
    imports: [NgIf, MyGameSidebarComponent, MyGameRoundGridComponent, MyGameMessageComponent, MyGameQuestionComponent, MyGameCorrectAnswerComponent, MyGamePlayerAnswerComponent, MyGameTimerComponent, MyGamePlayersComponent]
})
export class MyGameSessionComponent implements OnInit, OnDestroy {
  private sessionId!: string;
  private hubConnection!: signalR.HubConnection;
  state!: MyGameState;
  userId!: string;
  avatars: Map<string, string> = new Map();
  spaceSubscription?: Subscription;
  betModal?: BsModalRef | null;
  finalRoundBetModal?: BsModalRef | null;
  finalRoundAnswerModal?: BsModalRef | null;
  pauseSubject: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(false);
  selectedQuestionSubject: Subject<string> = new Subject<string>();

  constructor(
    private activatedRoute: ActivatedRoute,
    private router: Router,
    private myGameService: MyGameService,
    private authenticationService: AuthenticationService,
    private profileService: ProfileService,
    private modalService: BsModalService
  ) { }

  get questionGridCanBeDisplayed(): boolean {
    return this.state.isStarted &&
      !this.state.presentingRound &&
      !this.state.displayingCorrectAnswer &&
      !this.state.displayingSponsoredMessage &&
      this.state.userMakingABet == null &&
      (
        this.state.currentQuestion == null ||
        this.state.userMakingABet != null ||
        this.state.userRemovingTheme != null ||
        (this.state.userSelectingPlayer != null && this.state.userSelectingPlayer == this.state.showman.id)
      );
  }

  get messageCanBeDisplayed(): boolean {
    return this.state.isStarted &&
      (this.state.presentingRound || this.state.displayingSponsoredMessage);
  }

  get questionCanBeDisplayed(): boolean {
    return this.state.isStarted &&
      this.state.currentQuestion != null &&
      !this.state.displayingCorrectAnswer &&
      !this.state.bettingOnFinalRound &&
      !this.state.displayingSponsoredMessage &&
      this.state.userAwaitingFinaleDecision == null;
  }

  ngOnInit(): void {
    this.activatedRoute.params.subscribe(x => {
      this.sessionId = x.sessionId;
      this.joinSession();
    });
    this.userId = this.profileService.userId();
    this.spaceSubscription = fromEvent<KeyboardEvent>(document, 'keyup')
      .subscribe(x => {
        if (x.keyCode === 32) {
          this.handleSpaceClick();
        }
      });
  }

  ngOnDestroy(): void {
    this.spaceSubscription?.unsubscribe();
    this.hubConnection.stop();
  }

  handleSpaceClick() {
    if (this.state.currentQuestion != null &&
      this.state.userAnsweringQuestion == null &&
      this.state.userMakingABet == null &&
      !this.state.isPaused &&
      !this.state.displayingCorrectAnswer
    ) {
      this.myGameService.answerQuestion(this.sessionId).subscribe(() => {});
    }
  }

  private joinSession() {
    this.myGameService.canJoin(this.sessionId)
      .subscribe({
        next: async () => {
          try {
            await this.createHubConnection();
            await this.startHubListeners();
          } catch {
            this.router.navigate(['/sessions']);
          }
        },
        error: (_) => {
          this.router.navigate(['/sessions']);
        }
      });
  }

  private createHubConnection() {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(`${environment.baseUrl}hubs/session`, { accessTokenFactory: () => this.authenticationService.getJwtToken() })
      .build();
    return this.hubConnection.start().then(() => console.log('Connection started'));
  }

  private async startHubListeners() {
    this.hubConnection.on('GameState', (value: MyGameState) => {
      this.state = value;
      this.pauseSubject.next(this.state.isPaused);

      this.handleBetModal();
      this.handleFinalRoundBetModal();
      this.handleFinalRoundAnswerModal();
    });
    this.hubConnection.on('Avatars', (value: MyGameParticipantAvatar[]) => {
      for (let avatar of value) {
        if (!!avatar.avatar) {
          this.avatars.set(avatar.id, avatar.avatar);
        }
      }
    });
    this.hubConnection.on('PartialUpdate', value => {
      this.state = { ...this.state, ...value };
      this.pauseSubject.next(this.state.isPaused);

      this.handleBetModal();
      this.handleFinalRoundBetModal();
      this.handleFinalRoundAnswerModal();
    });
    this.hubConnection.on('QuestionSelected', value => {
      this.selectedQuestionSubject.next(value);
    })
    await this.hubConnection.send('JoinSession', this.sessionId);
  }

  private handleBetModal() {
    if (this.state.userMakingABet == this.userId && !this.betModal) {
      const player = this.state.players.find(x => x.id == this.userId);
      if (!player) return;

      this.betModal = this.modalService.show(MyGameBetComponent, {
        initialState: {
          sessionId: this.sessionId,
          minValue: this.state.betPrice,
          maxValue: player.currentScore < this.state.betPrice ? this.state.betPrice : player.currentScore,
          mustMakeABet: player?.mustMakeABet || false,
          mustFullSend: player?.mustFullSend || false,
          pauseObservable: this.pauseSubject
        },
        class: 'modal-dialog-centered',
        backdrop: false,
        ignoreBackdropClick: true
      });
      this.betModal.onHide?.subscribe(() => {
        this.betModal = null;
      });
    }

    if (this.state.userMakingABet == null && this.betModal != null) {
      this.betModal.hide();
    }
  }

  private handleFinalRoundBetModal() {
    if (!this.state.bettingOnFinalRound) {
      this.finalRoundBetModal?.hide();
      this.finalRoundBetModal = null;
      return;
    }

    if (!!this.finalRoundBetModal) return;

    const player = this.state.players.find(x => x.id == this.userId);
    if (!player || !!player.betPrice || player.currentScore <= 0) return;

    this.finalRoundBetModal = this.modalService.show(MyGameFinalRoundBetComponent, {
      initialState: {
        sessionId: this.sessionId,
        maxValue: player.currentScore,
        pauseObservable: this.pauseSubject
      },
      class: 'modal-dialog-centered',
      backdrop: false,
      ignoreBackdropClick: true
    });
    this.finalRoundBetModal.onHide?.subscribe(() => {
      this.finalRoundBetModal = null;
    });
  }

  private handleFinalRoundAnswerModal() {
    if (!this.state.answeringFinalRound) {
      this.finalRoundAnswerModal?.hide();
      this.finalRoundAnswerModal = null;
      return;
    }

    if (!!this.finalRoundAnswerModal) return;

    const player = this.state.players.find(x => x.id == this.userId);
    if (!player || !!player.answer || player.currentScore <= 0) return;

    this.finalRoundAnswerModal = this.modalService.show(MyGameFinalRoundAnswerComponent, {
      initialState: {
        sessionId: this.sessionId,
        pauseObservable: this.pauseSubject
      },
      class: 'modal-dialog-centered',
      backdrop: false,
      ignoreBackdropClick: true
    });
    this.finalRoundAnswerModal.onHide?.subscribe(() => {
      this.finalRoundAnswerModal = null;
    });
  }
}
