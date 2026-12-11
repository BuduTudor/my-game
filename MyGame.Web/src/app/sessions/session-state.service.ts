import { Injectable, signal } from "@angular/core";
import { SessionState } from "@/src/app/sessions/models/session-state";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";
import { SessionPlayAreaState } from "@/src/app/sessions/models/session-play-area-state";
import { Package } from "@/src/app/packages/models/package";
import { SessionHub } from "@/src/app/sessions/session.hub";
import { SessionActionState } from "@/src/app/sessions/models/session-action-state";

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
    CurrentActionParticipants: [],
    CurrentActionSelectablePlayers: [],
    Timer: {
      TotalDuration: 0,
      RemainingDuration: 0
    },
    PlayAreaState: SessionPlayAreaState.Empty,
    ActionState: SessionActionState.None,
    CurrentRound: 0,
    CurrentQuestion: null,
    AnsweredQuestions: [],
    FinishedThemes: [],
    NextActionExecutedBy: ''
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

  get state() {
    return this._state.asReadonly();
  }

  get package() {
    return this._package.asReadonly();
  }

  get sessionHub() {
    return this._sessionHub;
  }

  initialize(state: SessionState, pack: Package, hub: SessionHub) {
    this._state.set(state);
    this._package.set(pack);
    this._sessionHub.set(hub);
  }

  updateState(state: SessionState) {
    this._state.set(state);
  }

  clear() {
    this._state.set(getDefaultState());
    this._package.set(getDefaultPackage());
    this._sessionHub.set(null);
  }
}
