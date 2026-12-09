import { Component, Input, OnChanges, OnDestroy, OnInit, SimpleChanges, ChangeDetectionStrategy } from '@angular/core';
import { fromEvent, of, Subject, Subscription } from 'rxjs';
import { delay, map } from 'rxjs/operators';
import { environment } from '@/src/environments/environment';
import { MyGameState, MyGameStateQuestionMediaPart } from '../models/my-game-state';

import { TranslatePipe } from '@ngx-translate/core';

@Component({
    selector: 'app-my-game-question',
    templateUrl: './my-game-question.component.html',
    styleUrls: ['./my-game-question.component.scss'],
    changeDetection: ChangeDetectionStrategy.Eager,
    imports: [TranslatePipe]
})
export class MyGameQuestionComponent implements OnInit, OnChanges, OnDestroy {
  @Input() state!: MyGameState;

  currentQuestionPart?: MyGameStateQuestionMediaPart;

  private audio?: HTMLAudioElement | null;
  private video?: HTMLVideoElement | null;
  private subscription?: Subscription;
  private videoSubject: Subject<boolean> = new Subject<boolean>();
  private audioSubject: Subject<boolean> = new Subject<boolean>();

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
    if (this.state.userSelectingPlayer != null || this.state.userMakingABet != null) return;

    if (this.currentQuestionPart == null || !this.isSameQuestion(changes.state.previousValue?.currentQuestion.questionParts || [], changes.state.currentValue.currentQuestion.questionParts)) {
      this.currentQuestionPart = this.state.currentQuestion.questionParts[0];
    }

    this.initializeSubscription();

    const userAnswering = changes.state.previousValue?.userAnsweringQuestion == null && changes.state.currentValue.userAnsweringQuestion != null;
    this.updateMediaState(userAnswering);
  }

  get textLines(): string[] {
    return (this.currentQuestionPart?.content || '').split(/\r?\n/);
  }

  get isText(): boolean {
    return this.currentQuestionPart?.mediaType == 'Text';
  }

  get isImage(): boolean {
    return this.currentQuestionPart?.mediaType == 'Image';
  }

  get isVideo(): boolean {
    return this.currentQuestionPart?.mediaType == 'Video';
  }

  get isAudio(): boolean {
    return this.currentQuestionPart?.mediaType == 'Audio';
  }

  get assetUrl(): string {
    return `${environment.baseUrl}${this.currentQuestionPart?.content || ''}`;
  }

  private isSameQuestion(previousParts: MyGameStateQuestionMediaPart[], newParts: MyGameStateQuestionMediaPart[]): boolean {
    return previousParts.length == newParts.length && previousParts.every(x => newParts.some(y => x.content == y.content && x.mediaType == y.mediaType));
  }

  private initializeSubscription() {
    this.subscription?.unsubscribe();
    if (this.currentQuestionPart == null) return;

    const observable = this.getObservable();
    if (observable == null) return;

    this.subscription = observable
      .subscribe(_ => {
        this.subscription?.unsubscribe();

        if (this.currentQuestionPart == null) {
          return;
        }

        let index = this.state.currentQuestion.questionParts.indexOf(this.currentQuestionPart);
        do {
          ++index;
        } while (index < this.state.currentQuestion.questionParts.length && !this.state.currentQuestion.questionParts[index]?.content);

        if (index >= this.state.currentQuestion.questionParts.length) {
          return;
        }

        this.currentQuestionPart = this.state.currentQuestion.questionParts[index];

        this.updateMediaState();
        this.initializeSubscription();
      })
  }

  private getObservable() {
    if (this.currentQuestionPart == null) return null;

    if (this.currentQuestionPart.mediaType === 'Text') {
      return of(true)
        .pipe(
          delay(((this.currentQuestionPart.content || '').length / 20) * 1000 + 2000)
        )
    }

    if (this.currentQuestionPart.mediaType === 'Image') {
      return of(true)
        .pipe(
          delay(3000)
        )
    }

    if (this.currentQuestionPart.mediaType === 'Video') {
      return this.videoSubject.asObservable();
    }

    if (this.currentQuestionPart.mediaType === 'Audio') {
      return this.audioSubject.asObservable();
    }

    return of(true)
      .pipe(
        delay(2000)
      );
  }

  private updateMediaState(userNowAnswering = false) {
    if (this.currentQuestionPart == null ||
      this.state.userMakingABet ||
      this.state.userSelectingPlayer ||
      this.state.displayingSponsoredMessage) return;

    if (this.isAudio && !!this.currentQuestionPart?.content) {
      if (this.state.isPaused || (userNowAnswering && !this.state.currentQuestion.isSpecial)) {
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
