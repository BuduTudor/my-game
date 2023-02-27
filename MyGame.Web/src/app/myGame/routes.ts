import { Routes } from '@angular/router';
import { IsLoggedInGuard } from '../authentication/guards/is-logged-in.guard';
import { MyGamePackagesComponent } from './my-game-packages/my-game-packages.component';
import { MyGameSessionsComponent } from './my-game-sessions/my-game-sessions.component';
import { MyGameSessionCreateComponent } from './my-game-session-create/my-game-session-create.component';
import { MyGamePackageComponent } from './my-game-package/my-game-package.component';
import { MyGamePackageUploadComponent } from './my-game-package-upload/my-game-package-upload.component';

export const routes: Routes = [
  {
    path: 'packages',
    component: MyGamePackagesComponent,
    canActivate: [IsLoggedInGuard]
  },
  {
    path: 'packages/add',
    component: MyGamePackageUploadComponent,
    canActivate: [IsLoggedInGuard]
  },
  {
    path: 'packages/:packageId',
    component: MyGamePackageComponent,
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
