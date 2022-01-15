import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { BsModalRef } from 'ngx-bootstrap/modal';
import { Observable } from 'rxjs';
import { MyGameService } from '../my-game.service';

@Component({
  selector: 'app-my-game-final-round-answer',
  templateUrl: './my-game-final-round-answer.component.html',
  styleUrls: ['./my-game-final-round-answer.component.scss']
})
export class MyGameFinalRoundAnswerComponent implements OnInit {
  answerForm!: FormGroup;
  sessionId!: string;
  maxValue!: number;
  isPaused!: boolean;
  pauseObservable!: Observable<boolean>;

  constructor(
    public bsModalRef: BsModalRef,
    private formBuilder: FormBuilder,
    private myGameService: MyGameService
  ) {}

  ngOnInit(): void {
    this.pauseObservable.subscribe(x => {
      this.isPaused = x;
    });
    this.answerForm = this.formBuilder.group({
      betAmount: [1, [Validators.min(1), Validators.max(this.maxValue)]],
      answer: ['']
    });
  }

  fullSend() {
    this.answerForm.get('betAmount')?.setValue(this.maxValue);
  }

  submitAnswer() {
    this.myGameService.submitFinaleAnswer(this.sessionId, {
      answer: this.answerForm.value.answer,
      betPrice: this.answerForm.value.betAmount
    }).subscribe(() => {
      this.bsModalRef.hide();
    });
  }
}
