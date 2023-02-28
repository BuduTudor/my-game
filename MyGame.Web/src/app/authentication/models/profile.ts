export interface Profile {
  id: string;
  username: string;
  nickName: string;
  avatar: string;
  timeToChooseQuestionByPlayers: number;
  timeToAnswerQuestion: number;
  timeToGiveSecretQuestionAway: number;
  timeToMakeABet: number;
  timeToSelectFinalTheme: number;
  timeToThinkOnFinalQuestion: number;
  noPenaltyForWrongAnswer: boolean;
}