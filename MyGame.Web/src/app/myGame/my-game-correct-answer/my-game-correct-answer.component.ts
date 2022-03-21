import { Component, Input, OnChanges, OnDestroy, OnInit, SimpleChanges } from '@angular/core';
import { environment } from 'src/environments/environment';
import { MyGameState } from '../models/my-game-state';

@Component({
  selector: 'app-my-game-correct-answer',
  templateUrl: './my-game-correct-answer.component.html',
  styleUrls: ['./my-game-correct-answer.component.scss']
})
export class MyGameCorrectAnswerComponent implements OnInit, OnChanges, OnDestroy {
  @Input() state!: MyGameState;

  private audio?: HTMLAudioElement | null;
  private video?: HTMLVideoElement | null;

  constructor() { }

  ngOnInit(): void {
  }

  ngOnDestroy(): void {
    if (this.audio != null) {
      this.audio.pause();
      this.audio = null;
    }
    if (this.video != null) {
      this.video.pause();
      this.video = null;
    }
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (this.isAudio && !!this.state.currentQuestion.answerMedia?.content) {
      if (this.state.isPaused) {
        if (this.audio != null) {
          this.audio.pause();
        }
      } else {
        if (this.audio == null) {
          this.audio = new Audio(this.assetUrl);
        }
        this.audio.play();
      }
    }

    if (this.isVideo && !!this.state.currentQuestion.answerMedia?.content) {
      if (this.state.isPaused) {
        if (this.video != null) {
          this.video.pause();
        }
      } else {
        if (this.video == null) {
          setTimeout(() => {
            this.video = document.getElementById('videoPlayer') as HTMLVideoElement;
            this.video?.play();
          }, 0);
        } else {
          this.video.play();
        }
      }
    }
  }

  get isText(): boolean {
    return this.state.currentQuestion.answerMedia?.content == 'Text';
  }

  get isImage(): boolean {
    return this.state.currentQuestion.answerMedia?.content == 'Image';
  }

  get isVideo(): boolean {
    return this.state.currentQuestion.answerMedia?.content == 'Video';
  }

  get isAudio(): boolean {
    return this.state.currentQuestion.answerMedia?.content == 'Audio';
  }

  get assetUrl(): string {
    return `${environment.baseUrl}${this.state.currentQuestion.answerMedia?.content || ''}`;
  }
}
