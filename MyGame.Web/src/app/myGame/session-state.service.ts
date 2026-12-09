import { Injectable, signal } from "@angular/core";
import { GameState } from "./models/game-state";

@Injectable({
  providedIn: 'root'
})
export class SessionStateService {
  private _state = signal<GameState>({
    Showman: {
      Id: '1',
      DisplayName: 'Showman',
      IsDisconnected: false
    }
  });

  get state() {
    return this._state.asReadonly();
  }

  setState(state: GameState) {
    this._state.set(state);
  }
}
