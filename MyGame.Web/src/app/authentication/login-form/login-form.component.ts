import { ChangeDetectionStrategy, Component, OnInit, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormGroup, NonNullableFormBuilder, Validators, FormControl, ReactiveFormsModule } from '@angular/forms';
import { AuthenticationService } from '../authentication.service';
import { ProfileService } from '../profile.service';
import { Router, RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { switchMap, throwError } from 'rxjs';
import { catchError } from "rxjs/operators";
import { btnClass, inputClass } from "@/src/app/shared/forms/ui";
import { FormErrorComponent } from "@/src/app/shared/forms/form-error.component";

@Component({
    selector: 'app-login-form',
    templateUrl: './login-form.component.html',
    styleUrls: ['./login-form.component.scss'],
  imports: [ReactiveFormsModule, RouterLink, TranslatePipe, FormErrorComponent],
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class LoginFormComponent implements OnInit {
  isLoggingIn = signal(false);
  loginError = signal('');
  loginForm: FormGroup<{
    username: FormControl<string>,
    password: FormControl<string>
  }>;

  constructor(
    private formBuilder: NonNullableFormBuilder,
    private authenticationService: AuthenticationService,
    private profileService: ProfileService,
    private router: Router
  ) {
    this.loginForm = this.formBuilder.group({
      username: ['', Validators.required],
      password: ['', Validators.required]
    });
  }

  ngOnInit(): void {
  }

  handleSubmit() {
    this.isLoggingIn.set(true);
    this.loginError.set('');
    this.authenticationService.login(this.loginForm.value.username!, this.loginForm.value.password!)
      .pipe(
        catchError((error: HttpErrorResponse) => {
          if (error.status === 400) {
            return throwError(() => ({ message: 'Portal.UsernameOrPasswordError' }));
          }

          return throwError(() => ({ message: 'Portal.LoginFailed' }));
        }),
        switchMap(() => {
          return this.profileService.getProfile()
        })
      )
      .subscribe({
        next: () => {
          this.isLoggingIn.set(false);
          this.router.navigate(['/']);
        },
        error: error => {
          this.isLoggingIn.set(false);
          this.loginError.set(error.message);
        },
      });
  }

  get canLogIn() {
    return !this.loginForm.invalid && !this.isLoggingIn();
  }

  protected readonly inputClass = inputClass;
  protected readonly btnClass = btnClass;
}
