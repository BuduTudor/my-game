import { Component, inject, computed } from '@angular/core';
import { RouterLink } from '@angular/router';

import { ProfileService } from '@/src/app/authentication/profile.service';
import { SessionStateService } from "../session-state.service";
import { SessionPlayerComponent } from "@/src/app/sessions/session-player/session-player.component";
import { TranslatePipe } from "@ngx-translate/core";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";
import { BsModalService } from "ngx-bootstrap/modal";
import { ConfirmationModalComponent } from "@/src/app/shared/modals/confirmation-modal/confirmation-modal.component";
import {
  SessionQuestionShowmanAnswerComponent
} from "@/src/app/sessions/session-question/session-question-showman-answer/session-question-showman-answer.component";
import { TooltipDirective } from "ngx-bootstrap/tooltip";

@Component({
  selector: 'mg-session-sidebar',
  templateUrl: './session-sidebar.component.html',
  styleUrls: ['./session-sidebar.component.scss'],
  imports: [
    RouterLink,
    SessionPlayerComponent,
    TranslatePipe,
    SessionQuestionShowmanAnswerComponent,
    TooltipDirective
  ]
})
export class SessionSidebarComponent {
  private sessionStateService = inject(SessionStateService);
  private profileService = inject(ProfileService);
  private modalService = inject(BsModalService);

  canDisplayRoundNumber = computed(() => this.state().RunningState != SessionRunningState.NotStarted);
  totalNumberOfRounds = computed(() => this.sessionStateService.package().Rounds.length);
  canViewShowmanControls = computed(() => {
    const state = this.state();
    return state.Showman.Id == this.profileService.userId();
  });
  canExecuteShowmanControls = computed(() => {
    return this.canViewShowmanControls() &&
      (this.sessionStateService.state().RunningState == SessionRunningState.Running || this.sessionStateService.state().RunningState == SessionRunningState.NotStarted);
  });
  canPause = computed(() => {
    const state = this.state();
    return state.RunningState == SessionRunningState.Running;
  });
  canUnpause = computed(() => {
    const state = this.state();
    return state.RunningState == SessionRunningState.Paused;
  });
  started = computed(() => this.sessionStateService.state().RunningState != SessionRunningState.NotStarted);

  get state() {
    return this.sessionStateService.state;
  }

  start() {
    if (!this.canExecuteShowmanControls()) return;

    this.sessionStateService.sessionHub()?.start();
  }

  pause() {
    this.sessionStateService.sessionHub()?.pause();
  }

  unpause() {
    this.sessionStateService.sessionHub()?.unpause();
  }

  restart() {
    if (!this.canExecuteShowmanControls()) return;

    const modal = this.modalService.show(ConfirmationModalComponent, {
      class: 'modal-dialog-centered',
        backdrop: true,
        ignoreBackdropClick: true
    });
    modal.onHide?.subscribe((value: boolean) => {
      if (typeof(value) === 'boolean' && value) {
        this.sessionStateService.sessionHub()?.restart();
      }
    });
  }

  nextRound() {
    if (!this.canExecuteShowmanControls()) return;

    const modal = this.modalService.show(ConfirmationModalComponent, {
      class: 'modal-dialog-centered',
        backdrop: true,
        ignoreBackdropClick: true
    });
    modal.onHide?.subscribe((value: boolean) => {
      if (typeof(value) === 'boolean' && value) {
        this.sessionStateService.sessionHub()?.selectNextRound();
      }
    });
  }

  skipQuestion() {
    if (!this.canExecuteShowmanControls()) return;

    this.sessionStateService.sessionHub()?.skipQuestion();
  }
}
