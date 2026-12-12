import { Component, inject, Input, OnInit, ChangeDetectionStrategy, computed } from '@angular/core';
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

@Component({
    selector: 'mg-session-sidebar',
    templateUrl: './session-sidebar.component.html',
    styleUrls: ['./session-sidebar.component.scss'],
  imports: [
    RouterLink,
    SessionPlayerComponent,
    TranslatePipe,
    SessionQuestionShowmanAnswerComponent
  ]
})
export class SessionSidebarComponent {
  private sessionStateService = inject(SessionStateService);
  private profileService = inject(ProfileService);
  private modalService = inject(BsModalService);

  canDisplayRoundNumber = computed(() => this.state().RunningState != SessionRunningState.NotStarted);
  totalNumberOfRounds = computed(() => this.sessionStateService.package().Rounds.length);
  canSkipRound = computed(() => {
    const state = this.state();
    return state.RunningState == SessionRunningState.Running &&
      state.Showman.Id == this.profileService.userId();
  });
  canSkipQuestion = computed(() => {
    const state = this.state();
    return state.RunningState == SessionRunningState.Running &&
      state.Showman.Id == this.profileService.userId();
  });
  canStartGame = computed(() => {
    const state = this.state();
    return state.RunningState == SessionRunningState.NotStarted &&
      state.Showman.Id == this.profileService.userId();
  });
  canPause = computed(() => {
    const state = this.state();
    return state.RunningState == SessionRunningState.Running;
  });
  canUnpause = computed(() => {
    const state = this.state();
    return state.RunningState == SessionRunningState.Paused;
  });
  canRestart = computed(() => {
    const state = this.state();
    return state.RunningState != SessionRunningState.NotStarted &&
      state.Showman.Id == this.profileService.userId();
  })

  get state() {
    return this.sessionStateService.state;
  }

  start() {
    this.sessionStateService.sessionHub()?.start();
  }

  pause() {
    this.sessionStateService.sessionHub()?.pause();
  }

  unpause() {
    this.sessionStateService.sessionHub()?.unpause();
  }

  restart() {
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
    // const modal = this.modalService.show(ConfirmationModalComponent, {
    //   class: 'modal-dialog-centered',
    //     backdrop: true,
    //     ignoreBackdropClick: true
    // });
    // modal.onHide?.subscribe((value: boolean) => {
    //   if (typeof(value) === 'boolean' && value) {
    //     this.myGameService.nextRound(this.state.id).subscribe(() => {});
    //   }
    // });
  }

  skipQuestion() {
    // this.myGameService.skipQuestion(this.state.id).subscribe(() => {});
  }
}
