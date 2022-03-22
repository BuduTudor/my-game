import { Component, OnDestroy, OnInit } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { environment } from 'src/environments/environment';
import { MyGameSessionListInfo } from '../models/my-game-session-list-info';
import { MyGameService } from '../my-game.service';
import { AuthenticationService } from 'src/app/authentication/authentication.service';

@Component({
  selector: 'app-my-game-sessions',
  templateUrl: './my-game-sessions.component.html',
  styleUrls: ['./my-game-sessions.component.scss']
})
export class MyGameSessionsComponent implements OnInit, OnDestroy {
  private hubConnection!: signalR.HubConnection;

  totalSessions: number = 0;
  page: number = 1;
  pageSize: number = 10;
  sessions: MyGameSessionListInfo[] = [];

  constructor(
    private myGameService: MyGameService,
    private authenticationService: AuthenticationService
  ) { }

  ngOnInit(): void {
    this.loadSessions();
    this.createHubConnection();
  }

  ngOnDestroy(): void {
    this.hubConnection.stop();
  }

  pageChanged(event: any): void {
    this.page = event.page;
    this.loadSessions();
  }

  private createHubConnection() {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(`${environment.baseUrl}session`, { accessTokenFactory: () => this.authenticationService.getJwtToken() })
      .build();
    this.hubConnection.on('SessionCreated', () => {
      this.loadSessions();
    });
    return this.hubConnection.start().then(() => console.log('Connection started'));
  }

  private loadSessions() {
    this.myGameService
      .getSessions(this.page, this.pageSize)
      .subscribe(result => {
        this.sessions = result.items;
        this.totalSessions = result.totalItems;
      });
  }
}
