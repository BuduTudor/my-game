import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Observable } from 'rxjs';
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
  packages$!: Observable<MyGamePackageListInfo[]>;

  constructor(
    private myGameService: MyGameService,
    private formBuilder: FormBuilder
  ) { }

  ngOnInit(): void {
    this.packages$ = this.myGameService.getPackages();
    this.createForm();
  }

  onFileChange(event: any) {
    this.packageForm.get('file')?.setValue(event.target.files[0]);
  }

  handleSubmit() {
    if (this.packageForm.invalid) return;

    this.uploadError = '';
    const { packageName, file } = this.packageForm.value;

    this.myGameService
      .uploadPackage({ packageName, file })
      .subscribe(() => {
        this.packages$ = this.myGameService.getPackages();
      }, (err: HttpErrorResponse) => {
        if (err.status === 409) {
          this.uploadError = err.error.pacckageChecksumConflict
            ? `A package with the same content was already uploaded (${err.error.packageName})`
            : (err.error.packageNameConflict ? `A package with the same name already exists` : 'Something happened')
        } else {
          this.uploadError = 'Something happened';
        }
      });
  }

  remove(packageId: string) {
    this.myGameService.removePackage(packageId).subscribe(() => {
      this.packages$ = this.myGameService.getPackages();
    });
  }

  private createForm() {
    this.packageForm = this.formBuilder.group({
      packageName: ['', Validators.required],
      file: ['', Validators.required]
    });
  }
}
