export interface MyGameState {
  id: string;
  showman: MyGameStateParticipant;
  round: MyGameStateRound;
  players: MyGameStateParticipant[];
  wrongAnswers: string[];
  maximumNumberOfPlayers: number;
  currentRound: number;
  totalRounds: number;
  isStarted: boolean;
  isPaused: boolean;
  isFinished: boolean;
  currentQuestion: MyGameStateCurrentQuestion;
  presentingRound: boolean;
  timer: MyGameStateTimer;
  userSelectingPlayer: string;
  userSelectingQuestion: string;
  userAnsweringQuestion: string;
  showmanDeciding: boolean;
  displayingCorrectAnswer: boolean;
  displayingSponsoredMessage: boolean;
  userMakingABet: string;
  userWhoSelectedTheBet: boolean;
  betPrice: number;
  userRemovingTheme: string;
  bettingOnFinalRound: boolean;
  answeringFinalRound: boolean;
  userAwaitingFinaleDecision: string;
  [key: string]: any
}

export interface MyGameStateParticipant {
  id: string;
  currentScore: number;
  nickName: string;
  isDisconnected: boolean;
  isReady: boolean;
  betPrice?: number;
  betHidden: boolean;
  isFullSend: boolean;
  mustFullSend: boolean;
  passOnBet: boolean;
  mustMakeABet: boolean;
  answer?: string;
}

export interface MyGameStateRound {
  name: string;
  index: number;
  isFinal: boolean;
  themes: MyGameStateRoundTheme[];
}

export interface MyGameStateRoundTheme {
  id: string;
  name: string;
  isRemoved: boolean;
  questions: MyGameStateRoundThemeQuestion[];
}

export interface MyGameStateRoundThemeQuestion {
  id: string;
  price: number;
  isComplete: boolean;
}

export interface MyGameStateCurrentQuestion {
  id: string;
  questionParts: MyGameStateQuestionMediaPart[];
  answerParts: MyGameStateQuestionMediaPart[];
  answer: string;
  price: number;
  isSpecial: boolean;
  themeName: string;
  comments: string;
}

export interface MyGameStateQuestionMediaPart {
  content: string;
  mediaType: string;
}

export interface MyGameStateTimer {
  timeRemaining: number;
  totalTime: number;
}