import { HttpErrorResponse, HttpEvent, HttpEventType } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { NonNullableFormBuilder, FormGroup, Validators, FormControl } from '@angular/forms';
import { Router } from '@angular/router';
import { MyGameService } from '../my-game.service';

@Component({
  selector: 'app-my-game-package-upload',
  templateUrl: './my-game-package-upload.component.html',
  styleUrls: ['./my-game-package-upload.component.scss']
})
export class MyGamePackageUploadComponent implements OnInit {
  packageForm!: FormGroup<{
    packageName: FormControl<string>,
    file: FormControl<any>
  }>;
  uploadError!: string;
  uploadErrorParams: any = {};

  constructor(
    private myGameService: MyGameService,
    private formBuilder: NonNullableFormBuilder,
    private router: Router
  ) {}

  loadedPercentage: number = 0;
  uploadInProgress: boolean = false;

  ngOnInit(): void {
    this.createForm();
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
              this.uploadInProgress = false;
              this.router.navigate(['/packages/', event.body]);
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
}
