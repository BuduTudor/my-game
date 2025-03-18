import { Component, OnInit } from '@angular/core';
import { NonNullableFormBuilder, FormGroup, FormControl, ReactiveFormsModule } from '@angular/forms';
import { BsModalRef } from 'ngx-bootstrap/modal';
import { Observable } from 'rxjs';
import { MyGameService } from '../my-game.service';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
    selector: 'app-my-game-final-round-answer',
    templateUrl: './my-game-final-round-answer.component.html',
    styleUrls: ['./my-game-final-round-answer.component.scss'],
    imports: [ReactiveFormsModule, TranslatePipe]
})
export class MyGameFinalRoundAnswerComponent implements OnInit {
  answerForm!: FormGroup<{
    answer: FormControl<string>
  }>;
  sessionId!: string;
  isPaused!: boolean;
  pauseObservable!: Observable<boolean>;

  constructor(
    public bsModalRef: BsModalRef,
    private formBuilder: NonNullableFormBuilder,
    private myGameService: MyGameService
  ) {}

  ngOnInit(): void {
    this.pauseObservable.subscribe(x => {
      this.isPaused = x;
    });
    this.answerForm = this.formBuilder.group({
      answer: ['']
    });
  }

  submitAnswer() {
    this.myGameService.submitFinaleAnswer(this.sessionId, {
      answer: this.answerForm.value.answer!
    }).subscribe(() => {
      this.bsModalRef.hide();
    });
  }
}
