import { SessionState } from "@/src/app/sessions/models/session-state";
import { Package } from "@/src/app/packages/models/package";

export interface JoinSessionResult {
  Successful: boolean;
  State: SessionState | null;
  Package: Package | null;
}
