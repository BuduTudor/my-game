import { HttpErrorResponse, HttpEvent, HttpEventType } from '@angular/common/http';
import { Component, OnDestroy, OnInit } from '@angular/core';
import { NonNullableFormBuilder, FormGroup, Validators, FormControl } from '@angular/forms';
import { Router } from '@angular/router';
import { MyGameService } from '../my-game.service';
import * as signalR from '@microsoft/signalr';
import { environment } from 'src/environments/environment';
import { AuthenticationService } from 'src/app/authentication/authentication.service';
import { MyGamePackageUploadProgress } from '../models/my-game-package-upload-progress';

@Component({
  selector: 'app-my-game-package-upload',
  templateUrl: './my-game-package-upload.component.html',
  styleUrls: ['./my-game-package-upload.component.scss']
})
export class MyGamePackageUploadComponent implements OnInit, OnDestroy {
  private hubConnection!: signalR.HubConnection;
  packageForm!: FormGroup<{
    packageName: FormControl<string>,
    file: FormControl<any>
  }>;
  uploadError!: string;
  uploadErrorParams: any = {};
  uploadedPackageId: string = '';
  uploadMessages: MyGamePackageUploadProgress[] = [];
  displayUploadMessages = false;
  loadedPercentage: number = 0;
  uploadInProgress: boolean = false;

  constructor(
    private myGameService: MyGameService,
    private formBuilder: NonNullableFormBuilder,
    private router: Router,
    private authenticationService: AuthenticationService
  ) {}

  ngOnInit(): void {
    this.createForm();
    this.createHubConnection();
    this.hubConnection.on('ProgressUpdate', (event: MyGamePackageUploadProgress) => {
      if (event.packageId != this.uploadedPackageId) return;

      if (event.message == "Finished") {
        console.log('would navigate');
        this.router.navigate(['/packages/', event.packageId]);
        return;
      }

      this.uploadMessages.unshift(event);
      this.uploadMessages = this.uploadMessages.splice(0, 20);
    });
  }

  ngOnDestroy(): void {
    this.hubConnection?.stop();
  }

  onFileChange(event: any) {
    this.packageForm.get('file')?.setValue(event.target.files[0]);
  }

  handleSubmit() {
    if (this.packageForm.invalid) return;

    this.uploadError = '';
    const { packageName, file } = this.packageForm.value;

    this.loadedPercentage = 0;
    this.uploadInProgress = true;
    this.uploadMessages = [];
    this.displayUploadMessages = false;
    this.uploadedPackageId = '';
    this.myGameService
      .uploadPackage({ packageName: packageName!, file })
      .subscribe({
        next: (event: HttpEvent<any>) => {
          switch (event.type)
          {
            case HttpEventType.UploadProgress:
              var eventTotal = event.total ? event.total : 0;
              this.loadedPercentage = Math.round(event.loaded / eventTotal * 100);
              break;
            case HttpEventType.Response:
              this.uploadedPackageId = event.body;
              this.uploadInProgress = false;
              this.displayUploadMessages = true;
              break;
          }
        },
        error: (err: HttpErrorResponse) => {
          this.uploadErrorParams = {};
          if (err.status === 409) {
            if (err.error.pacckageChecksumConflict) {
              this.uploadError = 'Portal.PackageUploadContentAlreadyExists';
              this.uploadErrorParams.name = err.error.packageName;
            } else if (err.error.packageNameConflict) {
              this.uploadError = 'Portal.PackageUploadNameAlreadyExists';
            } else {
              this.uploadError = 'Portal.PackageUploadGenericError';
            }
          } else {
            this.uploadError = 'Portal.PackageUploadGenericError';
          }
          this.uploadInProgress = false;
        }
      });
  }

  private createForm() {
    this.packageForm = this.formBuilder.group({
      packageName: ['', Validators.required],
      file: ['', Validators.required]
    });
  }

   private createHubConnection() {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(`${environment.baseUrl}packageUpload`, { accessTokenFactory: () => this.authenticationService.getJwtToken() })
      .build();
    return this.hubConnection.start().then(() => console.log('Connection started'));
  }
}
