import { Component, OnInit } from '@angular/core';
import { FormGroup, NonNullableFormBuilder, Validators, FormControl } from '@angular/forms';
import { AuthenticationService } from '../authentication.service';
import { ProfileService } from '../profile.service';

@Component({
    selector: 'app-login-form',
    templateUrl: './login-form.component.html',
    styleUrls: ['./login-form.component.scss'],
    standalone: false
})
export class LoginFormComponent implements OnInit {
  isLoggingIn: boolean = false;
  loginError: string = '';
  loginForm: FormGroup<{
    username: FormControl<string>,
    password: FormControl<string>
  }>;

  constructor(
    private formBuilder: NonNullableFormBuilder,
    private authenticationService: AuthenticationService,
    private profileService: ProfileService
  ) {
    this.loginForm = this.formBuilder.group({
      username: ['', Validators.required],
      password: ['', Validators.required]
    });
  }

  ngOnInit(): void {
  }

  handleSubmit() {
    this.isLoggingIn = true;
    this.loginError = '';
    try {
      this.authenticationService.login(this.loginForm.value.username!, this.loginForm.value.password!)
        .subscribe(x => {
          if (!x.isSuccessful) {
            this.loginError = 'Portal.UsernameOrPasswordError';
          } else {
            this.profileService.loadProfile();
          }
        });
      this.isLoggingIn = false;
    } catch (ex: any) {
      this.isLoggingIn = false;
      this.loginError = ex.message;
    }
  }
}
