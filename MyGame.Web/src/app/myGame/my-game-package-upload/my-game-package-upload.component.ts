import { HttpErrorResponse, HttpEvent, HttpEventType } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, OnDestroy, OnInit, signal } from '@angular/core';
import { NonNullableFormBuilder, FormGroup, Validators, FormControl, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MyGameService } from '../my-game.service';
import { HubConnection } from '@microsoft/signalr';
import { MyGamePackageUploadProgress } from '../models/my-game-package-upload-progress';
import { ProgressbarComponent } from 'ngx-bootstrap/progressbar';
import { TranslatePipe } from '@ngx-translate/core';
import { SignalrService } from '@/src/app/shared/signalr/signalr.service';
import { timer } from "rxjs";

@Component({
  selector: 'app-my-game-package-upload',
  templateUrl: './my-game-package-upload.component.html',
  styleUrls: ['./my-game-package-upload.component.scss'],
  imports: [ReactiveFormsModule, ProgressbarComponent, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MyGamePackageUploadComponent implements OnInit, OnDestroy {
  private hubConnection!: HubConnection;
  packageForm!: FormGroup<{
    packageName: FormControl<string>,
    file: FormControl<any>
  }>;
  uploadError = signal('');
  uploadErrorParams = signal({});
  uploadedPackageId = signal('');
  uploadMessages = signal<MyGamePackageUploadProgress[]>([]);
  displayUploadMessages = signal(false);
  loadedPercentage = signal(0);
  uploadInProgress = signal(false);

  constructor(
    private myGameService: MyGameService,
    private formBuilder: NonNullableFormBuilder,
    private router: Router,
    private signalrService: SignalrService
  ) { }

  ngOnInit(): void {
    this.createForm();
    this.createHubConnection();
  }

  ngOnDestroy(): void {
    this.hubConnection?.stop();
  }

  onFileChange(event: any) {
    this.packageForm.get('file')?.setValue(event.target.files[0]);
  }

  handleSubmit() {
    if (this.packageForm.invalid) return;

    this.uploadError.set('');
    const { packageName, file } = this.packageForm.value;

    this.loadedPercentage.set(0);
    this.uploadInProgress.set(true);
    this.uploadMessages.set([]);
    this.displayUploadMessages.set(false);
    this.uploadedPackageId.set('');
    this.myGameService
      .uploadPackage({ packageName: packageName!, file })
      .subscribe({
        next: (event: HttpEvent<any>) => {
          switch (event.type) {
            case HttpEventType.UploadProgress:
              const eventTotal = event.total ? event.total : 0;
              this.loadedPercentage.set(Math.round(event.loaded / eventTotal * 100));
              break;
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
    this.hubConnection = await this.signalrService.createHubConnection('packageUpload');

    this.hubConnection.on('ProgressUpdate', (event: MyGamePackageUploadProgress) => {
      if (event.PackageId != this.uploadedPackageId()) return;

      this.uploadMessages.set([event, ...this.uploadMessages().splice(0, 19)]);

      if (event.Message == "Portal.Finished") {
        timer(5000).subscribe(() => {
          this.router.navigate(['/packages/', event.PackageId]);
        });
      }
    });
  }
}
