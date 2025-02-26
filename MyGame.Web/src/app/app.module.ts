import { NgModule, inject, provideAppInitializer } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { HashLocationStrategy, LocationStrategy } from '@angular/common';
import { HttpClient, provideHttpClient, withInterceptorsFromDi } from '@angular/common/http';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { TabsModule } from 'ngx-bootstrap/tabs';
import { FormsModule } from '@angular/forms';
import { ModalModule } from 'ngx-bootstrap/modal';
import { PaginationModule } from 'ngx-bootstrap/pagination';
import { CollapseModule } from 'ngx-bootstrap/collapse';
import { ProgressbarModule } from 'ngx-bootstrap/progressbar';
import { AccordionModule } from 'ngx-bootstrap/accordion';
import { TranslateLoader, TranslateModule } from '@ngx-translate/core';
import { TranslateHttpLoader } from '@ngx-translate/http-loader';
import { AuthenticationModule } from './authentication/authentication.module';

import { HomeComponent } from './home/home/home.component';
import { NavbarComponent } from './home/navbar/navbar.component';

import { httpInterceptorProviders } from './shared/interceptors/interceptors';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { LayoutComponent } from './home/layout/layout.component';

import { MyGameModule } from './myGame/my-game.module';
import { ConfirmationModalComponent } from './shared/modals/confirmation-modal/confirmation-modal.component';
import { ProfileService } from './authentication/profile.service';
import { VotingModule } from './voting/voting.module';

export function HttpLoaderFactory(http: HttpClient) {
  return new TranslateHttpLoader(http);
}

function loadProfileFactory(profileService: ProfileService) {
  return () => profileService.loadProfile();
}

@NgModule({ declarations: [
        AppComponent,
        HomeComponent,
        NavbarComponent,
        LayoutComponent,
        ConfirmationModalComponent
    ],
    bootstrap: [AppComponent], imports: [BrowserModule,
        AppRoutingModule,
        AuthenticationModule,
        BrowserAnimationsModule,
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
        }),
        FormsModule,
        MyGameModule,
        VotingModule], providers: [
        httpInterceptorProviders,
        { provide: LocationStrategy, useClass: HashLocationStrategy },
        provideAppInitializer(() => {
        const initializerFn = (loadProfileFactory)(inject(ProfileService));
        return initializerFn();
      }),
        provideHttpClient(withInterceptorsFromDi())
    ] })
export class AppModule { }
