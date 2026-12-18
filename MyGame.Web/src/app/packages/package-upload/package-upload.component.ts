import { HttpErrorResponse, HttpEvent, HttpEventType } from '@angular/common/http';
import { Component, inject, OnDestroy, OnInit, signal } from '@angular/core';
import { NonNullableFormBuilder, FormGroup, Validators, FormControl, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { HubConnection } from '@microsoft/signalr';
import { TranslatePipe } from '@ngx-translate/core';
import { SignalrService } from '@/src/app/shared/signalr/signalr.service';
import { Subscription, timer } from "rxjs";
import { PackageUploadProgress } from "@/src/app/packages/models/package-upload-progress";
import { PackagesService } from "@/src/app/packages/packages.service";
import { FormErrorComponent } from "@/src/app/shared/forms/form-error.component";
import { btnClass, inputClass } from "@/src/app/shared/forms/ui";
import { ToastService } from "@/src/app/shared/toasts/toast.service";

@Component({
  selector: 'mg-package-upload',
  templateUrl: './package-upload.component.html',
  styleUrls: ['./package-upload.component.scss'],
  imports: [ReactiveFormsModule, TranslatePipe, FormErrorComponent]
})
export class MyGamePackageUploadComponent implements OnInit, OnDestroy {
  private packagesService = inject(PackagesService);
  private formBuilder = inject(NonNullableFormBuilder);
  private router = inject(Router);
  private signalrService = inject(SignalrService);
  private toastService = inject(ToastService);

  private hubConnection: HubConnection | null = null;
  private destroyed = false;
  private finishedRedirect: Subscription | null = null;
  packageForm!: FormGroup<{
    packageName: FormControl<string>,
    file: FormControl<any>
  }>;
  uploadError = signal('');
  uploadErrorParams = signal({});
  uploadedPackageId = signal('');
  uploadMessages = signal<PackageUploadProgress[]>([]);
  displayUploadMessages = signal(false);
  loadedPercentage = signal(0);
  uploadInProgress = signal(false);

  ngOnInit(): void {
    this.createForm();
    this.createHubConnection();
  }

  ngOnDestroy(): void {
    this.destroyed = true;
    this.finishedRedirect?.unsubscribe();
    this.hubConnection?.stop();
  }

  onFileChange(event: any) {
    this.packageForm.get('file')?.setValue(event.target.files[0]);
  }

  handleSubmit() {
    if (this.packageForm.invalid || this.uploadInProgress()) return;

    this.uploadError.set('');
    const { packageName, file } = this.packageForm.value;

    this.loadedPercentage.set(0);
    this.uploadInProgress.set(true);
    this.uploadMessages.set([]);
    this.displayUploadMessages.set(false);
    this.uploadedPackageId.set('');
    this.packagesService
      .uploadPackage({ packageName: packageName!, file })
      .subscribe({
        next: (event: HttpEvent<any>) => {
          switch (event.type) {
            case HttpEventType.UploadProgress: {
              const total = event.total ?? 0;
              if (total > 0) {
                this.loadedPercentage.set(Math.round(event.loaded / total * 100));
              }
              break;
            }
            case HttpEventType.Response:
              this.uploadedPackageId.set(event.body);
              this.uploadInProgress.set(false);
              this.displayUploadMessages.set(true);
              break;
          }
        },
        error: (err: HttpErrorResponse) => {
          this.uploadErrorParams.set({});
          if (err.status === 409) {
            if (err.error.entityId) {
              this.uploadError.set('Portal.PackageUploadContentAlreadyExists');
              this.uploadErrorParams.set({ name: err.error.entityName });
            } else {
              this.uploadError.set('Portal.PackageUploadGenericError');
            }
          } else {
            this.uploadError.set('Portal.PackageUploadGenericError');
          }
          this.uploadInProgress.set(false);
        }
      });
  }

  private createForm() {
    this.packageForm = this.formBuilder.group({
      packageName: ['', Validators.required],
      file: ['', Validators.required]
    });
  }

  private async createHubConnection() {
    try {
      const connection = await this.signalrService.createHubConnection('packageUpload');
      if (this.destroyed) {
        await connection.stop();
        return;
      }

      this.hubConnection = connection;

      this.hubConnection.on('ProgressUpdate', (event: PackageUploadProgress) => {
        if (this.destroyed || event.PackageId != this.uploadedPackageId()) return;

        this.uploadMessages.update(values => [event, ...values].slice(0, 20));

        if (event.Message == "Portal.Finished") {
          this.finishedRedirect?.unsubscribe();
          this.finishedRedirect = timer(5000).subscribe(() => {
            this.finishedRedirect = null;
            this.router.navigate(['/sessions/create']);
          });
        }
      });
    } catch {
      this.toastService.error('Portal.FailedToConnect');
    }
  }

  protected readonly inputClass = inputClass;
  protected readonly btnClass = btnClass;
}
