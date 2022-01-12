import { Component, OnInit } from '@angular/core';
import { Observable } from 'rxjs';
import { MyGameSessionListInfo } from '../models/my-game-session-list-info';
import { MyGameService } from '../my-game.service';

@Component({
  selector: 'app-my-game-sessions',
  templateUrl: './my-game-sessions.component.html',
  styleUrls: ['./my-game-sessions.component.scss']
})
export class MyGameSessionsComponent implements OnInit {
  sessions$!: Observable<MyGameSessionListInfo[]>;

  constructor(
    private myGameService: MyGameService
  ) { }

  ngOnInit(): void {
    this.sessions$ = this.myGameService.getSessions();
  }
}
