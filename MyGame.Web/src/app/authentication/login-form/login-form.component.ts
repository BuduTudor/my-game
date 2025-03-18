import { ChangeDetectionStrategy, Component, OnInit, signal } from '@angular/core';
import { FormGroup, NonNullableFormBuilder, Validators, FormControl, ReactiveFormsModule } from '@angular/forms';
import { AuthenticationService } from '../authentication.service';
import { ProfileService } from '../profile.service';
import { Router, RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { of, switchMap, tap } from 'rxjs';

@Component({
    selector: 'app-login-form',
    templateUrl: './login-form.component.html',
    styleUrls: ['./login-form.component.scss'],
    imports: [ReactiveFormsModule, RouterLink, TranslatePipe],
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
        tap(x => {
          if (!x.isSuccessful) {
            this.loginError.set('Portal.UsernameOrPasswordError');
          }
        }),
        switchMap(x => {
          return x.isSuccessful
            ? this.profileService.getProfile()
            : of(null)
        })
      )
      .subscribe({
        next: x => {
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
}
