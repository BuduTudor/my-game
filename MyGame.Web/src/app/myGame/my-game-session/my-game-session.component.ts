import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { MyGameService } from '../my-game.service';
import * as signalR from '@microsoft/signalr';
import { environment } from 'src/environments/environment';
import { AuthenticationService } from 'src/app/authentication/authentication.service';
import { MyGameState, MyGameStateParticipant, MyGameStateTimer } from '../models/my-game-state';
import { MyGameParticipantAvatar } from '../models/my-game-participant-avatar';
import { Subscription, fromEvent, timer } from 'rxjs';
import { BsModalRef, BsModalService } from 'ngx-bootstrap/modal';
import { MyGameBetComponent } from '../my-game-bet/my-game-bet.component';
import { MyGameFinalRoundAnswerComponent } from '../my-game-final-round-answer/my-game-final-round-answer.component';

@Component({
  selector: 'app-my-game-session',
  templateUrl: './my-game-session.component.html',
  styleUrls: ['./my-game-session.component.scss']
})
export class MyGameSessionComponent implements OnInit {
  private sessionId!: string;
  private hubConnection!: signalR.HubConnection;
  private previousTimer?: MyGameStateTimer;
  state!: MyGameState;
  players: MyGameStateParticipant[] = [];
  userId!: string;
  avatars: Map<string, string> = new Map();
  displayTimer: boolean = false;
  timerPercentage: number = 100;
  timerSubscription?: Subscription | null;
  spaceSubscription?: Subscription;
  betModal?: BsModalRef | null;
  answerModal?: BsModalRef | null;

  constructor(
    private activatedRoute: ActivatedRoute,
    private router: Router,
    private myGameService: MyGameService,
    private authenticationService: AuthenticationService,
    private modalService: BsModalService
  ) { }

  get questionGridCanBeDisplayed(): boolean {
    return this.state.isStarted &&
      !this.state.presentingRound &&
      !this.state.displayingCorrectAnswer &&
      (
        this.state.currentQuestion == null ||
        this.state.userMakingABet != null ||
        this.state.userRemovingTheme != null ||
        this.state.userSelectingPlayer != null ||
        this.state.userSelectingQuestion != null
      );
  }

  get roundPresentationCanBeDisplayed(): boolean {
    return this.state.isStarted &&
      !this.state.isPaused &&
      this.state.presentingRound;
  }

  get questionCanBeDisplayed(): boolean {
    return this.state.isStarted &&
      this.state.currentQuestion != null &&
      this.state.userMakingABet == null &&
      !this.state.displayingCorrectAnswer &&
      this.state.userAwaitingFinaleDecision == null;
  }

  ngOnInit(): void {
    this.activatedRoute.params.subscribe(x => {
      this.sessionId = x.sessionId;
      this.joinSession();
    });
    this.userId = this.authenticationService.getUserId();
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

  onUserReady(): void {
    this.myGameService.ready(this.sessionId).subscribe(() => {});
  }

  handleQuestionSelected(questionId: string) {
    this.myGameService.selectQuestion(this.sessionId, questionId).subscribe(() => {});
  }

  handlePlayerSelected(playerId: string) {
    this.myGameService.selectPlayer(this.sessionId, playerId).subscribe(() => {});
  }

  start() {
    this.myGameService.startSession(this.sessionId).subscribe(() => {});
  }

  pause() {
    this.myGameService.pauseSession(this.sessionId).subscribe(() => {});
  }

  restart() {
    this.myGameService.restartSession(this.sessionId).subscribe(() => {});
  }

  handleSpaceClick() {
    if (this.state.currentQuestion != null &&
      this.state.userAnsweringQuestion == null &&
      this.state.userMakingABet == null &&
      !this.state.isPaused &&
      !this.state.displayingCorrectAnswer &&
      !this.state.wrongAnswers.some(x => x === this.userId)
    ) {
      this.myGameService.answerQuestion(this.sessionId).subscribe(() => {});
    }
  }

  handleQuestionDecision(value: boolean) {
    this.myGameService.submitShowmanQuestionDecision(this.sessionId, value).subscribe(() => {});
  }

  nextRound() {
    this.myGameService.nextRound(this.sessionId).subscribe(() => {});
  }

  handleThemeRemoval(themeId: string) {
    this.myGameService.removeTheme(this.sessionId, themeId).subscribe(() => {});
  }

  private joinSession() {
    this.myGameService.joinSession(this.sessionId)
      .subscribe(async x => {
        this.state = x;
        console.log(this.state);
        try {
          await this.createHubConnection();
          await this.startHubListeners();
        } catch {
          this.router.navigate(['/sessions']);
        }
      }, (err) => {
        this.router.navigate(['/sessions']);
      })
  }

  private createHubConnection() {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(`${environment.baseUrl}session`, { accessTokenFactory: () => this.authenticationService.getJwtToken() })
      .build();
    return this.hubConnection.start().then(() => console.log('Connection started'));
  }

  private async startHubListeners() {
    this.hubConnection.on('GameState', (value: MyGameState) => {
      this.state = value;
      this.updatePlayers();
      this.handleTimer();
      this.handleBetModal();
      this.handleAnswerModal();
    });
    this.hubConnection.on('Avatars', (value: MyGameParticipantAvatar[]) => {
      for (let avatar of value) {
        if (!!avatar.avatar) {
          this.avatars.set(avatar.id, avatar.avatar);
        }
      }
    });
    this.hubConnection.on('PartialUpdate', value => {
      for (let key of Object.keys(value)) {
        this.state[key] = value[key];
      }
      console.log(this.state);

      this.updatePlayers();
      this.handleTimer();
      this.handleBetModal();
      this.handleAnswerModal();
    });
    await this.hubConnection.send('JoinSession', this.sessionId);
  }

  private updatePlayers() {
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

  private handleTimer() {
    if (this.previousTimer != null &&
      this.state.timer != null &&
      this.previousTimer.timeRemaining == this.state.timer.timeRemaining &&
      this.previousTimer.totalTime == this.state.timer.totalTime
    ) {
      return;
    }

    this.previousTimer = this.state.timer;
    this.displayTimer = false;

    if (
      this.state.timer == null ||
      this.state.timer.timeRemaining <= 0 ||
      this.state.presentingRound ||
      this.state.displayingCorrectAnswer
    ) {
      this.timerSubscription?.unsubscribe();
      this.timerSubscription = null;
      return;
    }

    let timeRemaining = this.state.timer.timeRemaining;
    let totalTime = this.state.timer.totalTime;
    if (Math.abs(timeRemaining - totalTime) < 500) {
      timeRemaining = totalTime;
    }

    this.timerPercentage = (timeRemaining / totalTime) * 100;
    this.timerSubscription?.unsubscribe();
    this.timerSubscription = null;

    if (this.state.isPaused) {
      this.timerPercentage = (timeRemaining / totalTime) * 100;
    } else {
      setTimeout(() => {
        this.timerSubscription = timer(0, 1000).subscribe(x => {
          timeRemaining -= 1000;

          if (timeRemaining <= -1000) {
            this.displayTimer = false;
            this.timerSubscription?.unsubscribe();
          } else {
            this.timerPercentage = (timeRemaining / totalTime) * 100;
          }
        })
      }, 0);
    }
    setTimeout(() => {
      this.displayTimer = true;
    }, 0);
  }

  private handleBetModal() {
    if (this.state.userMakingABet == this.userId && !this.betModal) {
      const player = this.players.find(x => x.id == this.userId);
      if (!player) return;

      this.betModal = this.modalService.show(MyGameBetComponent, {
        initialState: {
          sessionId: this.sessionId,
          minValue: this.state.betPrice,
          maxValue: player.currentScore < this.state.betPrice ? this.state.betPrice : player.currentScore,
          mustMakeABet: player?.mustMakeABet || false
        },
        backdrop: true,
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

  private handleAnswerModal() {
    if (!this.state.answeringFinalRound) {
      this.answerModal?.hide();
      this.answerModal = null;
      return;
    }

    if (!!this.answerModal) return;

    const player = this.players.find(x => x.id == this.userId);
    if (!player || !!player.answer) return;
    console.log(player.answer);
    this.answerModal = this.modalService.show(MyGameFinalRoundAnswerComponent, {
      initialState: {
        sessionId: this.sessionId,
        maxValue: player.currentScore
      },
      class: 'modal-dialog-centered',
      backdrop: false,
      ignoreBackdropClick: true
    });
    this.answerModal.onHide?.subscribe(() => {
      this.answerModal = null;
    });
  }
}
