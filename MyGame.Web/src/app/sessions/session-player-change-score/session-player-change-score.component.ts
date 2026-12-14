import { Component, inject, OnInit } from '@angular/core';
import { FormControl, FormGroup, FormsModule, NonNullableFormBuilder, ReactiveFormsModule } from "@angular/forms";
import { TranslatePipe } from "@ngx-translate/core";
import { BsModalRef } from "ngx-bootstrap/modal";
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionPlayer } from "@/src/app/sessions/models/session-participant";

@Component({
  imports: [
    FormsModule,
    ReactiveFormsModule,
    TranslatePipe
  ],
  selector: 'mg-session-player-change-score',
  styleUrl: './session-player-change-score.component.scss',
  templateUrl: './session-player-change-score.component.html',
})
export class SessionPlayerChangeScoreComponent implements OnInit {
  private formBuilder = inject(NonNullableFormBuilder);
  private sessionStateService = inject(SessionStateService);

  constructor(public bsModalRef: BsModalRef) {}

  scoreForm!: FormGroup<{
    score: FormControl<number>
  }>;
  player!: SessionPlayer;
  ngOnInit(): void {
    this.scoreForm = this.formBuilder.group({
      score: this.player.Score
    });
  }

  changeScore() {
    this.sessionStateService.sessionHub()?.changePlayerScore(this.player.Id, this.scoreForm.value.score || this.player.Score)
      .then(() => this.bsModalRef?.hide())
      .catch(() => this.bsModalRef?.hide());
  }

  cancel() {
    this.bsModalRef?.hide();
  }
}
