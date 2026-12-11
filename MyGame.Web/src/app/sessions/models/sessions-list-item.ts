export interface SessionsListItem {
  id: string;
  name: string;
  createdOn: string;
  finishedOn?: string;
  maximumNumberOfPlayers: number;
  currentRound: number;
  totalRounds: number;
  showman: string;
  players: string[];
  canJoin: boolean;
}
