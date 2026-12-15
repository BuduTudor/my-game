import { HubConnection } from "@microsoft/signalr";
import { JoinSessionResult } from "@/src/app/sessions/models/join-session-result";
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionState } from "@/src/app/sessions/models/session-state";

export class SessionHub {
  constructor(
    private connection: HubConnection,
    private sessionId: string,
    private sessionStateService: SessionStateService) {
    connection.on('GameState', (state: SessionState) => {
      this.sessionStateService.updateState(state);
    });
  }

  join() {
    return this.connection.invoke<JoinSessionResult>("JoinSession", this.sessionId);
  }

  start() {
    return this.connection.invoke("StartSession", this.sessionId)
      .catch(() => {
        console.log("Error starting session");
      });
  }

  restart() {
    return this.connection.invoke("RestartSession", this.sessionId)
      .catch(() => {
        console.log("Error restarting session");
      });
  }

  pause() {
    return this.connection.invoke("PauseSession", this.sessionId)
      .catch(() => {
        console.log("Error pausing session");
      });
  }

  unpause() {
    return this.connection.invoke("UnpauseSession", this.sessionId)
      .catch(() => {
        console.log("Error unpausing session");
      });
  }

  selectPlayer(playerId: string) {
    return this.connection.invoke("SelectPlayer", this.sessionId, playerId)
      .catch(() => {
        console.log("Error selecting player");
      });
  }

  changePlayerReadiness() {
    this.connection.invoke("ChangeReadiness", this.sessionId)
      .catch(() => {
        console.log("Error changing player readiness");
      });
  }

  addPlayer() {
    return this.connection.invoke("AddPlayer", this.sessionId)
      .catch(() => {
        console.log("Error adding player");
      });
  }

  selectQuestion(questionId: string) {
    return this.connection.invoke("SelectQuestion", this.sessionId, questionId)
      .catch(() => {
        console.log("Error selecting question");
      });
  }

  sendIntentionToAnswer() {
    return this.connection.invoke("SendIntentionToAnswer", this.sessionId)
      .catch(() => {
        console.log("Error sending intention to answer");
      });
  }

  submitAnswerCorrectness(isCorrect: boolean) {
    return this.connection.invoke("SubmitAnswerCorrectness", this.sessionId, isCorrect)
      .catch(() => {
        console.log("Error submitting answer correctness");
      });
  }

  submitAnswer(option: number | null, text: string | null) {
    return this.connection.invoke("SubmitAnswer", this.sessionId, option, text)
      .catch(() => {
        console.log("Error submitting answer");
      });
  }

  submitBet(amount: number, isPass: boolean, isFullSend: boolean) {
    return this.connection.invoke("SubmitBet", this.sessionId, amount, isPass, isFullSend)
      .catch(() => {
        console.log("Error submitting bet");
      });
  }

  skipQuestion() {
    return this.connection.invoke("SkipQuestion", this.sessionId)
      .catch(() => {
        console.log("Error submitting finale bet");
      });
  }

  submitQuestionPrice(price: number) {
    return this.connection.invoke("SubmitQuestionPrice", this.sessionId, price)
      .catch(() => {
        console.log("Error submitting question price");
      });
  }

  selectNextRound() {
    return this.connection.invoke("SelectNextRound", this.sessionId)
      .catch(() => {
        console.log("Error selecting next round");
      });
  }

  changePlayerScore(playerId: string, score: number) {
    return this.connection.invoke("ChangePlayerScore", this.sessionId, playerId, score)
      .catch(() => {
        console.log("Error changing player score");
      });
  }

  removeFinaleTheme(themeId: string) {
    return this.connection.invoke("RemoveFinaleTheme", this.sessionId, themeId)
      .catch(() => {
        console.log("Error removing finale theme");
      });
  }

  disconnect() {
    this.connection.stop();
  }
}
