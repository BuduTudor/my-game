import { Component, Input, OnChanges, OnDestroy, OnInit, SimpleChanges, ChangeDetectionStrategy } from '@angular/core';
import { of, Subject, Subscription, timer } from 'rxjs';
import { delay } from 'rxjs/operators';
import { environment } from '@/src/environments/environment';
import { MyGameState, MyGameStateQuestionMediaPart } from '../models/my-game-state';


@Component({
    selector: 'app-my-game-correct-answer',
    templateUrl: './my-game-correct-answer.component.html',
    styleUrls: ['./my-game-correct-answer.component.scss'],
    changeDetection: ChangeDetectionStrategy.Eager,
    imports: []
})
export class MyGameCorrectAnswerComponent implements OnInit, OnChanges, OnDestroy {
  @Input() state!: MyGameState;

  private audio?: HTMLAudioElement | null;
  private video?: HTMLVideoElement | null;
  private videoSubject: Subject<boolean> = new Subject<boolean>();
  private audioSubject: Subject<boolean> = new Subject<boolean>();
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
    if (this.currentAnswerPart == null || !this.isSameQuestion(changes.state.previousValue?.currentQuestion.answerParts || [], changes.state.currentValue.currentQuestion.answerParts)) {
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

    const observable = this.getObservable();
    if (observable == null) return;

    this.subscription = observable
    .subscribe(x => {
        this.subscription?.unsubscribe();

        if (this.currentAnswerPart == null) {
          return;
        }

        let index = this.state.currentQuestion.answerParts.indexOf(this.currentAnswerPart);
        do {
          ++index;
        } while (index < this.state.currentQuestion.answerParts.length && !this.state.currentQuestion.answerParts[index].content);

        if (index >= this.state.currentQuestion.answerParts.length) {
          return;
        }

        this.currentAnswerPart = this.state.currentQuestion.answerParts[index];
        this.updateMediaState();
        this.initializeSubscription();
      })
  }

  private getObservable() {
    if (this.currentAnswerPart == null) return null;

    if (this.currentAnswerPart.mediaType === 'Text') {
      return of(true)
        .pipe(
          delay(((this.currentAnswerPart.content || '').length / 20) * 1000 + 2000)
        )
    }

    if (this.currentAnswerPart.mediaType === 'Image') {
      return of(true)
        .pipe(
          delay(3000)
        )
    }

    if (this.currentAnswerPart.mediaType === 'Video') {
      return this.videoSubject.asObservable();
    }

    if (this.currentAnswerPart.mediaType === 'Audio') {
      return this.audioSubject.asObservable();
    }

    return of(true)
      .pipe(
        delay(2000)
      );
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
          this.audio.onended = (_) => {
            this.audioSubject.next(true);
          }
        }
        if (!this.audio.ended) {
          this.audio.play();
        }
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
            this.video.onended = (_) =>{
              this.videoSubject.next(true);
            }
          }, 0);
        } else if (!this.video.ended) {
          this.video.play();
        }
      }
    }
  }
}
