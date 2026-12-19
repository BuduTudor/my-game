import { Component, inject, computed, signal } from '@angular/core';
import { RouterLink } from '@angular/router';

import { ProfileService } from '@/src/app/authentication/profile.service';
import { SessionStateService } from "../session-state.service";
import { SessionPlayerComponent } from "@/src/app/sessions/session-player/session-player.component";
import { TranslatePipe } from "@ngx-translate/core";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";
import {
  SessionQuestionShowmanAnswerComponent
} from "@/src/app/sessions/session-question/session-question-showman-answer/session-question-showman-answer.component";
import { btnClass } from "@/src/app/shared/forms/ui";
import { ModalService } from "@/src/app/shared/modals/modal.service";
import { SessionActionKind } from "@/src/app/sessions/models/session-action-kind";
import { MediaVolumeService } from "@/src/app/sessions/media-volume.service";

@Component({
  selector: 'mg-session-sidebar',
  templateUrl: './session-sidebar.component.html',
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
  private modalService = inject(ModalService);
  private mediaVolumeService = inject(MediaVolumeService);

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
  canShowPlayerControls = computed(() => {
    const state = this.state();
    const me = this.profileService.userId();
    const player = state.Players.find(p => p.Id == me);
    return me != state.Showman.Id &&
      state.Action.Kind === SessionActionKind.WaitIntent &&
      player != null &&
      !player.Tried &&
      !player.Passed;
  });
  started = computed(() => this.sessionStateService.state().RunningState != SessionRunningState.NotStarted);
  private submittingIntentToAnswer = signal(false);

  readonly volume = computed(() => this.mediaVolumeService.volume());
  readonly volumePercent = computed(() => Math.round(this.mediaVolumeService.volume() * 100));

  setVolume(event: Event): void {
    this.mediaVolumeService.set(Number((event.target as HTMLInputElement).value));
  }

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

  submitIntentToAnswer() {
    if (!this.canShowPlayerControls() || this.submittingIntentToAnswer()) return;

    this.submittingIntentToAnswer.set(true);
    this.sessionStateService.sessionHub()?.sendIntentionToAnswer()
      .then(() => this.submittingIntentToAnswer.set(false))
      .catch(() => this.submittingIntentToAnswer.set(false));
  }

  passQuestion() {
    if (!this.canShowPlayerControls()) return;

    this.sessionStateService.sessionHub()?.passQuestion();
  }

  async restart() {
    if (!this.canExecuteShowmanControls()) return;

    if (await this.modalService.confirm({ danger: true })) {
      this.sessionStateService.sessionHub()?.restart();
    }
  }

  async nextRound() {
    if (!this.canExecuteShowmanControls()) return;

    if (await this.modalService.confirm()) {
      this.sessionStateService.sessionHub()?.selectNextRound();
    }
  }

  skipQuestion() {
    if (!this.canExecuteShowmanControls()) return;

    this.sessionStateService.sessionHub()?.skipQuestion();
  }

  protected readonly btnClass = btnClass;
  protected readonly iconBtnClass =
    'flex size-[52px] items-center justify-center rounded-full border border-white/10 bg-zinc-900/60 text-zinc-300 ' +
    'cursor-pointer transition hover:border-neon-500/70 hover:bg-neon-500/10 hover:text-neon-200 ' +
    'hover:shadow-[0_0_20px_rgb(217_70_239_/_0.35)] active:scale-[0.95] ' +
    'disabled:cursor-not-allowed disabled:opacity-40';
}
