export interface SessionDetails {
  id: string;
  name: string;
  showman: PlayerInfo;
  players: PlayerInfo[];
  maximumNumberOfPlayers: number;
  currentRound: number;
  totalRounds: number;
  packageName: string;
}

interface PlayerInfo {
  id: string;
  name: string;
  avatar: string | null;
}
