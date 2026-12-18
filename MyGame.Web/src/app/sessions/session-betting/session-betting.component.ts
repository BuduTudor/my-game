import { Component, computed, inject, linkedSignal } from '@angular/core';
import { TranslatePipe } from '@ngx-translate/core';
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { ProfileService } from "@/src/app/authentication/profile.service";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";
import { SessionActionKind } from "@/src/app/sessions/models/session-action-kind";
import { SessionPlayAreaState } from "@/src/app/sessions/models/session-play-area-state";
import { PackageQuestionType } from "@/src/app/packages/models/package-question-type";
import { btnClass } from "@/src/app/shared/forms/ui";

@Component({
  imports: [TranslatePipe],
  selector: 'mg-session-betting',
  templateUrl: './session-betting.component.html',
})
export class SessionBettingComponent {
  private sessionStateService = inject(SessionStateService);
  private profileService = inject(ProfileService);

  private question = computed(() => this.sessionStateService.question());
  private me = computed(() =>
    this.sessionStateService.state().Players.find(x => x.Id == this.profileService.userId()) ?? null);

  visible = computed(() => {
    const state = this.sessionStateService.state();
    return state.PlayAreaState == SessionPlayAreaState.Betting &&
      this.question() != null;
  });
  betWindowVisible = computed(() => {
    const me = this.me();
    const state = this.sessionStateService.state();
    const question = this.question();

    if (!this.visible() ||
        me === null ||
        question === null ||
        me.Id === state.Showman.Id ||
        me.PassedBet) return false;

    if (state.Action.Actor !== null) return me.Id === state.Action.Actor;

    if (question.QuestionType === PackageQuestionType.WithStakeForAll) return me.BetAmount === null;

    return me.Score >= this.minimumBet();
  });

  isForAll = computed(() => this.question()?.QuestionType == PackageQuestionType.WithStakeForAll || this.question()?.QuestionType === PackageQuestionType.ForAll);

  currentBettor = computed(() => {
    const state = this.sessionStateService.state();
    if (state.Action.Kind != SessionActionKind.Bet || state.Action.Actor == null) return null;
    return state.Players.find(x => x.Id == state.Action.Actor) ?? null;
  });

  currentLeader = computed(() => {
    if (this.isForAll()) return null;
    const state = this.sessionStateService.state();
    if (state.Action.Kind != SessionActionKind.Bet || state.Action.Target == null) return null;
    return state.Players.find(x => x.Id == state.Action.Target) ?? null;
  });

  readonly betStep = 100;

  minimumBet = computed(() =>
    this.sessionStateService.state().QuestionPrice ?? this.question()?.DisplayPrice ?? 0);

  maxBet = computed(() => this.me()?.Score ?? 0);

  betMin = computed(() => {
    const leader = this.currentLeader();
    return leader?.BetAmount != null ? leader.BetAmount + this.betStep : this.minimumBet();
  });

  betCeiling = computed(() => Math.max(this.betMin(), this.maxBet()));

  leaderFullSend = computed(() => this.currentLeader()?.FullSend ?? false);

  canControl = computed(() => {
    const state = this.sessionStateService.state();
    if (state.RunningState != SessionRunningState.Running) return false;
    const player = this.me();
    if (player == null || state.Action.Kind != SessionActionKind.Bet) return false;

    if (this.isForAll()) {
      return state.Action.Actor == null && player.BetAmount == null;
    }
    return state.Action.Actor == player.Id;
  });

  canPass = computed(() => this.canControl() && !this.isForAll() && this.currentLeader() != null);
  canFullSend = computed(() => {
    if (!this.canControl() || this.isForAll() || this.maxBet() <= 0) return false;
    const leader = this.currentLeader();
    if (leader == null) return this.maxBet() >= this.minimumBet();
    return this.maxBet() > (leader.BetAmount ?? 0);
  });
  canMakeBet = computed(() => this.canControl() &&
    !this.leaderFullSend() &&
    this.betAmount() >= this.betMin() &&
    this.betAmount() <= this.betCeiling());

  canIncrease = computed(() => this.canControl() && this.betAmount() < this.betCeiling());
  canDecrease = computed(() => this.canControl() && this.betAmount() > this.betMin());

  private betContext = computed(() => {
    const state = this.sessionStateService.state();
    return `${state.CurrentQuestion ?? 'none'}:${state.Action.Actor ?? 'all'}`;
  });

  betAmount = linkedSignal({
    source: this.betContext,
    computation: () => this.betMin()
  });

  changeBet(direction: number) {
    if (!this.canControl()) return;

    const current = Math.max(this.betMin(), Math.min(this.betCeiling(), this.betAmount()));
    this.betAmount.set(Math.max(this.betMin(), Math.min(this.betCeiling(), current + direction * this.betStep)));
  }

  setBet(value: number) {
    if (!this.canControl()) return;

    this.betAmount.update(() => Math.max(this.betMin(), Math.min(this.betCeiling(), value)));
  }

  onBetInput(event: Event) {
    if (!this.canControl()) return;

    const value = (event.target as HTMLInputElement).valueAsNumber;
    if (!Number.isNaN(value)) this.betAmount.set(value);
  }

  pass() {
    if (!this.canPass()) return;

    this.sessionStateService.sessionHub()?.submitBet(0, true, false);
  }

  fullSend() {
    if (!this.canFullSend()) return;

    this.sessionStateService.sessionHub()?.submitBet(this.maxBet(), false, true);
  }

  submit() {
    if (!this.canMakeBet()) return;

    this.sessionStateService.sessionHub()?.submitBet(this.betAmount(), false, false);
  }

  protected readonly btnClass = btnClass;
  protected readonly ghostBtnClass =
    'inline-flex items-center justify-center rounded-lg border border-white/10 bg-zinc-900/60 px-4 py-2 text-xl text-zinc-300 ' +
    'cursor-pointer transition hover:border-neon-500/60 hover:bg-neon-500/10 hover:text-neon-200 ' +
    'hover:shadow-[0_0_18px_rgb(217_70_239_/_0.25)] active:scale-[0.97] ' +
    'disabled:cursor-not-allowed disabled:opacity-40';
  protected readonly stepBtnClass =
    'flex size-[48px] items-center justify-center rounded-full border border-white/10 bg-zinc-900/60 text-2xl font-bold text-zinc-300 ' +
    'cursor-pointer transition hover:border-neon-500/70 hover:bg-neon-500/10 hover:text-neon-200 ' +
    'hover:shadow-[0_0_20px_rgb(217_70_239_/_0.35)] active:scale-[0.95] ' +
    'disabled:cursor-not-allowed disabled:opacity-40';
}
