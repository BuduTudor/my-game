import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { MyGameState } from '../models/my-game-state';

@Component({
  selector: 'app-my-game-question-answer',
  templateUrl: './my-game-question-answer.component.html',
  styleUrls: ['./my-game-question-answer.component.scss']
})
export class MyGameQuestionAnswerComponent implements OnInit {
  @Input() state!: MyGameState;
  @Output() decision: EventEmitter<boolean> = new EventEmitter<boolean>();

  constructor() { }

  ngOnInit(): void {
  }

  handleDecision(value: boolean) {
    this.decision.next(value);
  }
}
