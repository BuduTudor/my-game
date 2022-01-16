import { Component, Input, OnInit } from '@angular/core';
import { AuthenticationService } from 'src/app/authentication/authentication.service';
import { MyGameState } from '../models/my-game-state';
import { MyGameService } from '../my-game.service';

@Component({
  selector: 'app-my-game-sidebar',
  templateUrl: './my-game-sidebar.component.html',
  styleUrls: ['./my-game-sidebar.component.scss']
})
export class MyGameSidebarComponent implements OnInit {
  @Input() state!: MyGameState;
  @Input() avatars!: Map<string, string>;

  userId!: string;

  constructor(
    private myGameService: MyGameService,
    private authenticationService: AuthenticationService
  ) { }

  ngOnInit(): void {
    this.userId = this.authenticationService.getUserId();
  }

  start() {
    this.myGameService.startSession(this.state.id).subscribe(() => {});
  }

  pause() {
    this.myGameService.pauseSession(this.state.id).subscribe(() => {});
  }

  restart() {
    this.myGameService.restartSession(this.state.id).subscribe(() => {});
  }

  nextRound() {
    this.myGameService.nextRound(this.state.id).subscribe(() => {});
  }

  skipQuestion() {
    this.myGameService.skipQuestion(this.state.id).subscribe(() => {});
  }
}
