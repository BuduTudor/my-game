import { SessionDetails } from "@/src/app/sessions/models/session-details";
import { ActivatedRouteSnapshot, ResolveFn, RouterStateSnapshot } from "@angular/router";
import { SessionsService } from "@/src/app/sessions/sessions.service";
import { inject } from "@angular/core";

export const sessionDetailsResolver: ResolveFn<SessionDetails> = (
  route: ActivatedRouteSnapshot,
  state: RouterStateSnapshot,
) => {
  const sessionsService = inject(SessionsService);
  const sessionId = route.paramMap.get('sessionId')!;
  return sessionsService.getSessionDetails(sessionId);
}
