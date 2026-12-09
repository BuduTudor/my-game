import { GameState } from "./game-state";

export interface JoinSessionResult {
  Successful: boolean;
  State?: GameState;
}
