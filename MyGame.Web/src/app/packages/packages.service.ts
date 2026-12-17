import { inject, Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { environment } from "@/src/environments/environment";
import { PackageListItem } from "@/src/app/packages/models/package-list-item";
import { PackageDetails } from "@/src/app/packages/models/package-details";
import { UploadPackageCommand } from "@/src/app/packages/models/upload-package-command";
import { Package } from "@/src/app/packages/models/package";
import { MediaType } from "@/src/app/packages/models/media-type";
import { assetUrl } from "@/src/app/sessions/utilities";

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

  precache(pack: Package) {
    for (const round of pack.Rounds) {
      for (const theme of round.Themes) {
        for (const question of theme.Questions) {
          for (const questionItem of question.QuestionItems.concat(question.AnswerItems)) {
            if (questionItem.MediaType === MediaType.Text || questionItem.MediaType === MediaType.OralText) continue;

            const url = assetUrl(questionItem.Value);
            if (url === null) continue;

            this.httpClient.get(url)
              .subscribe({
                error: () => {
                  console.log(`Failed to precache asset ${questionItem.Value} for Question ${question.Id}`);
                }
              })
          }
        }
      }
    }
  }
}
