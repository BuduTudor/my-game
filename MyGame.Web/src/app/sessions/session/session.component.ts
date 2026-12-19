import { Component, computed, inject, OnDestroy, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { HubConnection } from '@microsoft/signalr';
import { Subscription } from 'rxjs';
import { SignalrService } from "@/src/app/shared/signalr/signalr.service";
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionHub } from "@/src/app/sessions/session.hub";
import { SessionSidebarComponent } from "@/src/app/sessions/session-sidebar/session-sidebar.component";
import { SessionPlayersComponent } from "@/src/app/sessions/session-players/session-players.component";
import { SessionTimerComponent } from "@/src/app/sessions/session-timer/session-timer.component";
import {
  SessionRoundPresentationComponent
} from "@/src/app/sessions/session-round-presentation/session-round-presentation.component";
import { SessionQuestionsComponent } from "@/src/app/sessions/session-questions/session-questions.component";
import { SessionQuestionComponent } from "@/src/app/sessions/session-question/session-question.component";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";
import { SessionActionKind } from "@/src/app/sessions/models/session-action-kind";
import { ProfileService } from "@/src/app/authentication/profile.service";
import {
  SessionQuestionAnswerComponent
} from "@/src/app/sessions/session-question/session-question-answer/session-question-answer.component";
import {
  SessionSecretQuestionMessageComponent
} from "@/src/app/sessions/session-secret-question-message/session-secret-question-message.component";
import {
  SessionQuestionPriceComponent
} from "@/src/app/sessions/session-question-price/session-question-price.component";
import {
  SessionNoRiskQuestionMessageComponent
} from "@/src/app/sessions/session-no-risk-question-message/session-no-risk-question-message.component";
import {
  SessionBettingComponent
} from "@/src/app/sessions/session-betting/session-betting.component";
import { SessionNoQuestionComponent } from "@/src/app/sessions/session-no-question/session-no-question.component";
import { SessionPlayerAnswerComponent } from "@/src/app/sessions/session-player-answer/session-player-answer.component";
import { SessionThemeRemovalComponent } from "@/src/app/sessions/session-theme-removal/session-theme-removal.component";
import { SessionFinalResultsComponent } from "@/src/app/sessions/session-final-results/session-final-results.component";
import { ToastService } from "@/src/app/shared/toasts/toast.service";
import { PackagesService } from "@/src/app/packages/packages.service";
import { ModalService } from "@/src/app/shared/modals/modal.service";

@Component({
  selector: 'mg-session',
  templateUrl: './session.component.html',
  host: {
    '(document:keydown.space)': 'onSubmitKeyboardPress($event)',
    '(document:keydown.control)': 'onSubmitKeyboardPress($event)'
  },
  imports: [
    SessionSidebarComponent,
    SessionPlayersComponent,
    SessionTimerComponent,
    SessionRoundPresentationComponent,
    SessionQuestionsComponent,
    SessionQuestionComponent,
    SessionQuestionAnswerComponent,
    SessionSecretQuestionMessageComponent,
    SessionQuestionPriceComponent,
    SessionNoRiskQuestionMessageComponent,
    SessionBettingComponent,
    SessionNoQuestionComponent,
    SessionPlayerAnswerComponent,
    SessionThemeRemovalComponent,
    SessionFinalResultsComponent
  ]
})
export class SessionComponent implements OnInit, OnDestroy {
  private activatedRoute = inject(ActivatedRoute);
  private router = inject(Router);
  private signalrService = inject(SignalrService);
  private sessionStateService = inject(SessionStateService);
  private profileService = inject(ProfileService);
  private toastService = inject(ToastService);
  private packagesService = inject(PackagesService);
  private modalService = inject(ModalService);
  private sessionHub = signal<SessionHub | null>(null);
  private isSendingIntentionToAnswer = signal(false);
  private paramsSubscription: Subscription | null = null;
  private precacheSubscription: Subscription | null = null;
  private destroyed = false;
  private leaving = false;
  private canIntentToAnswer = computed(() => {
    const state = this.sessionStateService.state();
    const question = this.sessionStateService.question();

    const thisPlayer = state.Players.find(x => x.Id == this.profileService.userId());

    return this.modalService.modals().length == 0 &&
      state.RunningState == SessionRunningState.Running &&
      question != null &&
      state.Action.Kind == SessionActionKind.WaitIntent &&
      thisPlayer != null &&
      !thisPlayer.Tried;
  })
  protected readonly connected = signal(false);
  protected readonly hasConnection = computed(() => {
    const hub = this.sessionHub();
    return hub != null && this.connected();
  })

  ngOnInit(): void {
    this.paramsSubscription = this.activatedRoute.params.subscribe(x => {
      this.joinSession(x.sessionId);
    });
  }

  ngOnDestroy(): void {
    this.destroyed = true;
    this.leaving = true;
    this.paramsSubscription?.unsubscribe();
    this.precacheSubscription?.unsubscribe();
    this.sessionHub()?.disconnect();
    this.sessionStateService.clear();
  }

  private async joinSession(sessionId: string) {
    let hub: HubConnection | null = null;
    try {
      hub = await this.signalrService.createHubConnection('session');
      if (this.destroyed) {
        await hub.stop();
        return;
      }

      this.connected.set(true);
      hub.onreconnected(() => {
        location.reload();
      });
      hub.onreconnecting(() => this.connected.set(false));
      hub.onclose(() => {
        if (!this.leaving) {
          this.router.navigate(['/sessions/details', sessionId]);
        }
      });
      const sessionHub = new SessionHub(hub, sessionId, this.sessionStateService, this.toastService);
      const joinResult = await sessionHub.join();
      if (this.destroyed) {
        this.leaving = true;
        await hub.stop();
        return;
      }

      if (!joinResult.Successful || joinResult.State == null || joinResult.Package == null) {
        this.leaving = true;
        hub.stop();
        this.router.navigate(['/sessions']);
        return;
      }

      this.sessionHub.set(sessionHub);
      this.sessionStateService.initialize(joinResult.State, joinResult.Package, sessionHub);
      this.precacheSubscription = this.packagesService.precache(joinResult.Package, joinResult.State.CurrentRound);
    } catch (error) {
      this.leaving = true;
      hub?.stop();
      if (this.destroyed) return;

      this.toastService.error('Portal.CouldNotJoinSession');
      this.router.navigate(['/sessions/details', sessionId]);
    }
  }

  protected onSubmitKeyboardPress(event: Event) {
    const keyboardEvent = event as KeyboardEvent;
    if (keyboardEvent.repeat ||
      this.isTypingTarget(event.target) ||
      this.isSendingIntentionToAnswer() ||
      this.sessionHub() == null ||
      !this.canIntentToAnswer()) return;

    this.isSendingIntentionToAnswer.set(true);
    keyboardEvent.preventDefault();
    this.sessionHub()?.sendIntentionToAnswer()
      .then(() => this.isSendingIntentionToAnswer.set(false))
      .catch(() => this.isSendingIntentionToAnswer.set(false));
  }

  private isTypingTarget(target: EventTarget | null): boolean {
    const el = target as HTMLElement | null;
    if (!el) return false;
    return (
      el.isContentEditable ||
      ['INPUT', 'TEXTAREA', 'SELECT', 'BUTTON'].includes(el.tagName)
    );
  }
}
