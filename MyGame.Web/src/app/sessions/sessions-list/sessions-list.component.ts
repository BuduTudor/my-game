import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { timer, BehaviorSubject, switchMap } from 'rxjs';
import { PaginationComponent } from 'ngx-bootstrap/pagination';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { DatePipe } from '@angular/common';
import { SessionsService } from "@/src/app/sessions/sessions.service";
import { SessionsListItem } from "@/src/app/sessions/models/sessions-list-item";
import { takeUntilDestroyed } from "@angular/core/rxjs-interop";

@Component({
  selector: 'mg-sessions-list',
  templateUrl: './sessions-list.component.html',
  styleUrls: ['./sessions-list.component.scss'],
  imports: [PaginationComponent, RouterLink, DatePipe, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class SessionsListComponent {
  private sessionsService = inject(SessionsService);
  private reset$ = new BehaviorSubject<void>(undefined);

  totalSessions = signal(0);
  page = signal(1);
  pageSize = signal(10);
  sessions = signal<SessionsListItem[]>([]);

  constructor() {
    this.reset$.pipe(
      switchMap(() => timer(0, 5000)),
      switchMap(() => this.loadSessions()),
      takeUntilDestroyed()
    ).subscribe((result) => {
      this.sessions.set(result.items);
      this.totalSessions.set(result.totalItems);
    });
  }

  pageChanged(event: any): void {
    this.page.set(event.page);
    this.reset$.next();
  }

  private loadSessions() {
    return this.sessionsService.getSessions(this.page(), this.pageSize());
  }
}
