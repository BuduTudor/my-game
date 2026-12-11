import { SessionParticipant } from "./session-participant";
import { SessionRunningState } from "@/src/app/sessions/models/session-running-state";
import { SessionTimer } from "@/src/app/sessions/models/session-timer";
import { SessionPlayAreaState } from "@/src/app/sessions/models/session-play-area-state";
import { SessionActionState } from "@/src/app/sessions/models/session-action-state";

export interface SessionState {
  Showman: SessionParticipant;
  Players: SessionParticipant[];
  MaximumNumberOfPlayers: number;
  RunningState: SessionRunningState;
  CurrentActionParticipants: SessionParticipant[];
  CurrentActionSelectablePlayers: string[];
  Timer: SessionTimer;
  PlayAreaState: SessionPlayAreaState;
  ActionState: SessionActionState;
  CurrentRound: number;
  CurrentQuestion: string | null;
  AnsweredQuestions: string[];
  FinishedThemes: string[];
  NextActionExecutedBy: string;
}

