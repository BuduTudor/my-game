import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { VotingSessionComponent } from './voting-session/voting-session.component';
import { TranslateModule } from '@ngx-translate/core';

@NgModule({
  declarations: [
    VotingSessionComponent
  ],
  imports: [
    CommonModule,
    TranslateModule
  ]
})
export class VotingModule { }
