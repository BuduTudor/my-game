import { Routes } from '@angular/router';
import { IsLoggedInGuard } from '../authentication/guards/is-logged-in.guard';
import { PackagesListComponent } from "@/src/app/packages/packages-list/packages-list.component";
import { PackageDetailsComponent } from "@/src/app/packages/package-details/package-details.component";
import { MyGamePackageUploadComponent } from "@/src/app/packages/package-upload/package-upload.component";

export const layoutRoutes: Routes = [
  {
    path: 'packages',
    component: PackagesListComponent,
    canActivate: [IsLoggedInGuard]
  },
  {
    path: 'packages/add',
    component: MyGamePackageUploadComponent,
    canActivate: [IsLoggedInGuard]
  },
  {
    path: 'packages/:packageId',
    component: PackageDetailsComponent,
    canActivate: [IsLoggedInGuard]
  }
];
