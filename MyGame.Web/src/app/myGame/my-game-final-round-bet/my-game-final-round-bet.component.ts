import { Component, OnInit } from '@angular/core';
import { UntypedFormBuilder, UntypedFormGroup, Validators } from '@angular/forms';
import { BsModalRef } from 'ngx-bootstrap/modal';
import { Observable } from 'rxjs';
import { MyGameService } from '../my-game.service';

@Component({
  selector: 'app-my-game-final-round-bet',
  templateUrl: './my-game-final-round-bet.component.html',
  styleUrls: ['./my-game-final-round-bet.component.scss']
})
export class MyGameFinalRoundBetComponent implements OnInit {
  betForm!: UntypedFormGroup;
  sessionId!: string;
  maxValue!: number;
  isPaused!: boolean;
  pauseObservable!: Observable<boolean>;
  isRangeInput: boolean = true;

  constructor(
    public bsModalRef: BsModalRef,
    private formBuilder: UntypedFormBuilder,
    private myGameService: MyGameService
  ) { }

  ngOnInit(): void {
    this.pauseObservable.subscribe(x => {
      this.isPaused = x;
    });
    this.betForm = this.formBuilder.group({
      betAmount: [1, [Validators.min(1), Validators.max(this.maxValue)]],
      answer: ['']
    });
  }

  fullSend() {
    this.betForm.get('betAmount')?.setValue(this.maxValue);
    this.submitBet();
  }

  submitBet() {
    this.myGameService.submitFinaleBet(this.sessionId, {
      betPrice: this.betForm.value.betAmount
    }).subscribe(() => {
      this.bsModalRef.hide();
    });
  }
}
