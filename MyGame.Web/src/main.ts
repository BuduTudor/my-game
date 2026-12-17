import { enableProdMode, provideAppInitializer, inject, importProvidersFrom, provideZoneChangeDetection } from '@angular/core';
import { environment } from './environments/environment';
import { httpInterceptorProviders } from './app/shared/interceptors/interceptors';
import { LocationStrategy, HashLocationStrategy } from '@angular/common';
import { ProfileService } from './app/authentication/profile.service';
import { provideHttpClient, withInterceptorsFromDi, withXhr } from '@angular/common/http';
import { BrowserModule, bootstrapApplication } from '@angular/platform-browser';
import { provideTranslateService } from '@ngx-translate/core';
import { FormsModule } from '@angular/forms';
import { AppComponent } from './app/app.component';
import { provideTranslateHttpLoader } from '@ngx-translate/http-loader';
import { provideRouter, Routes, withComponentInputBinding } from '@angular/router';
import { IsLoggedInGuard } from './app/authentication/guards/is-logged-in.guard';
import { LoginFormComponent } from './app/authentication/login-form/login-form.component';
import { RegisterComponent } from './app/authentication/register/register.component';
import { UnauthenticatedOnlyGuard } from './app/authentication/guards/unauthenticated-only.guard';
import { standaloneRoutes as sessionsStandaloneRoutes, layoutRoutes as sessionsLayoutRoutes } from './app/sessions/routes';
import { layoutRoutes as packagesLayoutRoutes } from './app/packages/routes';
import { of } from 'rxjs';
import { catchError, map } from "rxjs/operators";
import { LayoutComponent } from "@/src/app/home/layout/layout.component";

function loadProfileFactory(profileService: ProfileService) {
  return () => profileService.getProfile().pipe(
    map(x => x != null),
    catchError(() => of(false))
  );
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
      ...sessionsLayoutRoutes,
      ...packagesLayoutRoutes
    ]
  },
  ...sessionsStandaloneRoutes,
  {
    path: '**',
    redirectTo: '/'
  }
];

bootstrapApplication(AppComponent, {
  providers: [
    provideZoneChangeDetection(),importProvidersFrom(
      BrowserModule,
      FormsModule),
    httpInterceptorProviders,
    provideTranslateService({
      fallbackLang: 'en',
      loader: provideTranslateHttpLoader({
        prefix: '/assets/i18n/',
        suffix: '.json'
      })
    }),
    // { provide: LocationStrategy, useClass: HashLocationStrategy },
    provideAppInitializer(() => {
      const initializerFn = (loadProfileFactory)(inject(ProfileService));
      return initializerFn();
    }),
    provideHttpClient(withXhr(), withInterceptorsFromDi()),
    provideRouter(routes, withComponentInputBinding())
  ]
})
  .catch(err => console.error(err));
