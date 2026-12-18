import { inject, Injectable } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { Observable, Subscription, catchError, of, switchMap, timer } from "rxjs";
import { environment } from "@/src/environments/environment";
import { PackageListItem } from "@/src/app/packages/models/package-list-item";
import { PackageDetails } from "@/src/app/packages/models/package-details";
import { UploadPackageCommand } from "@/src/app/packages/models/upload-package-command";
import { Package } from "@/src/app/packages/models/package";
import { PackageRound } from "@/src/app/packages/models/package-round";
import { MediaType } from "@/src/app/packages/models/media-type";
import { assetUrl } from "@/src/app/sessions/utilities";

@Injectable({
  providedIn: 'root'
})
export class PackagesService {
  private static readonly PrecacheRoundDelayMs = 3000;
  private static readonly PrecacheAssetStaggerMs = 250;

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

  precache(pack: Package, currentRound: number): Subscription {
    const subscriptions = new Subscription();
    const rounds = pack.Rounds;
    const currentIndex = rounds.findIndex((_, index) => index + 1 === currentRound);

    const download = (url: string) =>
      this.httpClient.get(url, { responseType: 'arraybuffer' })
        .pipe(catchError(() => {
          console.debug(`Failed to precache asset ${url}`);
          return of(null);
        }));

    const startRound = (round: PackageRound | undefined, staggerAssets: boolean) => {
      if (round == null) return;

      const urls = round.Themes
        .flatMap(theme => theme.Questions)
        .flatMap(question => question.QuestionItems.concat(question.AnswerItems))
        .filter(questionItem =>
          questionItem.MediaType !== MediaType.Text && questionItem.MediaType !== MediaType.OralText)
        .map(questionItem => assetUrl(questionItem.Value))
        .filter((url): url is string => url !== null);

      urls.forEach((url, index) => {
        const asset$ = staggerAssets
          ? timer(index * PackagesService.PrecacheAssetStaggerMs)
            .pipe(switchMap(() => download(url)))
          : download(url);
        subscriptions.add(asset$.subscribe());
      });
    };

    startRound(rounds[currentIndex >= 0 ? currentIndex : 0], false);

    let nextRoundStartMs = PackagesService.PrecacheRoundDelayMs;
    rounds.forEach((round, index) => {
      if (index === currentIndex) return;

      const delayMs = nextRoundStartMs;
      nextRoundStartMs += PackagesService.PrecacheRoundDelayMs;
      subscriptions.add(timer(delayMs).subscribe(() => startRound(round, true)));
    });

    return subscriptions;
  }
}
