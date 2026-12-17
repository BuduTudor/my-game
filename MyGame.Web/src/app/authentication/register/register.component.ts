import { Component, OnInit } from '@angular/core';
import { AbstractControl, NonNullableFormBuilder, FormGroup, ValidationErrors, Validators, FormControl, ReactiveFormsModule } from '@angular/forms';
import { AuthenticationService } from '../authentication.service';
import { ProfileService } from '../profile.service';

import { TranslatePipe } from '@ngx-translate/core';
import { Router, RouterLink } from '@angular/router';
import { FormErrorComponent } from "@/src/app/shared/forms/form-error.component";
import { btnClass, inputClass } from "@/src/app/shared/forms/ui";
import { ToastService } from "@/src/app/shared/toasts/toast.service";
import { switchMap, throwError } from "rxjs";
import { catchError } from "rxjs/operators";

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.scss'],
  imports: [ReactiveFormsModule, TranslatePipe, RouterLink, FormErrorComponent]
})
export class RegisterComponent implements OnInit {
  registerForm: FormGroup<{
    username: FormControl<string>,
    password: FormControl<string>,
    confirmPassword: FormControl<string>,
    language: FormControl<string>,
    nickName: FormControl<string>,
  }>;

  constructor(
    private formBuilder: NonNullableFormBuilder,
    private authenticationService: AuthenticationService,
    private profileService: ProfileService,
    private router: Router,
    private toastService: ToastService,
  ) {
    this.registerForm = this.formBuilder.group({
      username: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(8)]],
      confirmPassword: ['', Validators.required],
      language: [this.profileService.language(), Validators.required],
      nickName: ['', Validators.required]
    }, { validators: [this.passwordMatchValidator]});
  }

  ngOnInit(): void {
  }

  handleSubmit() {
    this.authenticationService.register({
      username: this.registerForm.value.username!,
      password: this.registerForm.value.password!,
      passwordConfirmation: this.registerForm.value.confirmPassword!,
      language: this.registerForm.value.language!,
      nickName: this.registerForm.value.nickName!
    }).pipe(
      catchError(() => {
        return throwError(() => ({ message: 'Portal.FailedToRegister' }))
      }),
      switchMap(() => this.profileService.getProfile())
    ).subscribe({
      next: () => {
        this.router.navigate(['/']);
      },
      error: (error) => {
        this.toastService.error(error.message);
      }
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

  protected readonly btnClass = btnClass;
  protected readonly inputClass = inputClass;
}
