import { ChangeDetectionStrategy, Component, OnInit } from '@angular/core';
import { NonNullableFormBuilder, FormControl, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { Profile } from '../models/profile';
import { ProfileService } from '../profile.service';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
    selector: 'app-profile',
    templateUrl: './profile.component.html',
    styleUrls: ['./profile.component.scss'],
    imports: [ReactiveFormsModule, TranslatePipe],
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class ProfileComponent implements OnInit {
  profile!: Profile | null;
  profileForm!: FormGroup<{
    nickName: FormControl<string>,
    avatar: FormControl<string>,
    language: FormControl<string>,
    timeToChooseQuestionByPlayers: FormControl<number>,
    timeToAnswerQuestion: FormControl<number>,
    timeToGiveSecretQuestionAway: FormControl<number>,
    timeToMakeABet: FormControl<number>,
    timeToSelectFinalTheme: FormControl<number>,
    timeToThinkOnFinalQuestion: FormControl<number>,
    noPenaltyForWrongAnswer: FormControl<boolean>,
  }>;
  sizeTooLarge: boolean = false;

  constructor(
    private activatedRoute: ActivatedRoute,
    private formBuilder: NonNullableFormBuilder,
    private profileService: ProfileService
  ) { }

  ngOnInit(): void {
    this.activatedRoute.data.subscribe(x => {
      this.profile = x.profile;
      this.createForm();
    });
  }

  handleSubmit(): void {
    const profile = this.getFormValue();

    this.profileService
      .updateProfile(profile)
      .subscribe(() => {
        this.profile = profile;
        this.createForm();
      });
  }

  onAvatarChange(event: any): void {
    const file = event.target.files[0];
    this.sizeTooLarge = false;
    if (file.size / 1024 > 1024) {
      this.sizeTooLarge = true;
      return;
    }

    const reader = new FileReader();
    reader.readAsDataURL(file);
    reader.onload = () => {
      this.profileForm.get('avatar')?.setValue(reader.result?.toString() || '');
      this.profileForm.markAsDirty();
    };
  }

  private createForm() {
    if (this.profile == null) return;
    this.profileForm = this.formBuilder.group({
      nickName: [this.profile.nickName, Validators.required],
      avatar: [this.profile.avatar],
      language: [this.profile.language, Validators.required],
      timeToChooseQuestionByPlayers: [this.profile.timeToChooseQuestionByPlayers],
      timeToAnswerQuestion: [this.profile.timeToAnswerQuestion],
      timeToGiveSecretQuestionAway: [this.profile.timeToGiveSecretQuestionAway],
      timeToMakeABet: [this.profile.timeToMakeABet],
      timeToSelectFinalTheme: [this.profile.timeToSelectFinalTheme],
      timeToThinkOnFinalQuestion: [this.profile.timeToThinkOnFinalQuestion],
      noPenaltyForWrongAnswer: [this.profile.noPenaltyForWrongAnswer],
    });
  }

  private getFormValue(): Profile {
    return {
      id: this.profile?.id || '',
      username: '',
      nickName: this.profileForm.value.nickName!,
      avatar: this.profileForm.value.avatar!,
      language: this.profileForm.value.language!,
      timeToChooseQuestionByPlayers: this.profileForm.value.timeToChooseQuestionByPlayers!,
      timeToAnswerQuestion: this.profileForm.value.timeToAnswerQuestion!,
      timeToGiveSecretQuestionAway: this.profileForm.value.timeToGiveSecretQuestionAway!,
      timeToMakeABet: this.profileForm.value.timeToMakeABet!,
      timeToSelectFinalTheme: this.profileForm.value.timeToSelectFinalTheme!,
      timeToThinkOnFinalQuestion: this.profileForm.value.timeToThinkOnFinalQuestion!,
      noPenaltyForWrongAnswer: this.profileForm.value.noPenaltyForWrongAnswer!
    };
  }
}
