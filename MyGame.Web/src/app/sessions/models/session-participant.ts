export interface SessionParticipant {
  Id: string;
  DisplayName: string;
  IsDisconnected: boolean;
  IsReady: boolean;
  Avatar?: string;
  Score: number;
  Free?: boolean;
}

export interface SessionPlayer extends SessionParticipant {
  HasIntention: boolean;
  Tried: boolean;
  PassedBet: boolean;
  BetAmount: number | null;
  FullSend: boolean;
  ChosenOption: number | null;
  WrittenAnswer: string | null;
}
