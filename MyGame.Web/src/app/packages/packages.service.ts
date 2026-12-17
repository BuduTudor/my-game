import { inject, Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { environment } from "@/src/environments/environment";
import { PackageListItem } from "@/src/app/packages/models/package-list-item";
import { PackageDetails } from "@/src/app/packages/models/package-details";
import { UploadPackageCommand } from "@/src/app/packages/models/upload-package-command";

@Injectable({
  providedIn: 'root'
})
export class PackagesService {
  private httpClient = inject(HttpClient);

  getPackages(): Observable<PackageListItem[]> {
    return this.httpClient.get<PackageListItem[]>(`${environment.apiUrl}packages`);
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
