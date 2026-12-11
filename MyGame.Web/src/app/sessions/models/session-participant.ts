export interface SessionParticipant {
  Id: string;
  DisplayName: string;
  IsDisconnected: boolean;
  IsReady: boolean;
  Avatar?: string;
  Score: number;
  Free?: boolean;
}
