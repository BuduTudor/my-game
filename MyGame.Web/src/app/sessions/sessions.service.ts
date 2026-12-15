import { Observable } from "rxjs";
import { environment } from "@/src/environments/environment";
import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { SessionsListItem } from "@/src/app/sessions/models/sessions-list-item";
import { paginate } from "@/src/app/shared/http/pagination";
import { CreateSessionCommand } from "@/src/app/sessions/models/create-session-command";
import { PaginatedResult } from "@/src/app/shared/models/paginated-result";

@Injectable({
  providedIn: 'root'
})
export class SessionsService {
  private httpClient = inject(HttpClient);

  getSessions(page: number = 1, pageSize: number = 10): Observable<PaginatedResult<SessionsListItem>> {
    return paginate<SessionsListItem>(this.httpClient, `${environment.apiUrl}sessions`, page, pageSize);
  }

  createSession(command: CreateSessionCommand): Observable<string> {
    return this.httpClient.post<string>(`${environment.apiUrl}sessions`, command);
  }
}
