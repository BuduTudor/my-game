import { Component, OnInit } from '@angular/core';
import { NonNullableFormBuilder, FormGroup, Validators, FormControl, ReactiveFormsModule } from '@angular/forms';
import { BsModalRef } from 'ngx-bootstrap/modal';
import { Observable } from 'rxjs';
import { MyGameService } from '../my-game.service';
import { NgIf } from '@angular/common';
import { TranslatePipe } from '@ngx-translate/core';

@Component({
    selector: 'app-my-game-bet',
    templateUrl: './my-game-bet.component.html',
    styleUrls: ['./my-game-bet.component.scss'],
    imports: [NgIf, ReactiveFormsModule, TranslatePipe]
})
export class MyGameBetComponent implements OnInit {
  betForm!: FormGroup<{
    betAmount: FormControl<number>
  }>;
  sessionId!: string;
  minValue!: number;
  maxValue!: number;
  mustMakeABet!: boolean;
  mustFullSend!: boolean;
  isPaused!: boolean;
  pauseObservable!: Observable<boolean>;
  isRangeInput: boolean = true;

  constructor(
    public bsModalRef: BsModalRef,
    private formBuilder: NonNullableFormBuilder,
    private myGameService: MyGameService
  ) {}

  ngOnInit(): void {
    this.pauseObservable.subscribe(x => {
      this.isPaused = x;
    });
    this.betForm = this.formBuilder.group({
      betAmount: [this.minValue || 0, [Validators.min(this.minValue), Validators.max(this.maxValue)]]
    });
  }

  fullSend(): void {
    this.myGameService.submitBet(this.sessionId, {
      isFullSend: true,
      amount: 0,
      isPass: false
    }).subscribe(() => {
      this.bsModalRef.hide();
    });
  }

  submitBet(): void {
    this.myGameService.submitBet(this.sessionId, {
      isFullSend: false,
      amount: this.betForm.value.betAmount!,
      isPass: false
    }).subscribe(() => {
      this.bsModalRef.hide();
    });
  }

  passOnBet(): void {
    this.myGameService.submitBet(this.sessionId, {
      isFullSend: false,
      amount: 0,
      isPass: true
    }).subscribe(() => {
      this.bsModalRef.hide();
    });
  }
}
