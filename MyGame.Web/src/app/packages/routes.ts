import { Routes } from '@angular/router';
import { PackageUploadComponent } from "@/src/app/packages/package-upload/package-upload.component";

export const layoutRoutes: Routes = [
  {
    path: 'packages/upload',
    component: PackageUploadComponent
  }
];
