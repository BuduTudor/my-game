import { Component, inject, OnInit, signal } from '@angular/core';
import { NonNullableFormBuilder, FormControl, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Profile } from '../models/profile';
import { ProfileService } from '../profile.service';
import { TranslatePipe } from '@ngx-translate/core';
import { ToastService } from "@/src/app/shared/toasts/toast.service";
import { btnClass, inputClass } from "@/src/app/shared/forms/ui";
import { FormErrorComponent } from "@/src/app/shared/forms/form-error.component";
import { AuthenticationService } from "@/src/app/authentication/authentication.service";
import { Router } from "@angular/router";
import { DEFAULT_AVATAR } from "@/src/app/shared/default-avatar";
import { debounceTime, filter } from 'rxjs/operators';

@Component({
  selector: 'mg-profile',
  templateUrl: './profile.component.html',
  imports: [ReactiveFormsModule, TranslatePipe, FormErrorComponent],
  host: { class: 'flex flex-col flex-1 min-h-0' }
})
export class ProfileComponent implements OnInit {
  private profileService = inject(ProfileService);
  private authService = inject(AuthenticationService);
  private formBuilder = inject(NonNullableFormBuilder);
  private toastService = inject(ToastService);
  private router = inject(Router);

  profile = signal<Profile | null>(null);
  protected readonly defaultAvatar = DEFAULT_AVATAR;
  profileForm!: FormGroup<{
    nickName: FormControl<string>,
    avatar: FormControl<string>,
    language: FormControl<string>,
    timeToChooseQuestionByPlayers: FormControl<number>,
    timeToAnswerQuestion: FormControl<number>,
    timeToGiveSecretQuestionAway: FormControl<number>,
    timeToMakeABet: FormControl<number>,
    timeToSelectFinalTheme: FormControl<number>,
    timeToThinkOnFinalQuestion: FormControl<number>
  }>;
  sizeTooLarge = signal(false);

  ngOnInit(): void {
    this.profileService
      .getProfile()
      .subscribe({
        next: profile => {
          this.profile.set(profile);
          this.createForm();
          this.profileForm.valueChanges
            .pipe(debounceTime(750), filter(() => this.profileForm.valid))
            .subscribe(() => this.save());
        },
        error: () => {
          this.toastService.error('Portal.FailedToGetProfile');
        }
      })
  }

  private save(): void {
    const profile = this.getFormValue();

    this.profileService
      .updateProfile(profile)
      .subscribe({
        next: () => {
          this.profile.set(profile);
        },
        error: () => {
          this.toastService.error('Portal.FailedToSaveProfile');
        }
      });
  }

  onAvatarChange(event: any): void {
    const file: File | undefined = event.target.files[0];
    this.sizeTooLarge.set(false);
    if (file == null) return;

    if (!file.type.startsWith('image/')) {
      this.toastService.error('Portal.InvalidAvatarFile');
      return;
    }

    if (file.size / 1024 > 1024) {
      this.sizeTooLarge.set(true);
      return;
    }

    const reader = new FileReader();
    reader.onerror = () => this.toastService.error('Portal.FailedToReadAvatarFile');
    reader.onload = () => {
      this.profileForm.get('avatar')?.setValue(reader.result?.toString() || '');
    };
    reader.readAsDataURL(file);
  }

  signOut() {
    this.authService.signOut()
      .subscribe({
        next: () => {
          this.profileService.resetProfile();
          return this.router.navigate(['/login']);
        },
        error: () => {
          this.toastService.error('Portal.FailedToSignOut');
        }
      });
  }

  private createForm() {
    const profile = this.profile();

    if (profile == null) return;

    this.profileForm = this.formBuilder.group({
      nickName: [profile.nickName, Validators.required],
      avatar: [profile.avatar],
      language: [profile.language, Validators.required],
      timeToChooseQuestionByPlayers: [profile.timeToChooseQuestionByPlayers],
      timeToAnswerQuestion: [profile.timeToAnswerQuestion],
      timeToGiveSecretQuestionAway: [profile.timeToGiveSecretQuestionAway],
      timeToMakeABet: [profile.timeToMakeABet],
      timeToSelectFinalTheme: [profile.timeToSelectFinalTheme],
      timeToThinkOnFinalQuestion: [profile.timeToThinkOnFinalQuestion]
    });
  }

  private getFormValue(): Profile {
    const profile = this.profile();
    return {
      id: profile?.id || '',
      username: profile?.username || '',
      nickName: this.profileForm.value.nickName!,
      avatar: this.profileForm.value.avatar!,
      language: this.profileForm.value.language!,
      timeToChooseQuestionByPlayers: this.profileForm.value.timeToChooseQuestionByPlayers!,
      timeToAnswerQuestion: this.profileForm.value.timeToAnswerQuestion!,
      timeToGiveSecretQuestionAway: this.profileForm.value.timeToGiveSecretQuestionAway!,
      timeToMakeABet: this.profileForm.value.timeToMakeABet!,
      timeToSelectFinalTheme: this.profileForm.value.timeToSelectFinalTheme!,
      timeToThinkOnFinalQuestion: this.profileForm.value.timeToThinkOnFinalQuestion!
    };
  }

  protected readonly inputClass = inputClass;
  protected readonly btnClass = btnClass;
}
