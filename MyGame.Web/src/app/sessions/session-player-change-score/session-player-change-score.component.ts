import { Component, inject, OnInit } from '@angular/core';
import { FormControl, FormGroup, FormsModule, NonNullableFormBuilder, ReactiveFormsModule } from "@angular/forms";
import { TranslatePipe } from "@ngx-translate/core";
import { SessionStateService } from "@/src/app/sessions/session-state.service";
import { SessionPlayer } from "@/src/app/sessions/models/session-participant";
import { btnClass, inputClass } from "@/src/app/shared/forms/ui";
import { MODAL_DATA, ModalRef } from "@/src/app/shared/modals/modal-ref";
import { ToastService } from "@/src/app/shared/toasts/toast.service";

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
  private toastService = inject(ToastService);

  ref = inject<ModalRef<number>>(ModalRef);
  data = inject(MODAL_DATA) as SessionPlayer;

  scoreForm!: FormGroup<{
    score: FormControl<number>
  }>;
  ngOnInit(): void {
    this.scoreForm = this.formBuilder.group({
      score: this.data.Score
    });
  }

  changeScore() {
    this.sessionStateService.sessionHub()
      ?.changePlayerScore(this.data.Id, this.scoreForm.value.score ?? this.data.Score)
      .then(success => {
        if (success) {
          this.ref.close();
        } else {
          this.toastService.error('Portal.FailedToChangePlayerScore');
        }
      });
  }

  cancel() {
    this.ref.close()
  }

  protected readonly btnClass = btnClass;
  protected readonly inputClass = inputClass;
}
