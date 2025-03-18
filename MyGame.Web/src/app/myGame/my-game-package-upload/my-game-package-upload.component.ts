import { HttpErrorResponse, HttpEvent, HttpEventType } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, OnDestroy, OnInit, signal } from '@angular/core';
import { NonNullableFormBuilder, FormGroup, Validators, FormControl, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { MyGameService } from '../my-game.service';
import * as signalR from '@microsoft/signalr';
import { environment } from 'src/environments/environment';
import { AuthenticationService } from 'src/app/authentication/authentication.service';
import { MyGamePackageUploadProgress } from '../models/my-game-package-upload-progress';
import { ProgressbarComponent } from 'ngx-bootstrap/progressbar';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
    selector: 'app-my-game-package-upload',
    templateUrl: './my-game-package-upload.component.html',
    styleUrls: ['./my-game-package-upload.component.scss'],
    imports: [ReactiveFormsModule, ProgressbarComponent, TranslatePipe],
    changeDetection: ChangeDetectionStrategy.OnPush
})
export class MyGamePackageUploadComponent implements OnInit, OnDestroy {
  private hubConnection!: signalR.HubConnection;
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
    private authenticationService: AuthenticationService
  ) {}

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
          switch (event.type)
          {
            case HttpEventType.UploadProgress:
              var eventTotal = event.total ? event.total : 0;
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
            if (err.error.pacckageChecksumConflict) {
              this.uploadError.set('Portal.PackageUploadContentAlreadyExists');
              this.uploadErrorParams.set({ name: err.error.packageName });
            } else if (err.error.packageNameConflict) {
              this.uploadError.set('Portal.PackageUploadNameAlreadyExists');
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
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(`${environment.baseUrl}hubs/packageUpload`, { accessTokenFactory: () => this.authenticationService.getJwtToken() })
      .build();

    this.hubConnection.on('ProgressUpdate', (event: MyGamePackageUploadProgress) => {
      if (event.packageId != this.uploadedPackageId()) return;

      if (event.message == "Finished") {
        this.router.navigate(['/packages/', event.packageId]);
        return;
      }

      this.uploadMessages.set([event, ...this.uploadMessages().splice(0, 19)]);
    });

    await this.hubConnection.start();

    console.log('Connection started');
  }
}
