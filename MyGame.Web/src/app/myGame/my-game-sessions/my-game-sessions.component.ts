import { Component, OnDestroy, OnInit } from '@angular/core';
import { Observable } from 'rxjs';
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

  sessions$!: Observable<MyGameSessionListInfo[]>;

  constructor(
    private myGameService: MyGameService,
    private authenticationService: AuthenticationService
  ) { }

  ngOnInit(): void {
    this.sessions$ = this.myGameService.getSessions();
    this.createHubConnection();
  }

  ngOnDestroy(): void {
    this.hubConnection.stop();
  }

  private createHubConnection() {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(`${environment.baseUrl}session`, { accessTokenFactory: () => this.authenticationService.getJwtToken() })
      .build();
    this.hubConnection.on('SessionCreated', () => {
      this.sessions$ = this.myGameService.getSessions();
    });
    return this.hubConnection.start().then(() => console.log('Connection started'));
  }
}
