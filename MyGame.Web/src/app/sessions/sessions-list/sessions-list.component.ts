import { Component, computed, inject, input, output, signal } from '@angular/core';
import { timer, of, exhaustMap } from 'rxjs';
import { TranslatePipe } from '@ngx-translate/core';
import { NgClass } from '@angular/common';
import { SessionsService } from "@/src/app/sessions/sessions.service";
import { SessionsListItem } from "@/src/app/sessions/models/sessions-list-item";
import { takeUntilDestroyed } from "@angular/core/rxjs-interop";
import { FormsModule } from "@angular/forms";
import { ui } from "@/src/app/shared/forms/ui";
import { catchError } from "rxjs/operators";
import { RouterLink, RouterLinkActive } from "@angular/router";

@Component({
  selector: 'mg-sessions-list',
  templateUrl: './sessions-list.component.html',
  styleUrls: ['./sessions-list.component.scss'],
  imports: [TranslatePipe, FormsModule, RouterLink, RouterLinkActive]
})
export class SessionsListComponent {
  private sessionsService = inject(SessionsService);

  searchTerm = signal('');
  sessions = signal<SessionsListItem[]>([]);
  filteredSessions = computed(() => {
    const searchTerm = this.searchTerm();
    return this.sessions().filter(session => session.name.toLowerCase().includes(searchTerm.toLowerCase()));
  });

  constructor() {
    timer(0, 5000)
      .pipe(
        exhaustMap(() => this.loadSessions().pipe(
          catchError(() => of([]))
        )),
        takeUntilDestroyed()
      ).subscribe({
      next: (result) => {
        this.sessions.set(result);
      },
      error: () => {
        this.sessions.set([]);
        // this.sessionSelected.emit(null);
      }
    });
  }

  private loadSessions() {
    return this.sessionsService.getActiveSessions();
  }

  // private selectSession(session: SessionsListItem) {
  //   this.sessionSelected.emit(session);
  // }
  //
  // selected(session: SessionsListItem) {
  //   return this.selectedSession()?.id === session.id;
  // }

  protected readonly ui = ui;
}
