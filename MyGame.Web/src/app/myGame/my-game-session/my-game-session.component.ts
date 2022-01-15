import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { MyGameService } from '../my-game.service';
import * as signalR from '@microsoft/signalr';
import { environment } from 'src/environments/environment';
import { AuthenticationService } from 'src/app/authentication/authentication.service';
import { MyGameState } from '../models/my-game-state';
import { MyGameParticipantAvatar } from '../models/my-game-participant-avatar';
import { Subscription, fromEvent, BehaviorSubject } from 'rxjs';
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
  state!: MyGameState;
  userId!: string;
  avatars: Map<string, string> = new Map();
  spaceSubscription?: Subscription;
  betModal?: BsModalRef | null;
  answerModal?: BsModalRef | null;
  pauseSubject: BehaviorSubject<boolean> = new BehaviorSubject<boolean>(false);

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
        (this.state.userSelectingPlayer != null && this.state.userSelectingPlayer == this.state.showmanid) ||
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

  private joinSession() {
    this.myGameService.joinSession(this.sessionId)
      .subscribe(async x => {
        this.state = x;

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
      this.pauseSubject.next(this.state.isPaused);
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
      this.state = { ...this.state, ...value };
      this.pauseSubject.next(this.state.isPaused);
      console.log(this.state);
      this.handleBetModal();
      this.handleAnswerModal();
    });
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

  private handleAnswerModal() {
    if (!this.state.answeringFinalRound) {
      this.answerModal?.hide();
      this.answerModal = null;
      return;
    }

    if (!!this.answerModal) return;

    const player = this.state.players.find(x => x.id == this.userId);
    if (!player || !!player.answer) return;

    this.answerModal = this.modalService.show(MyGameFinalRoundAnswerComponent, {
      initialState: {
        sessionId: this.sessionId,
        maxValue: player.currentScore,
        pauseObservable: this.pauseSubject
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
