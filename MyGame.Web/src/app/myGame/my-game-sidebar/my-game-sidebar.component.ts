import { Component, Input, OnInit } from '@angular/core';
import { BsModalService } from 'ngx-bootstrap/modal';
import { AuthenticationService } from 'src/app/authentication/authentication.service';
import { ConfirmationModalComponent } from 'src/app/shared/modals/confirmation-modal/confirmation-modal.component';
import { MyGameState } from '../models/my-game-state';
import { MyGameService } from '../my-game.service';

@Component({
    selector: 'app-my-game-sidebar',
    templateUrl: './my-game-sidebar.component.html',
    styleUrls: ['./my-game-sidebar.component.scss'],
    standalone: false
})
export class MyGameSidebarComponent implements OnInit {
  @Input() state!: MyGameState;
  @Input() avatars!: Map<string, string>;

  userId!: string;

  constructor(
    private myGameService: MyGameService,
    private authenticationService: AuthenticationService,
    private modalService: BsModalService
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
    const modal = this.modalService.show(ConfirmationModalComponent, {
      class: 'modal-dialog-centered',
        backdrop: true,
        ignoreBackdropClick: true
    });
    modal.onHide?.subscribe((value: boolean) => {
      if (typeof(value) === 'boolean' && value) {
        this.myGameService.restartSession(this.state.id).subscribe(() => {});
      }
    });
  }

  nextRound() {
    const modal = this.modalService.show(ConfirmationModalComponent, {
      class: 'modal-dialog-centered',
        backdrop: true,
        ignoreBackdropClick: true
    });
    modal.onHide?.subscribe((value: boolean) => {
      if (typeof(value) === 'boolean' && value) {
        this.myGameService.nextRound(this.state.id).subscribe(() => {});
      }
    });
  }

  skipQuestion() {
    this.myGameService.skipQuestion(this.state.id).subscribe(() => {});
  }
}
