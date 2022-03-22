import { Component, Input, OnChanges, OnDestroy, OnInit, SimpleChanges } from '@angular/core';
import { of, Subscription, timer } from 'rxjs';
import { delay } from 'rxjs/operators';
import { environment } from 'src/environments/environment';
import { MyGameState, MyGameStateQuestionMediaPart } from '../models/my-game-state';

@Component({
  selector: 'app-my-game-correct-answer',
  templateUrl: './my-game-correct-answer.component.html',
  styleUrls: ['./my-game-correct-answer.component.scss']
})
export class MyGameCorrectAnswerComponent implements OnInit, OnChanges, OnDestroy {
  @Input() state!: MyGameState;

  private audio?: HTMLAudioElement | null;
  private video?: HTMLVideoElement | null;
  private subscription?: Subscription;
  currentAnswerPart?: MyGameStateQuestionMediaPart;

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
    this.subscription?.unsubscribe();
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (!this.isSameQuestion(changes.state.previousValue?.currentQuestion.answerParts || [], changes.state.currentValue.currentQuestion.answerParts)) {
      this.currentAnswerPart = this.state.currentQuestion.answerParts[0];
    }

    this.initializeSubscription();

    this.updateMediaState();
  }

  get isText(): boolean {
    return this.currentAnswerPart?.mediaType == 'Text';
  }

  get isImage(): boolean {
    return this.currentAnswerPart?.mediaType == 'Image';
  }

  get isVideo(): boolean {
    return this.currentAnswerPart?.mediaType == 'Video';
  }

  get isAudio(): boolean {
    return this.currentAnswerPart?.mediaType == 'Audio';
  }

  get assetUrl(): string {
    return `${environment.baseUrl}${this.currentAnswerPart?.content || ''}`;
  }

  private isSameQuestion(previousParts: MyGameStateQuestionMediaPart[], newParts: MyGameStateQuestionMediaPart[]): boolean {
    return previousParts.length == newParts.length && previousParts.every(x => newParts.some(y => x.content == y.content && x.mediaType == y.mediaType));
  }

  private initializeSubscription() {
    this.subscription?.unsubscribe();
    if (this.currentAnswerPart == null) return;

    let interval = 3000;
    if (this.currentAnswerPart.mediaType === 'Text') {
      interval = ((this.currentAnswerPart.content || '').length / 20) * 1000 + 2000;
    }

    this.subscription = of(true)
      .pipe(
        delay(interval)
      ).subscribe(x => {
        this.subscription?.unsubscribe();

        if (this.currentAnswerPart == null) {
          return;
        }

        let index = this.state.currentQuestion.answerParts.indexOf(this.currentAnswerPart);
        index++;
        while (index < this.state.currentQuestion.answerParts.length && !this.state.currentQuestion.answerParts[index].content) {
          index++;
        }
        if (index >= this.state.currentQuestion.answerParts.length) {
          return;
        }

        this.currentAnswerPart = this.state.currentQuestion.answerParts[index];
        this.updateMediaState();
        this.initializeSubscription();
      })
  }

  private updateMediaState() {
    if (this.currentAnswerPart == null) return;

    if (this.isAudio && !!this.currentAnswerPart?.content) {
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

    if (this.isVideo && !!this.currentAnswerPart?.content) {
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
}
