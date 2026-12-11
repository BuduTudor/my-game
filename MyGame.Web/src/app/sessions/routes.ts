import { Routes } from '@angular/router';
import { IsLoggedInGuard } from '../authentication/guards/is-logged-in.guard';
import { SessionsListComponent } from "@/src/app/sessions/sessions-list/sessions-list.component";
import { CreateSessionComponent } from "@/src/app/sessions/create-session/create-session.component";
import { SessionComponent } from "@/src/app/sessions/session/session.component";

export const layoutRoutes: Routes = [
  {
    path: '',
    component: SessionsListComponent,
    canActivate: [IsLoggedInGuard]
  },
  {
    path: 'sessions/create/:packageId',
    component: CreateSessionComponent,
    canActivate: [IsLoggedInGuard]
  }
];

export const standaloneRoutes: Routes = [
  {
    path: 'sessions/:sessionId',
    component: SessionComponent,
    canActivate: [IsLoggedInGuard]
  }
];
