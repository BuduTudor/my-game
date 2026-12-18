import { Component, computed, inject, input } from '@angular/core';
import { NgClass } from '@angular/common';
import { TranslatePipe } from '@ngx-translate/core';
import { ProfileService } from '@/src/app/authentication/profile.service';
import { SessionParticipant, SessionPlayer } from "@/src/app/sessions/models/session-participant";
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";
import { SessionActionKind } from "@/src/app/sessions/models/session-action-kind";
import { PackageQuestionType } from "@/src/app/packages/models/package-question-type";
import {
  SessionPlayerChangeScoreComponent
} from "@/src/app/sessions/session-player-change-score/session-player-change-score.component";
import { btnClass } from "@/src/app/shared/forms/ui";
import { ModalService } from "@/src/app/shared/modals/modal.service";
import { DEFAULT_AVATAR } from "@/src/app/shared/default-avatar";

@Component({
  selector: 'mg-session-player',
  templateUrl: './session-player.component.html',
  styleUrls: ['./session-player.component.scss'],
  imports: [NgClass, TranslatePipe]
})
export class SessionPlayerComponent {
  private profileService = inject(ProfileService);
  private sessionStateService = inject(SessionStateService);
  private modalService = inject(ModalService);

  player = input.required<SessionParticipant>();
  showman = input<boolean>(false);

  avatar = computed(() => this.player().Avatar || DEFAULT_AVATAR);
  userId = computed(() => this.profileService.userId());
  isSelecting = computed(() => {
    const state = this.sessionStateService.state();
    const question = this.sessionStateService.question();
    const participant = this.player();

    if (state.Action.Actor !== null) return participant.Id === state.Action.Actor;

    if (participant.Id === state.Showman.Id ||
      question === null ||
      participant.Free ||
      participant.IsDisconnected ||
      (question.QuestionType !== PackageQuestionType.ForAll && question.QuestionType !== PackageQuestionType.WithStakeForAll)) return false;

    const player = participant as SessionPlayer;

    if (state.Action.Kind === SessionActionKind.Bet) return player.BetAmount === null;

    if (state.Action.Kind === SessionActionKind.ChooseOption) return player.ChosenOption === null;

    if (state.Action.Kind === SessionActionKind.WriteAnswer) return player.WrittenAnswer === null && player.PointAnswer === null;

    return !player.Tried;
  });
  canBeSelectedByActor = computed(() => {
    const state = this.state();
    const player = this.player();
    if (player.Id === state.Showman.Id || player.IsDisconnected || player.Free) return false;

    if (state.Action.Kind === SessionActionKind.SelectPlayer)
      return player.Id !== state.Action.Actor;

    if (state.Action.Kind === SessionActionKind.Decide)
      return player.Id === state.Action.Target;

    if (state.Action.Actor == state.Showman.Id)
      return player.Id === state.Action.Target;

    return false;
  });
  canBeSelectedByMe = computed(() => {
    const state = this.state();
    return this.canBeSelectedByActor() && state.Action.Actor == this.userId() &&
      state.Action.Kind === SessionActionKind.SelectPlayer;
  });
  hasIntention = computed(() => {
    const player = this.player() as SessionPlayer;
    return player.HasIntention;
  });
  passed = computed(() => {
    const player = this.player() as SessionPlayer;
    return player.Passed;
  });
  answeredCorrectly = computed(() => {
    const player = this.player() as SessionPlayer;
    return player.AnswerCorrect != null && player.AnswerCorrect;
  });
  answeredIncorrectly = computed(() => {
    const player = this.player() as SessionPlayer;
    return player.AnswerCorrect != null && !player.AnswerCorrect;
  });
  canDisplayReadiness = computed(() => {
    const state = this.state();
    return state.RunningState == SessionRunningState.NotStarted &&
      this.player().Id != state.Showman.Id &&
      state.Players.some(x => x.Id == this.player().Id);
  });
  canChangeReadiness = computed(() => {
    return this.canDisplayReadiness() && this.player().Id == this.userId();
  });
  canDisplayPlayerScore = computed(() => {
    const state = this.state();
    return state.RunningState != SessionRunningState.NotStarted &&
      this.player().Id != state.Showman.Id &&
      state.Players.some(x => x.Id == this.player().Id);
  });
  score = computed(() => {
    const player = this.player() as SessionPlayer;
    return player.Score;
  });
  canChangePlayerScore = computed(() => {
    const state = this.state();
    return state.Showman.Id == this.profileService.userId();
  });
  canDisplayBetValue = computed(() => {
    const player = this.player();
    return (player as SessionPlayer).BetAmount != null;
  });
  betValue = computed(() => {
    const player = this.player() as SessionPlayer;
    const state = this.state();
    const isFinalRound = state.CurrentRound === this.sessionStateService.package().Rounds.length;
    return player.BetAmount != null ? (isFinalRound ? '#####' : (player.FullSend ? 'Full Send' : player.BetAmount.toString())) : '';
  });
  avatarClass = computed(() => ({
    'player-box-selecting': this.isSelecting(),
    'player-box-selectable': this.canBeSelectedByActor(),
    'player-box-selectable-clickable': this.canBeSelectedByMe(),
    'player-box-intent': this.hasIntention(),
    'player-box-passed': this.passed(),
    'player-box-answer-correct': this.answeredCorrectly(),
    'player-box-answer-incorrect': this.answeredIncorrectly()
  }))

  get state() {
    return this.sessionStateService.state;
  }

  onReadyClick() {
    if (!this.canChangeReadiness()) return;

    this.sessionStateService.sessionHub()?.changePlayerReadiness();
  }

  onPlayerClick() {
    if (!this.canBeSelectedByMe()) return;

    this.sessionStateService.sessionHub()?.selectPlayer(this.player().Id);
  }

  changePlayerScore() {
    if (!this.canChangePlayerScore()) return;

    this.modalService.open(SessionPlayerChangeScoreComponent, {
      data: this.player() as SessionPlayer,
      size: 'md'
    });
  }

  protected readonly btnClass = btnClass;
}
