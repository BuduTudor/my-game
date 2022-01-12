import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGameQuestionAnswerComponent } from './my-game-question-answer.component';

describe('MyGameQuestionAnswerComponent', () => {
  let component: MyGameQuestionAnswerComponent;
  let fixture: ComponentFixture<MyGameQuestionAnswerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGameQuestionAnswerComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MyGameQuestionAnswerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
