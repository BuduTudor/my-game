import { Routes } from '@angular/router';
import { IsLoggedInGuard } from '../authentication/guards/is-logged-in.guard';
import { MyGamePackagesComponent } from './my-game-packages/my-game-packages.component';
import { MyGameSessionsComponent } from './my-game-sessions/my-game-sessions.component';
import { MyGameSessionCreateComponent } from './my-game-session-create/my-game-session-create.component';

export const routes: Routes = [
  {
    path: 'packages',
    component: MyGamePackagesComponent,
    canActivate: [IsLoggedInGuard]
  },
  {
    path: '',
    component: MyGameSessionsComponent,
    canActivate: [IsLoggedInGuard]
  },
  {
    path: 'sessions/create/:packageId',
    component: MyGameSessionCreateComponent,
    canActivate: [IsLoggedInGuard]
  }
];
