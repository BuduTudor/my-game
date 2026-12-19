import { Observable } from "rxjs";
import { environment } from "@/src/environments/environment";
import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { SessionsListItem } from "@/src/app/sessions/models/sessions-list-item";
import { CreateSessionCommand } from "@/src/app/sessions/models/create-session-command";
import { SessionDetails } from "@/src/app/sessions/models/session-details";
import { SessionStatistics } from "@/src/app/sessions/models/session-statistics";

@Injectable({
  providedIn: 'root'
})
export class SessionsService {
  private httpClient = inject(HttpClient);

  getActiveSessions(): Observable<SessionsListItem[]> {
    return this.httpClient.get<SessionsListItem[]>(`${environment.apiUrl}sessions`);
  }

  createSession(command: CreateSessionCommand): Observable<string> {
    return this.httpClient.post<string>(`${environment.apiUrl}sessions`, command);
  }

  getSessionDetails(sessionId: string): Observable<SessionDetails> {
    return this.httpClient.get<SessionDetails>(`${environment.apiUrl}sessions/${sessionId}`);
  }

  getSessionStatistics(sessionId: string): Observable<SessionStatistics> {
    return this.httpClient.get<SessionStatistics>(`${environment.apiUrl}sessions/${sessionId}/statistics`);
  }
}
