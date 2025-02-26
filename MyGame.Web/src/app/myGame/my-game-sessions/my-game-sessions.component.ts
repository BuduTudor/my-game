import { Component, OnDestroy, OnInit } from '@angular/core';
import { timer, Subscription } from 'rxjs';
import { MyGameSessionListInfo } from '../models/my-game-session-list-info';
import { MyGameService } from '../my-game.service';

@Component({
    selector: 'app-my-game-sessions',
    templateUrl: './my-game-sessions.component.html',
    styleUrls: ['./my-game-sessions.component.scss'],
    standalone: false
})
export class MyGameSessionsComponent implements OnInit, OnDestroy {
  private intervalSubscription!: Subscription;

  totalSessions: number = 0;
  page: number = 1;
  pageSize: number = 10;
  sessions: MyGameSessionListInfo[] = [];

  constructor(
    private myGameService: MyGameService
  ) { }

  ngOnInit(): void {
    this.loadSessions();
  }

  ngOnDestroy(): void {
    this.intervalSubscription?.unsubscribe();
  }

  pageChanged(event: any): void {
    this.page = event.page;
    this.loadSessions();
  }

  private loadSessions() {
    this.intervalSubscription = timer(0, 5000)
      .subscribe(() => {
        this.myGameService
        .getSessions(this.page, this.pageSize)
        .subscribe(result => {
          this.sessions = result.items;
          this.totalSessions = result.totalItems;
        });
      })
  }
}
