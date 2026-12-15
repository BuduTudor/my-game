export interface SessionTimer {
  StartedAt: [Date, number];
  PausedAt: [Date, number] | null;
  RemainingDuration: number;
  TotalDuration: number;
}
