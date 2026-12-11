import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

import { environment } from '@/src/environments/environment';
import { Observable, of } from 'rxjs';
import { MyGamePackageUpload } from './models/my-game-package-upload';
import { MyGameSessionListInfo } from './models/my-game-session-list-info';
import { MyGameCreateSessionCommand } from './models/my-game-create-session-command';
import { map } from 'rxjs/operators';
import { MyGamePagination } from './models/my-game-pagination';
import { MyGamePackageDetailsInfo } from './models/my-game-package-details-info';

@Injectable({
  providedIn: 'root'
})
export class MyGameService {

  constructor(
    private httpClient: HttpClient
  ) { }

  getPackage(packageId: string): Observable<MyGamePackageDetailsInfo> {
    return this.httpClient.get<MyGamePackageDetailsInfo>(`${environment.apiUrl}packages/${packageId}`);
  }


  getSessions(page: number = 1, pageSize: number = 10): Observable<MyGamePagination<MyGameSessionListInfo>> {
    return this.httpClient.get<MyGameSessionListInfo[]>(`${environment.apiUrl}sessions?page=${page}&pageSize=${pageSize}`, { observe: 'response' })
      .pipe(
        map(x => {
          const paginationValue = x.headers.get('x-pagination') || '0';
          const result = x.body || [];
          const totalItemsCount = !isNaN(parseInt(paginationValue[0])) ? parseInt(paginationValue[0]) : result.length;

          return <MyGamePagination<MyGameSessionListInfo>>{
            items: result,
            totalItems: totalItemsCount
          };
        })
      );
  }

  createSession(command: MyGameCreateSessionCommand): Observable<string> {
    return this.httpClient.post<string>(`${environment.apiUrl}sessions`, command);
  }
}
