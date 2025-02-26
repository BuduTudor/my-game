import { Component, OnInit } from '@angular/core';
import { AbstractControl, NonNullableFormBuilder, FormGroup, ValidationErrors, Validators, FormControl } from '@angular/forms';
import { AuthenticationService } from '../authentication.service';
import { ProfileService } from '../profile.service';

@Component({
    selector: 'app-register',
    templateUrl: './register.component.html',
    styleUrls: ['./register.component.scss'],
    standalone: false
})
export class RegisterComponent implements OnInit {
  registerForm: FormGroup<{
    username: FormControl<string>,
    password: FormControl<string>,
    confirmPassword: FormControl<string>,
    language: FormControl<string>,
  }>;

  constructor(
    private formBuilder: NonNullableFormBuilder,
    private authenticationService: AuthenticationService,
    private profileService: ProfileService
  ) {
    this.registerForm = this.formBuilder.group({
      username: ['', Validators.required],
      password: ['', [Validators.required, Validators.minLength(8)]],
      confirmPassword: ['', Validators.required],
      language: [this.profileService.language, Validators.required]
    }, { validators: [this.passwordMatchValidator]});
  }

  ngOnInit(): void {
  }

  handleSubmit() {
    this.authenticationService.register({
      username: this.registerForm.value.username!,
      password: this.registerForm.value.password!,
      passwordConfirmation: this.registerForm.value.confirmPassword!,
      language: this.registerForm.value.language!
    }).subscribe(() => {
    })
  }

  private passwordMatchValidator(group: AbstractControl): ValidationErrors | null {
    const password = group.get('password')?.value;
    const confirmPassword = group.get('confirmPassword')?.value;

    return password === confirmPassword
      ? null
      : {
        passwordsDontMatch: true
      };
  }
}
