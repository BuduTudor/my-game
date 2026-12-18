export interface SessionParticipant {
  Id: string;
  DisplayName: string;
  IsDisconnected: boolean;
  IsReady: boolean;
  Avatar?: string;
  Free?: boolean;
}

export interface SessionPlayer extends SessionParticipant {
  Score: number;
  HasIntention: boolean;
  Tried: boolean;
  PassedBet: boolean;
  Passed: boolean;
  BetAmount: number | null;
  FullSend: boolean;
  ChosenOption: number | null;
  WrittenAnswer: string | null;
  PointAnswer: string | null;
  AnswerCorrect: boolean | null;
}
