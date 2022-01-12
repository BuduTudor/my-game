import { Component, Input, OnInit } from '@angular/core';
import { MyGameState } from '../models/my-game-state';

@Component({
  selector: 'app-my-game-question',
  templateUrl: './my-game-question.component.html',
  styleUrls: ['./my-game-question.component.scss']
})
export class MyGameQuestionComponent implements OnInit {
  @Input() state!: MyGameState;

  constructor() { }

  ngOnInit(): void {
  }

  get isText(): boolean {
    return this.state.currentQuestion.questionMediaType == 'Text';
  }

  get isImage(): boolean {
    return this.state.currentQuestion.questionMediaType == 'Image';
  }

  get isVideo(): boolean {
    return this.state.currentQuestion.questionMediaType == 'Video';
  }
}
