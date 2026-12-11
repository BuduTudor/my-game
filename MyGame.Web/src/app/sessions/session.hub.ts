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

  disconnect() {
    this.connection.stop();
  }
}
