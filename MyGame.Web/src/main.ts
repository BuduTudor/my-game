import { enableProdMode, provideAppInitializer, inject, importProvidersFrom } from '@angular/core';
import { environment } from './environments/environment';
import { httpInterceptorProviders } from './app/shared/interceptors/interceptors';
import { LocationStrategy, HashLocationStrategy } from '@angular/common';
import { ProfileService } from './app/authentication/profile.service';
import { provideHttpClient, withInterceptorsFromDi, HttpClient } from '@angular/common/http';
import { BrowserModule, bootstrapApplication } from '@angular/platform-browser';
import { provideAnimations } from '@angular/platform-browser/animations';
import { TabsModule } from 'ngx-bootstrap/tabs';
import { ModalModule } from 'ngx-bootstrap/modal';
import { PaginationModule } from 'ngx-bootstrap/pagination';
import { CollapseModule } from 'ngx-bootstrap/collapse';
import { ProgressbarModule } from 'ngx-bootstrap/progressbar';
import { AccordionModule } from 'ngx-bootstrap/accordion';
import { TranslateModule, TranslateLoader } from '@ngx-translate/core';
import { FormsModule } from '@angular/forms';
import { AppComponent } from './app/app.component';
import { TranslateHttpLoader } from '@ngx-translate/http-loader';
import { provideRouter, Routes, withComponentInputBinding } from '@angular/router';
import { IsLoggedInGuard } from './app/authentication/guards/is-logged-in.guard';
import { LoginFormComponent } from './app/authentication/login-form/login-form.component';
import { ProfileComponent } from './app/authentication/profile/profile.component';
import { ProfileResolver } from './app/authentication/profile/profile.resolver';
import { RegisterComponent } from './app/authentication/register/register.component';
import { LayoutComponent } from './app/home/layout/layout.component';
import { MyGameSessionComponent } from './app/myGame/my-game-session/my-game-session.component';
import { UnauthenticatedOnlyGuard } from './app/authentication/guards/unauthenticated-only.guard';
import { routes as myGameRoutes } from './app/myGame/routes';
import { of, switchMap } from 'rxjs';

function loadProfileFactory(profileService: ProfileService) {
  return () => profileService.getProfile().pipe(switchMap(x => {
    return of(x != null)
  }));
}

function HttpLoaderFactory(http: HttpClient) {
  return new TranslateHttpLoader(http);
}

if (environment.production) {
  enableProdMode();
}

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
      ...myGameRoutes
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

bootstrapApplication(AppComponent, {
  providers: [
    importProvidersFrom(
      BrowserModule,
      TabsModule.forRoot(),
      ModalModule.forRoot(),
      PaginationModule.forRoot(),
      CollapseModule.forRoot(),
      ProgressbarModule.forRoot(),
      AccordionModule.forRoot(),
      TranslateModule.forRoot({
        defaultLanguage: 'en',
        loader: {
          provide: TranslateLoader,
          useFactory: HttpLoaderFactory,
          deps: [HttpClient]
        }
      }), FormsModule),
    httpInterceptorProviders,
    { provide: LocationStrategy, useClass: HashLocationStrategy },
    provideAppInitializer(() => {
      const initializerFn = (loadProfileFactory)(inject(ProfileService));
      return initializerFn();
    }),
    provideHttpClient(withInterceptorsFromDi()),
    provideAnimations(),
    provideRouter(routes, withComponentInputBinding())
  ]
})
  .catch(err => console.error(err));
