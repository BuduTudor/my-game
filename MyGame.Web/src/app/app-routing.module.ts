import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { IsLoggedInGuard } from './authentication/guards/is-logged-in.guard';
import { UnauthenticatedOnlyGuard } from './authentication/guards/unauthenticated-only.guard';
import { LoginFormComponent } from './authentication/login-form/login-form.component';
import { LayoutComponent } from './home/layout/layout.component';
import { routes as myGameRoutes } from './myGame/routes';
import { ProfileComponent } from './authentication/profile/profile.component';
import { ProfileResolver } from './authentication/profile/profile.resolver';
import { RegisterComponent } from './authentication/register/register.component';
import { MyGameSessionComponent } from './myGame/my-game-session/my-game-session.component';
import { VotingSessionComponent } from './voting/voting-session/voting-session.component';

const routes: Routes = [
  {
    path: 'login',
    component: LoginFormComponent,
    canActivate: [UnauthenticatedOnlyGuard]
  },
  {
    path: 'register',
    component: RegisterComponent,
    canActivate: [UnauthenticatedOnlyGuard]
  },
  {
    path: '',
    component: LayoutComponent,
    canActivate: [IsLoggedInGuard],
    children: [
      {
        path: 'profile',
        component: ProfileComponent,
        resolve: {
          profile: ProfileResolver
        }
      },
      ...myGameRoutes,
      {
        path: 'voting',
        component: VotingSessionComponent,
        canActivate: [IsLoggedInGuard]
      }
    ]
  },
  {
    path: 'sessions/:sessionId',
    component: MyGameSessionComponent,
    canActivate: [IsLoggedInGuard]
  },
  {
    path: '**',
    redirectTo: '/'
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
