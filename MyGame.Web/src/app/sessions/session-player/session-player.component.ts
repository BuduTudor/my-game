import { Component, computed, inject, input } from '@angular/core';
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
  imports: [TranslatePipe]
})
export class SessionPlayerComponent {
  private profileService = inject(ProfileService);
  private sessionStateService = inject(SessionStateService);
  private modalService = inject(ModalService);

  player = input.required<SessionParticipant>();
  showman = input<boolean>(false);

  avatar = computed(() => this.player().Avatar || DEFAULT_AVATAR);
  protected readonly cardClass = computed(() => {
    const base = 'grid w-[225px] rounded-xl transition';
    const rows = this.showman() ? 'grid-rows-[24px_156px]' : 'grid-rows-[24px_156px_40px_40px]';
    if (this.player().Free) return `${base} ${rows} outline-2 outline-dashed outline-white/15 bg-white/[0.01]`;
    return `${base} ${rows} ring-1 ring-white/10 bg-white/[0.03]`;
  });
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
  protected readonly avatarStateClass = computed(() => {
    if (this.answeredIncorrectly()) return 'border-4 border-[#f43f5e] shadow-[0_0_50px_#f43f5e]';
    if (this.answeredCorrectly()) return 'border-4 border-[#34d399] shadow-[0_0_50px_#34d399]';
    if (this.passed()) return 'border-4 border-[#8b8f9b] shadow-[0_0_50px_#8b8f9b]';
    if (this.hasIntention()) return 'border-4 border-[#ff8366] shadow-[0_0_50px_#ff8366]';
    if (this.canBeSelectedByMe()) return 'border-4 border-neon-400 hover:border-white hover:shadow-[0_0_50px_#fff] cursor-pointer';
    if (this.canBeSelectedByActor()) return 'border-4 border-neon-400';
    if (this.isSelecting()) return 'border-4 border-[#1dd6d4] shadow-[0_0_50px_#1dd6d4]';
    return 'border border-white/20';
  });
  protected readonly nickColorClass = computed(() => {
    if (this.passed()) return 'text-[#8b8f9b]';
    if (this.hasIntention()) return 'text-[#ff8366]';
    if (this.canBeSelectedByActor()) return 'text-neon-400';
    if (this.isSelecting()) return 'text-[#58fcdb]';
    return '';
  });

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
