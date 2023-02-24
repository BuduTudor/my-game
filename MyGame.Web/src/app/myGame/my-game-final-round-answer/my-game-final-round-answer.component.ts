import { Component, OnInit } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { BsModalRef } from 'ngx-bootstrap/modal';
import { Observable } from 'rxjs';
import { MyGameService } from '../my-game.service';

@Component({
  selector: 'app-my-game-final-round-answer',
  templateUrl: './my-game-final-round-answer.component.html',
  styleUrls: ['./my-game-final-round-answer.component.scss']
})
export class MyGameFinalRoundAnswerComponent implements OnInit {
  answerForm!: UntypedFormGroup;
  sessionId!: string;
  isPaused!: boolean;
  pauseObservable!: Observable<boolean>;

  constructor(
    public bsModalRef: BsModalRef,
    private formBuilder: UntypedFormBuilder,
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
      answer: this.answerForm.value.answer
    }).subscribe(() => {
      this.bsModalRef.hide();
    });
  }
}
