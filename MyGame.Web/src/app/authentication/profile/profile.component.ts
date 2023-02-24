import { Component, OnInit } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { Profile } from '../models/profile';
import { ProfileService } from '../profile.service';

@Component({
  selector: 'app-profile',
  templateUrl: './profile.component.html',
  styleUrls: ['./profile.component.scss']
})
export class ProfileComponent implements OnInit {
  profile!: Profile | null;
  profileForm!: UntypedFormGroup;
  sizeTooLarge: boolean = false;

  constructor(
    private activatedRoute: ActivatedRoute,
    private formBuilder: UntypedFormBuilder,
    private profileService: ProfileService
  ) { }

  ngOnInit(): void {
    this.activatedRoute.data.subscribe(x => {
      this.profile = x.profile;
      this.createForm();
    });
  }

  handleSubmit(): void {
    this.profileService
      .updateProfile(this.profileForm.value)
      .subscribe(() => {
        this.profile = this.profileForm.value;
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
      this.profileForm.get('avatar')?.setValue(reader.result);
      this.profileForm.markAsDirty();
    };
  }

  private createForm() {
    if (this.profile == null) return;
    this.profileForm = this.formBuilder.group({
      ...this.profile,
      nickName: [this.profile.nickName, Validators.required]
    });
  }
}
