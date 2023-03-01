import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { TranslateModule } from '@ngx-translate/core';
import { LoginFormComponent } from './login-form/login-form.component';
import { AuthenticationService } from './authentication.service';
import { RegisterComponent } from './register/register.component';
import { ProfileComponent } from './profile/profile.component';

@NgModule({
  declarations: [
    LoginFormComponent,
    RegisterComponent,
    ProfileComponent
  ],
  exports: [
    LoginFormComponent
  ],
  providers: [
    AuthenticationService
  ],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterModule,
    TranslateModule
  ]
})
export class AuthenticationModule { }
