import { Component, inject, Input, OnInit, ChangeDetectionStrategy } from '@angular/core';
import { BsModalService } from 'ngx-bootstrap/modal';
import { ConfirmationModalComponent } from '@/src/app/shared/modals/confirmation-modal/confirmation-modal.component';
import { MyGameState } from '../models/my-game-state';
import { MyGameService } from '../my-game.service';
import { RouterLink } from '@angular/router';
import { MyGamePlayerComponent } from '../my-game-player/my-game-player.component';

import { MyGameQuestionAnswerComponent } from '../my-game-question-answer/my-game-question-answer.component';
import { TranslatePipe } from '@ngx-translate/core';
import { ProfileService } from '@/src/app/authentication/profile.service';
import { SessionStateService } from "../session-state.service";

@Component({
    selector: 'app-my-game-sidebar',
    templateUrl: './my-game-sidebar.component.html',
    styleUrls: ['./my-game-sidebar.component.scss'],
    changeDetection: ChangeDetectionStrategy.Eager,
    imports: [
      RouterLink,
      MyGamePlayerComponent,
      // MyGameQuestionAnswerComponent,
      // TranslatePipe
    ]
})
export class MyGameSidebarComponent implements OnInit {
  private sessionStateService = inject(SessionStateService);
  private profileService = inject(ProfileService);
  userId!: string;

  ngOnInit(): void {
    this.userId = this.profileService.userId();
  }

  get state() {
    return this.sessionStateService.state;
  }

  start() {
    // this.myGameService.startSession(this.state.id).subscribe(() => {});
  }

  pause() {
    // this.myGameService.pauseSession(this.state.id).subscribe(() => {});
  }

  restart() {
    // const modal = this.modalService.show(ConfirmationModalComponent, {
    //   class: 'modal-dialog-centered',
    //     backdrop: true,
    //     ignoreBackdropClick: true
    // });
    // modal.onHide?.subscribe((value: boolean) => {
    //   if (typeof(value) === 'boolean' && value) {
    //     this.myGameService.restartSession(this.state.id).subscribe(() => {});
    //   }
    // });
  }

  nextRound() {
    // const modal = this.modalService.show(ConfirmationModalComponent, {
    //   class: 'modal-dialog-centered',
    //     backdrop: true,
    //     ignoreBackdropClick: true
    // });
    // modal.onHide?.subscribe((value: boolean) => {
    //   if (typeof(value) === 'boolean' && value) {
    //     this.myGameService.nextRound(this.state.id).subscribe(() => {});
    //   }
    // });
  }

  skipQuestion() {
    // this.myGameService.skipQuestion(this.state.id).subscribe(() => {});
  }
}
