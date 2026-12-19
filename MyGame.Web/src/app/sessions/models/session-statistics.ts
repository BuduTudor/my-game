export interface SessionStatistics {
  players: SessionPlayerStatistics[];
}

export interface SessionPlayerStatistics {
  playerId: string;
  name: string;
  avatar: string | null;
  correctAnswers: number;
  incorrectAnswers: number;
  pointsGained: number;
  pointsLost: number;
  finalScore: number;
  showmanAdjustment: number;
}
