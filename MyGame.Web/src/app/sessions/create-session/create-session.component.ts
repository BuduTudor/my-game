import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { NonNullableFormBuilder, FormGroup, FormControl, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { PackagesService } from "@/src/app/packages/packages.service";
import { SessionsService } from "@/src/app/sessions/sessions.service";
import { CreateSessionCommand } from "@/src/app/sessions/models/create-session-command";
import { PackageListItem } from "@/src/app/packages/models/package-list-item";
import { ToastService } from "@/src/app/shared/toasts/toast.service";
import { FormErrorComponent } from "@/src/app/shared/forms/form-error.component";
import { btnClass, inputClass } from "@/src/app/shared/forms/ui";

@Component({
  selector: 'mg-create-session',
  templateUrl: './create-session.component.html',
  styleUrls: ['./create-session.component.scss'],
  imports: [ReactiveFormsModule, TranslatePipe, FormErrorComponent],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CreateSessionComponent implements OnInit {
  private packagesService = inject(PackagesService);
  private sessionsService = inject(SessionsService);
  private formBuilder = inject(NonNullableFormBuilder);
  private router = inject(Router);
  private toastService = inject(ToastService);

  sessionForm!: FormGroup<{
    name: FormControl<string>,
    maximumNumberOfPlayers: FormControl<number>,
    packageId: FormControl<string>
  }>;
  readonly packages = signal<PackageListItem[]>([]);
  readonly processingInProgress = signal(false);

  ngOnInit(): void {
    this.sessionForm = this.formBuilder.group({
      name: ['', Validators.required],
      maximumNumberOfPlayers: [1, [Validators.min(1), Validators.max(8)]],
      packageId: ['', Validators.required]
    });
    this.packagesService.getPackages()
      .subscribe({
        next: packages => {
          this.packages.set(packages);
        },
        error: () => {
          this.toastService.error('Portal.FailedToLoadPackages');
        }
      })
  }

  handleSubmit(): void {
    if (this.processingInProgress()) return;

    const command: CreateSessionCommand = {
      packageId: this.sessionForm.value.packageId!,
      name: this.sessionForm.value.name!,
      maximumNumberOfPlayers: this.sessionForm.value.maximumNumberOfPlayers!
    };
    this.processingInProgress.set(true);
    this.sessionsService.createSession(command)
      .subscribe({
        next: sessionId => {
          this.processingInProgress.set(false);
          this.router.navigate(['/sessions', sessionId]);
        },
        error: () => {
          this.processingInProgress.set(false);
          this.toastService.error('Portal.FailedToCreateSession');
        }
      });
  }

  protected readonly inputClass = inputClass;
  protected readonly btnClass = btnClass;
}
