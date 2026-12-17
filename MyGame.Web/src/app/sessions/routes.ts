import { Routes } from '@angular/router';
import { IsLoggedInGuard } from '../authentication/guards/is-logged-in.guard';
import { SessionComponent } from "@/src/app/sessions/session/session.component";
import { SessionDetailsComponent } from "@/src/app/sessions/session-details/session-details.component";
import { sessionDetailsResolver } from "@/src/app/sessions/session-details/session-details-resolver";
import { CreateSessionComponent } from "@/src/app/sessions/create-session/create-session.component";

export const layoutRoutes: Routes = [
  {
    path: 'sessions/details/:sessionId',
    component: SessionDetailsComponent,
    resolve: {
      sessionDetails: sessionDetailsResolver
    }
  },
  {
    path: 'sessions/create',
    component: CreateSessionComponent
  }
]
export const standaloneRoutes: Routes = [
  {
    path: 'sessions/:sessionId',
    component: SessionComponent,
    canActivate: [IsLoggedInGuard]
  }
];
