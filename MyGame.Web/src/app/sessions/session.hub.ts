import { HubConnection } from "@microsoft/signalr";
import { JoinSessionResult } from "@/src/app/sessions/models/join-session-result";
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionState } from "@/src/app/sessions/models/session-state";
import { ToastService } from "@/src/app/shared/toasts/toast.service";

export class SessionHub {
  constructor(
    private connection: HubConnection,
    private sessionId: string,
    private sessionStateService: SessionStateService,
    private toastService: ToastService) {
    connection.on('GameState', (state: SessionState) => {
      this.sessionStateService.updateState(state);
    });
  }

  join() {
    return this.connection.invoke<JoinSessionResult>("JoinSession", this.sessionId);
  }

  start() {
    return this.send("StartSession");
  }

  restart() {
    return this.send("RestartSession");
  }

  pause() {
    return this.send("PauseSession");
  }

  unpause() {
    return this.send("UnpauseSession");
  }

  selectPlayer(playerId: string) {
    return this.send("SelectPlayer", playerId);
  }

  changePlayerReadiness() {
    return this.send("ChangeReadiness");
  }

  addPlayer() {
    return this.send("AddPlayer");
  }

  selectQuestion(questionId: string) {
    return this.send("SelectQuestion", questionId);
  }

  sendIntentionToAnswer() {
    return this.send("SendIntentionToAnswer");
  }

  submitAnswerCorrectness(isCorrect: boolean, multiplier: number = 1) {
    return this.send("SubmitAnswerCorrectness", isCorrect, multiplier);
  }

  submitAnswer(option: number | null, text: string | null) {
    return this.send("SubmitAnswer", option, text);
  }

  submitBet(amount: number, isPass: boolean, isFullSend: boolean) {
    return this.send("SubmitBet", amount, isPass, isFullSend);
  }

  skipQuestion() {
    return this.send("SkipQuestion");
  }

  passQuestion() {
    return this.send("PassQuestion");
  }

  submitQuestionPrice(price: number) {
    return this.send("SubmitQuestionPrice", price);
  }

  selectNextRound() {
    return this.send("SelectNextRound");
  }

  changePlayerScore(playerId: string, score: number): Promise<boolean> {
    return this.connection.invoke("ChangePlayerScore", this.sessionId, playerId, score)
      .then(() => true)
      .catch(() => false);
  }

  removeFinaleTheme(themeId: string) {
    return this.send("RemoveFinaleTheme", themeId);
  }

  disconnect() {
    this.connection.stop();
  }

  private send(method: string, ...args: unknown[]): Promise<void> {
    return this.connection.invoke(method, this.sessionId, ...args)
      .catch(() => {
        this.toastService.error('Game.CommandFailed');
      });
  }
}