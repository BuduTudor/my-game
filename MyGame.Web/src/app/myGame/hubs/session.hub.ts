import { HubConnection } from "@microsoft/signalr";
import { JoinSessionResult } from "../models/join-session-result";

export class SessionHub {
  constructor(
    private connection: HubConnection,
    private sessionId: string) {
  }

  join() {
    return this.connection.invoke<JoinSessionResult>("JoinSession", this.sessionId);
  }

  disconnect() {
    this.connection.stop();
  }
}
