import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGameFinalRoundAnswerComponent } from './my-game-final-round-answer.component';

describe('MyGameFinalRoundAnswerComponent', () => {
  let component: MyGameFinalRoundAnswerComponent;
  let fixture: ComponentFixture<MyGameFinalRoundAnswerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGameFinalRoundAnswerComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MyGameFinalRoundAnswerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
