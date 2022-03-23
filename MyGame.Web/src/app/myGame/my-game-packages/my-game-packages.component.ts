import { HttpErrorResponse, HttpEvent, HttpEventType } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MyGamePackageListInfo } from '../models/my-game-package-list-info';
import { MyGameService } from '../my-game.service';

@Component({
  selector: 'app-my-game-packages',
  templateUrl: './my-game-packages.component.html',
  styleUrls: ['./my-game-packages.component.scss']
})
export class MyGamePackagesComponent implements OnInit {
  packageForm!: FormGroup;
  uploadError!: string;
  packages: MyGamePackageListInfo[] = [];

  loadedPercentage: number = 0;
  uploadInProgress: boolean = false;
  totalPackages: number = 0;
  page: number = 1;
  pageSize: number = 10;

  constructor(
    private myGameService: MyGameService,
    private formBuilder: FormBuilder
  ) { }

  ngOnInit(): void {
    this.loadPackages();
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
      .uploadPackage({ packageName, file })
      .subscribe((event: HttpEvent<any>) => {
        switch (event.type)
        {
          case HttpEventType.UploadProgress:
            var eventTotal = event.total ? event.total : 0;
            this.loadedPercentage = Math.round(event.loaded / eventTotal * 100);
            this.uploadInProgress = false;
            break;
          case HttpEventType.Response:
            this.uploadInProgress = true;
            this.loadPackages();
            break;
        }
      }, (err: HttpErrorResponse) => {
        if (err.status === 409) {
          this.uploadError = err.error.pacckageChecksumConflict
            ? `A package with the same content was already uploaded (${err.error.packageName})`
            : (err.error.packageNameConflict ? `A package with the same name already exists` : 'Something happened')
        } else {
          this.uploadError = 'Something happened';
        }
        this.uploadInProgress = false;
      });
  }

  remove(packageId: string) {
    this.myGameService.removePackage(packageId).subscribe(() => {
      this.loadPackages();
    });
  }

  pageChanged(event: any): void {
    this.page = event.page;
    this.loadPackages();
  }

  private createForm() {
    this.packageForm = this.formBuilder.group({
      packageName: ['', Validators.required],
      file: ['', Validators.required]
    });
  }

  private loadPackages() {
    this.myGameService
      .getPackages(this.page, this.pageSize)
      .subscribe(result => {
        this.packages = result.items;
        this.totalPackages = result.totalItems;
      });
  }
}
