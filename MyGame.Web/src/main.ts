import { enableProdMode, provideAppInitializer, inject, importProvidersFrom, provideZoneChangeDetection } from '@angular/core';
import { environment } from './environments/environment';
import { httpInterceptorProviders } from './app/shared/interceptors/interceptors';
import { LocationStrategy, HashLocationStrategy } from '@angular/common';
import { ProfileService } from './app/authentication/profile.service';
import { provideHttpClient, withInterceptorsFromDi, withXhr } from '@angular/common/http';
import { BrowserModule, bootstrapApplication } from '@angular/platform-browser';
import { TabsModule } from 'ngx-bootstrap/tabs';
import { ModalModule } from 'ngx-bootstrap/modal';
import { PaginationModule } from 'ngx-bootstrap/pagination';
import { CollapseModule } from 'ngx-bootstrap/collapse';
import { ProgressbarModule } from 'ngx-bootstrap/progressbar';
import { AccordionModule } from 'ngx-bootstrap/accordion';
import { provideTranslateService } from '@ngx-translate/core';
import { FormsModule } from '@angular/forms';
import { AppComponent } from './app/app.component';
import { provideTranslateHttpLoader } from '@ngx-translate/http-loader';
import { provideRouter, Routes, withComponentInputBinding } from '@angular/router';
import { IsLoggedInGuard } from './app/authentication/guards/is-logged-in.guard';
import { LoginFormComponent } from './app/authentication/login-form/login-form.component';
import { ProfileComponent } from './app/authentication/profile/profile.component';
import { ProfileResolver } from './app/authentication/profile/profile.resolver';
import { RegisterComponent } from './app/authentication/register/register.component';
import { LayoutComponent } from './app/home/layout/layout.component';
import { UnauthenticatedOnlyGuard } from './app/authentication/guards/unauthenticated-only.guard';
import { layoutRoutes as packagesStandaloneRoutes } from './app/packages/routes';
import { layoutRoutes as sessionsLayoutRoutes } from './app/sessions/routes';
import { standaloneRoutes as sessionsStandaloneRoutes } from './app/sessions/routes';
import { of, switchMap } from 'rxjs';

function loadProfileFactory(profileService: ProfileService) {
  return () => profileService.getProfile().pipe(switchMap(x => {
    return of(x != null)
  }));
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
      ...packagesStandaloneRoutes,
      {
        path: 'profile',
        component: ProfileComponent,
        resolve: {
          profile: ProfileResolver
        }
      }
    ]
  },
  ...sessionsStandaloneRoutes,
  {
    path: '',
    component: LayoutComponent,
    canActivate: [IsLoggedInGuard],
    children: [

    ]
  },
  {
    path: '**',
    redirectTo: '/'
  }
];

bootstrapApplication(AppComponent, {
  providers: [
    provideZoneChangeDetection(),importProvidersFrom(
      BrowserModule,
      TabsModule,
      ModalModule,
      PaginationModule,
      CollapseModule,
      ProgressbarModule,
      AccordionModule,
      FormsModule),
    httpInterceptorProviders,
    provideTranslateService({
      fallbackLang: 'en',
      loader: provideTranslateHttpLoader({
        prefix: '/assets/i18n/',
        suffix: '.json'
      })
    }),
    { provide: LocationStrategy, useClass: HashLocationStrategy },
    provideAppInitializer(() => {
      const initializerFn = (loadProfileFactory)(inject(ProfileService));
      return initializerFn();
    }),
    provideHttpClient(withXhr(), withInterceptorsFromDi()),
    provideRouter(routes, withComponentInputBinding())
  ]
})
  .catch(err => console.error(err));
