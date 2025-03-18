import { Component, OnInit } from '@angular/core';
import { NonNullableFormBuilder, FormGroup, Validators, FormControl, ReactiveFormsModule } from '@angular/forms';
import { BsModalRef } from 'ngx-bootstrap/modal';
import { Observable } from 'rxjs';
import { MyGameService } from '../my-game.service';
import { NgIf } from '@angular/common';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
    selector: 'app-my-game-final-round-bet',
    templateUrl: './my-game-final-round-bet.component.html',
    styleUrls: ['./my-game-final-round-bet.component.scss'],
    imports: [ReactiveFormsModule, NgIf, TranslatePipe]
})
export class MyGameFinalRoundBetComponent implements OnInit {
  betForm!: FormGroup<{
    betAmount: FormControl<number>
  }>;
  sessionId!: string;
  maxValue!: number;
  isPaused!: boolean;
  pauseObservable!: Observable<boolean>;
  isRangeInput: boolean = true;

  constructor(
    public bsModalRef: BsModalRef,
    private formBuilder: NonNullableFormBuilder,
    private myGameService: MyGameService
  ) { }

  ngOnInit(): void {
    this.pauseObservable.subscribe(x => {
      this.isPaused = x;
    });
    this.betForm = this.formBuilder.group({
      betAmount: [1, [Validators.min(1), Validators.max(this.maxValue)]]
    });
  }

  fullSend() {
    this.betForm.get('betAmount')?.setValue(this.maxValue);
    this.submitBet();
  }

  submitBet() {
    this.myGameService.submitFinaleBet(this.sessionId, {
      betPrice: this.betForm.value.betAmount!
    }).subscribe(() => {
      this.bsModalRef.hide();
    });
  }
}
