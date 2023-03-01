import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { PaginationModule } from 'ngx-bootstrap/pagination';
import { ProgressbarModule } from 'ngx-bootstrap/progressbar';
import { AccordionModule } from 'ngx-bootstrap/accordion';
import { TranslateModule } from '@ngx-translate/core';
import { MyGamePackagesComponent } from './my-game-packages/my-game-packages.component';
import { MyGameSessionsComponent } from './my-game-sessions/my-game-sessions.component';
import { MyGameService } from './my-game.service';
import { MyGameSessionCreateComponent } from './my-game-session-create/my-game-session-create.component';
import { MyGameSessionComponent } from './my-game-session/my-game-session.component';
import { MyGamePlayerComponent } from './my-game-player/my-game-player.component';
import { MyGameRoundGridComponent } from './my-game-round-grid/my-game-round-grid.component';
import { MyGameMessageComponent } from './my-game-message/my-game-message.component';
import { MyGameQuestionComponent } from './my-game-question/my-game-question.component';
import { MyGameTimerComponent } from './my-game-timer/my-game-timer.component';
import { MyGameQuestionAnswerComponent } from './my-game-question-answer/my-game-question-answer.component';
import { MyGameCorrectAnswerComponent } from './my-game-correct-answer/my-game-correct-answer.component';
import { MyGameBetComponent } from './my-game-bet/my-game-bet.component';
import { MyGameFinalRoundAnswerComponent } from './my-game-final-round-answer/my-game-final-round-answer.component';
import { MyGamePlayerAnswerComponent } from './my-game-player-answer/my-game-player-answer.component';
import { MyGameSidebarComponent } from './my-game-sidebar/my-game-sidebar.component';
import { MyGamePlayersComponent } from './my-game-players/my-game-players.component';
import { MyGameChangePlayerScoreComponent } from './my-game-change-player-score/my-game-change-player-score.component';
import { MyGameFinalRoundBetComponent } from './my-game-final-round-bet/my-game-final-round-bet.component';
import { MyGamePackageComponent } from './my-game-package/my-game-package.component';
import { MyGamePackageUploadComponent } from './my-game-package-upload/my-game-package-upload.component';

@NgModule({
  declarations: [
    MyGamePackagesComponent,
    MyGameSessionsComponent,
    MyGameSessionCreateComponent,
    MyGameSessionComponent,
    MyGamePlayerComponent,
    MyGameRoundGridComponent,
    MyGameMessageComponent,
    MyGameQuestionComponent,
    MyGameTimerComponent,
    MyGameQuestionAnswerComponent,
    MyGameCorrectAnswerComponent,
    MyGameBetComponent,
    MyGameFinalRoundAnswerComponent,
    MyGamePlayerAnswerComponent,
    MyGameSidebarComponent,
    MyGamePlayersComponent,
    MyGameChangePlayerScoreComponent,
    MyGameFinalRoundBetComponent,
    MyGamePackageComponent,
    MyGamePackageUploadComponent
  ],
  providers: [
    MyGameService,
  ],
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterModule,
    PaginationModule,
    ProgressbarModule,
    AccordionModule,
    TranslateModule
  ],
})
export class MyGameModule { }
