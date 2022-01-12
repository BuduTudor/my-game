export interface MyGameState {
  showman: MyGameStateParticipant;
  round: MyGameStateRound;
  players: MyGameStateParticipant[];
  wrongAnswers: string[];
  maximumNumberOfPlayers: number;
  currentRound: number;
  totalRounds: number;
  isStarted: boolean;
  isPaused: boolean;
  currentQuestion: MyGameStateCurrentQuestion;
  presentingRound: boolean;
  timer: MyGameStateTimer;
  userSelectingPlayer: string;
  userSelectingQuestion: string;
  userAnsweringQuestion: string;
  showmanDeciding: boolean;
  displayingCorrectAnswer: boolean;
  [key: string]: any
}

export interface MyGameStateParticipant {
  id: string;
  currentScore: number;
  nickName: string;
  isDisconnected: boolean;
  isReady: boolean;
}

export interface MyGameStateRound {
  name: string;
  index: number;
  isFinal: boolean;
  themes: MyGameStateRoundTheme[];
}

export interface MyGameStateRoundTheme {
  name: string;
  questions: MyGameStateRoundThemeQuestion[];
}

export interface MyGameStateRoundThemeQuestion {
  id: string;
  price: number;
  isComplete: boolean;
}

export interface MyGameStateCurrentQuestion {
  id: string;
  questionContent: string;
  questionMediaType: string;
  answerContent: string;
  answerMediaType: string;
  content: string;
  answer: string;
  price: number;
}

export interface MyGameStateTimer {
  timeRemaining: number;
  totalTime: number;
}