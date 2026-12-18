import { computed, Injectable, Signal, signal } from "@angular/core";
import { SessionState } from "@/src/app/sessions/models/session-state";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";
import { SessionPlayAreaState } from "@/src/app/sessions/models/session-play-area-state";
import { Package } from "@/src/app/packages/models/package";
import { SessionHub } from "@/src/app/sessions/session.hub";
import { SessionActionKind } from "@/src/app/sessions/models/session-action-kind";
import { PackageQuestion } from "@/src/app/packages/models/package-question";

const getDefaultState: () => SessionState = () => {
  return {
    Showman: {
      Id: '1',
      DisplayName: 'Showman',
      IsDisconnected: false,
      IsReady: false,
      Score: 0,
    },
    Players: [],
    MaximumNumberOfPlayers: 1,
    RunningState: SessionRunningState.NotStarted,
    Action: {
      Kind: SessionActionKind.None,
      Actor: null,
      Target: null,
      LastIntentAt: null
    },
    Timer: {
      StartedAt: [new Date(0), 0],
      PausedAt: null,
      TotalDuration: 0,
      RemainingDuration: 0
    },
    PlayAreaState: SessionPlayAreaState.Empty,
    CurrentRound: 0,
    CurrentQuestion: null,
    QuestionPrice: null,
    AnsweredQuestions: [],
    FinishedThemes: []
  };
}

const getDefaultPackage: () => Package = () => {
  return {
    Id: '',
    Name: '',
    Rounds: []
  };
}
@Injectable({
  providedIn: 'root'
})
export class SessionStateService {
  private _state = signal<SessionState>(getDefaultState());
  private _package = signal<Package>(getDefaultPackage());
  private _sessionHub = signal<SessionHub | null>(null);
  private _questions = signal<Map<string, PackageQuestion>>(new Map());

  get state() {
    return this._state.asReadonly();
  }

  get package() {
    return this._package.asReadonly();
  }

  get sessionHub() {
    return this._sessionHub.asReadonly();
  }

  get questions() {
    return this._questions.asReadonly();
  }

  initialize(state: SessionState, pack: Package, hub: SessionHub) {
    this._state.set(state);
    this._package.set(pack);
    this._sessionHub.set(hub);
    const questions: Map<string, PackageQuestion> = new Map();
    for (const round of pack.Rounds) {
      for (const theme of round.Themes) {
        for (const question of theme.Questions) {
          questions.set(question.Id, question);
        }
      }
    }

    this._questions.set(questions);
  }

  updateState(state: SessionState) {
    this._state.set(state);
  }

  clear() {
    this._state.set(getDefaultState());
    this._package.set(getDefaultPackage());
    this._sessionHub.set(null);
    this._questions.set(new Map());
  }

  question = computed(() => {
    const questions = this.questions();
    const state = this.state();
    return state.CurrentQuestion != null && questions.has(state.CurrentQuestion)
      ? questions.get(state.CurrentQuestion)!
      : null;
  })
}
