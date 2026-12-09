import { ChangeDetectionStrategy, Component, inject, OnDestroy, OnInit, signal } from '@angular/core';
import { timer, Subscription } from 'rxjs';
import { MyGameSessionListInfo } from '../models/my-game-session-list-info';
import { MyGameService } from '../my-game.service';
import { PaginationComponent } from 'ngx-bootstrap/pagination';
import { RouterLink } from '@angular/router';
import { TranslatePipe } from '@ngx-translate/core';
import { DatePipe } from '@angular/common';
import { SignalrService } from "../../shared/signalr/signalr.service";

interface Resp {
  Message: string;
}
@Component({
  selector: 'app-my-game-sessions',
  templateUrl: './my-game-sessions.component.html',
  styleUrls: ['./my-game-sessions.component.scss'],
  imports: [PaginationComponent, RouterLink, DatePipe, TranslatePipe],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class MyGameSessionsComponent implements OnInit, OnDestroy {
  private intervalSubscription!: Subscription;
  private signalrService = inject(SignalrService);

  totalSessions: number = 0;
  page: number = 1;
  pageSize: number = 10;
  sessions = signal<MyGameSessionListInfo[]>([]);

  constructor(
    private myGameService: MyGameService
  ) { }

  ngOnInit(): void {
    this.signalrService.createHubConnection('session')
      .then(x => {
        x.invoke<Resp>('Hello').then((res) => {
          console.log(res);
          return x.stop();
        });
      })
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
            this.sessions.set(result.items);
            this.totalSessions = result.totalItems;
          });
      })
  }
}
