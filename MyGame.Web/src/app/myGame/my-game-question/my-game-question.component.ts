import { Component, Input, OnChanges, OnDestroy, OnInit, SimpleChanges } from '@angular/core';
import { of } from 'rxjs';
import { delay } from 'rxjs/operators';
import { environment } from 'src/environments/environment';
import { MyGameState, MyGameStateQuestionMediaPart } from '../models/my-game-state';

@Component({
  selector: 'app-my-game-question',
  templateUrl: './my-game-question.component.html',
  styleUrls: ['./my-game-question.component.scss']
})
export class MyGameQuestionComponent implements OnInit, OnChanges, OnDestroy {
  @Input() state!: MyGameState;

  currentQuestionPart?: MyGameStateQuestionMediaPart;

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
    if (!this.isSameQuestion(changes.state.previousValue?.currentQuestion.questionParts || [], changes.state.currentValue.currentQuestion.questionParts)) {
      this.currentQuestionPart = this.state.currentQuestion.questionParts[0];
    }

    if (this.currentQuestionPart != null && this.currentQuestionPart.mediaType == 'Text' && this.state.currentQuestion.questionParts.length > 1 && this.state.userSelectingPlayer == null) {
      of(true)
        .pipe(
          delay(((this.currentQuestionPart.content || '').length / 20) * 1000 + 1000)
        )
        .subscribe(_ => {
          this.currentQuestionPart = this.state.currentQuestion.questionParts[1];
          this.updateMediaState();
        });
    }

    const userAnswering = changes.state.previousValue?.userAnsweringQuestion == null && changes.state.currentValue.userAnsweringQuestion != null;
    this.updateMediaState(userAnswering);
  }

  get isText(): boolean {
    return this.currentQuestionPart != null && this.currentQuestionPart.mediaType == 'Text';
  }

  get isImage(): boolean {
    return this.currentQuestionPart != null && this.currentQuestionPart.mediaType == 'Image';
  }

  get isVideo(): boolean {
    return this.currentQuestionPart != null && this.currentQuestionPart.mediaType == 'Video';
  }

  get isAudio(): boolean {
    return this.currentQuestionPart != null && this.currentQuestionPart.mediaType == 'Audio';
  }

  get assetUrl(): string {
    return `${environment.baseUrl}${this.currentQuestionPart?.content || ''}`;
  }

  private isSameQuestion(previousParts: MyGameStateQuestionMediaPart[], newParts: MyGameStateQuestionMediaPart[]): boolean {
    return previousParts.length == newParts.length && previousParts.every(x => newParts.some(y => x.content == y.content && x.mediaType == y.mediaType));
  }

  private updateMediaState(userNowAnswering = false) {
    if (this.currentQuestionPart == null ||
      this.state.userMakingABet ||
      this.state.userSelectingPlayer ||
      this.state.displayingSponsoredMessage) return;

    if (this.isAudio && !!this.currentQuestionPart?.content) {
      if (this.state.isPaused || (userNowAnswering && !this.state.currentQuestion.isSpecial)) {
        console.log(this.state.currentQuestion.isSpecial);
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

    if (this.isVideo && !!this.currentQuestionPart?.content) {
      if (this.state.isPaused || (userNowAnswering && !this.state.currentQuestion.isSpecial)) {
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
}
