import { SessionActionKind } from "./session-action-kind";

export interface SessionAction {
  Kind: SessionActionKind;
  Actor: string | null;
  Target: string | null;
  LastIntentAt: string | null;
}
