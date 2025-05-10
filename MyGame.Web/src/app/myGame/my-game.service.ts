import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

import { environment } from 'src/environments/environment';
import { Observable, of } from 'rxjs';
import { MyGamePackageListInfo } from './models/my-game-package-list-info';
import { MyGamePackageUpload } from './models/my-game-package-upload';
import { MyGameSessionListInfo } from './models/my-game-session-list-info';
import { MyGameCreateSessionCommand } from './models/my-game-create-session-command';
import { MyGameBetCommand } from './models/my-game-bet-command';
import { MyGameFinaleAnswerCommand } from './models/my-game-finale-answer-command';
import { MyGameChangePlayerScoreCommand } from './models/my-game-change-player-score-command';
import { MyGameFinaleBetCommand } from './models/my-game-finale-bet-command';
import { catchError, map, switchMap } from 'rxjs/operators';
import { MyGamePagination } from './models/my-game-pagination';
import { MyGamePackageDetailsInfo } from './models/my-game-package-details-info';

@Injectable({
  providedIn: 'root'
})
export class MyGameService {

  constructor(
    private httpClient: HttpClient
  ) { }

  getPackages(page: number = 1, pageSize: number = 10): Observable<MyGamePagination<MyGamePackageListInfo>> {
    return this.httpClient.get<MyGamePackageListInfo[]>(`${environment.apiUrl}packages?page=${page}&pageSize=${pageSize}`, { observe: 'response' })
      .pipe(
        map(x => {
          const paginationValue = x.headers.get('x-pagination') || '0';
          const result = x.body || [];
          const totalItemsCount = !isNaN(parseInt(paginationValue[0])) ? parseInt(paginationValue[0]) : result.length;

          return <MyGamePagination<MyGamePackageListInfo>>{
            items: result,
            totalItems: totalItemsCount
          };
        })
      );
  }

  getPackage(packageId: string): Observable<MyGamePackageDetailsInfo> {
    return this.httpClient.get<MyGamePackageDetailsInfo>(`${environment.apiUrl}packages/${packageId}`);
  }

  uploadPackage(packageUpload: MyGamePackageUpload) {
    const formData = new FormData();
    formData.append("file", packageUpload.file);
    formData.append("name", packageUpload.packageName);

    return this.httpClient.post(`${environment.apiUrl}packages`, formData, {
      reportProgress: true,
      observe: 'events'
    });
  }

  removePackage(packageId: string) {
    return this.httpClient.delete(`${environment.apiUrl}packages/${packageId}`);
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

  join(sessionId: string) {
    return this.httpClient.put(`${environment.apiUrl}sessions/${sessionId}/join`, {});
  }

  ready(sessionId: string): Observable<boolean> {
    return this.httpClient.put<boolean>(`${environment.apiUrl}sessions/${sessionId}/readiness`, {});
  }

  selectQuestion(sessionId: string, questionId: string) {
    return this.httpClient.put(`${environment.apiUrl}sessions/${sessionId}/questions/${questionId}/select`, {});
  }

  selectPlayer(sessionId: string, playerId: string) {
    return this.httpClient.put(`${environment.apiUrl}sessions/${sessionId}/players/${playerId}/select`, {});
  }

  pauseSession(sessionId: string) {
    return this.httpClient.put(`${environment.apiUrl}sessions/${sessionId}/pause`, {});
  }

  startSession(sessionId: string) {
    return this.httpClient.put(`${environment.apiUrl}sessions/${sessionId}/start`, {});
  }

  restartSession(sessionId: string) {
    return this.httpClient.put(`${environment.apiUrl}sessions/${sessionId}/restart`, {});
  }

  answerQuestion(sessionId: string) {
    return this.httpClient.put(`${environment.apiUrl}sessions/${sessionId}/answer`, {});
  }

  submitShowmanQuestionDecision(sessionId: string, value: boolean) {
    return this.httpClient.put(`${environment.apiUrl}sessions/${sessionId}/answer/correctness/${value}`, {});
  }

  submitBet(sessionId: string, command: MyGameBetCommand) {
    return this.httpClient.put(`${environment.apiUrl}sessions/${sessionId}/bet`, command);
  }

  nextRound(sessionId: string) {
    return this.httpClient.put(`${environment.apiUrl}sessions/${sessionId}/nextRound`, {});
  }

  skipQuestion(sessionId: string) {
    return this.httpClient.put(`${environment.apiUrl}sessions/${sessionId}/questions/skip`, {});
  }

  removeTheme(sessionId: string, themeId: string) {
    return this.httpClient.put(`${environment.apiUrl}sessions/${sessionId}/themes/${themeId}/remove`, {});
  }

  submitFinaleAnswer(sessionId: string, command: MyGameFinaleAnswerCommand) {
    return this.httpClient.put(`${environment.apiUrl}sessions/${sessionId}/answer/finale`, command);
  }

  submitFinaleBet(sessionId: string, command: MyGameFinaleBetCommand) {
    return this.httpClient.put(`${environment.apiUrl}sessions/${sessionId}/bet/finale`, command);
  }

  changePlayerScore(sessionId: string, command: MyGameChangePlayerScoreCommand) {
    return this.httpClient.put(`${environment.apiUrl}sessions/${sessionId}/players/score`, command);
  }

  addPlayer(sessionId: string) {
    return this.httpClient.put(`${environment.apiUrl}sessions/${sessionId}/players/add`, {});
  }
}
