import { Component, Input, OnInit } from '@angular/core';
import { environment } from 'src/environments/environment';
import { MyGameState } from '../models/my-game-state';

@Component({
  selector: 'app-my-game-correct-answer',
  templateUrl: './my-game-correct-answer.component.html',
  styleUrls: ['./my-game-correct-answer.component.scss']
})
export class MyGameCorrectAnswerComponent implements OnInit {
  @Input() state!: MyGameState;

  constructor() { }

  ngOnInit(): void {
  }

  get isText(): boolean {
    return this.state.currentQuestion.answerMediaType == 'Text';
  }

  get isImage(): boolean {
    return this.state.currentQuestion.answerMediaType == 'Image';
  }

  get isVideo(): boolean {
    return this.state.currentQuestion.answerMediaType == 'Video';
  }

  get assetUrl(): string {
    return `${environment.baseUrl}${this.state.currentQuestion.answerContent}`;
  }
}
