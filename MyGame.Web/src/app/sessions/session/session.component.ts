import { Component, inject, OnDestroy, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { SignalrService } from "@/src/app/shared/signalr/signalr.service";
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionHub } from "@/src/app/sessions/session.hub";
import { SessionSidebarComponent } from "@/src/app/sessions/session-sidebar/session-sidebar.component";
import { MyGamePlayersComponent } from "@/src/app/sessions/session-players/session-players.component";
import { SessionTimerComponent } from "@/src/app/sessions/session-timer/session-timer.component";
import {
  SessionRoundPresentationComponent
} from "@/src/app/sessions/session-round-presentation/session-round-presentation.component";
import { SessionQuestionsComponent } from "@/src/app/sessions/session-questions/session-questions.component";

@Component({
  selector: 'mg-session',
  templateUrl: './session.component.html',
  styleUrls: ['./session.component.scss'],
  imports: [
    SessionSidebarComponent,
    MyGamePlayersComponent,
    SessionTimerComponent,
    SessionRoundPresentationComponent,
    SessionQuestionsComponent
  ]
})
export class SessionComponent implements OnInit, OnDestroy {
  private activatedRoute = inject(ActivatedRoute);
  private router = inject(Router);
  private signalrService = inject(SignalrService);
  private sessionStateService = inject(SessionStateService);
  private sessionHub = signal<SessionHub | null>(null);

  ngOnInit(): void {
    this.activatedRoute.params.subscribe(x => {
      this.joinSession(x.sessionId);
    });
  }

  ngOnDestroy(): void {
    this.sessionHub()?.disconnect();
    this.sessionStateService.clear();
  }

  get sessionJoined() {
    return this.sessionHub != null;
  }

  private async joinSession(sessionId: string) {
    try {
      const hub = await this.signalrService.createHubConnection('session');
      const sessionHub = new SessionHub(hub, sessionId, this.sessionStateService);
      const joinResult = await sessionHub.join();
      if (!joinResult.Successful || joinResult.State == null || joinResult.Package == null) {
        hub.stop();
        this.router.navigate(['/sessions']);
        return;
      }

      this.sessionHub.set(sessionHub);
      this.sessionStateService.initialize(joinResult.State, joinResult.Package, sessionHub);
    } catch (error) {
      console.error('Error joining session:', error);
      this.router.navigate(['/sessions']);
    }
  }
}
