import { Component, OnInit } from '@angular/core';
import { UntypedFormGroup, UntypedFormBuilder, Validators } from '@angular/forms';
import { AuthenticationService } from '../authentication.service';

@Component({
  selector: 'app-login-form',
  templateUrl: './login-form.component.html',
  styleUrls: ['./login-form.component.scss']
})
export class LoginFormComponent implements OnInit {
  isLoggingIn: boolean = false;
  loginError: string = '';
  loginForm: UntypedFormGroup;

  constructor(
    private formBuilder: UntypedFormBuilder,
    private authenticationService: AuthenticationService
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
      this.authenticationService.login(this.loginForm.get('username')?.value, this.loginForm.get('password')?.value)
        .subscribe(x => {
          if (!x.isSuccessful) {
            this.loginError = 'Incorrect Username or Password';
          }
        });
      this.isLoggingIn = false;
    } catch (ex: any) {
      this.isLoggingIn = false;
      this.loginError = ex.message;
    }
  }
}
