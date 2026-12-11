import { inject, Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { MyGamePagination } from "@/src/app/myGame/models/my-game-pagination";
import { environment } from "@/src/environments/environment";
import { PackageListItem } from "@/src/app/packages/models/package-list-item";
import { paginate } from "@/src/app/shared/http/pagination";
import { PackageDetails } from "@/src/app/packages/models/package-details";
import { UploadPackageCommand } from "@/src/app/packages/models/upload-package-command";

@Injectable({
  providedIn: 'root'
})
export class PackagesService {
  private httpClient = inject(HttpClient);

  getPackages(page: number = 1, pageSize: number = 10): Observable<MyGamePagination<PackageListItem>> {
    return paginate(this.httpClient, `${environment.apiUrl}packages`, page, pageSize);
  }

  getPackageDetails(packageId: string): Observable<PackageDetails> {
    return this.httpClient.get<PackageDetails>(`${environment.apiUrl}packages/${packageId}`);
  }

  uploadPackage(packageUpload: UploadPackageCommand) {
    const formData = new FormData();
    formData.append("file", packageUpload.file);
    formData.append("name", packageUpload.packageName);

    return this.httpClient.post(`${environment.apiUrl}packages`, formData, {
      reportUploadProgress: true,
      observe: 'events'
    });
  }
}
