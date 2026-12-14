import { SessionParticipant, SessionPlayer } from "./session-participant";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";
import { SessionTimer } from "@/src/app/sessions/models/session-timer";
import { SessionPlayAreaState } from "@/src/app/sessions/models/session-play-area-state";
import { SessionAction } from "./session-action";

export interface SessionState {
  Showman: SessionParticipant;
  Players: SessionPlayer[];
  MaximumNumberOfPlayers: number;
  RunningState: SessionRunningState;
  Action: SessionAction;
  Timer: SessionTimer;
  PlayAreaState: SessionPlayAreaState;
  CurrentRound: number;
  CurrentQuestion: string | null;
  QuestionPrice: number | null;
  AnsweredQuestions: string[];
  FinishedThemes: string[];
}
