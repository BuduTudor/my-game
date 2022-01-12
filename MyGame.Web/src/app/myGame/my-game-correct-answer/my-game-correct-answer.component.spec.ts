import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGameCorrectAnswerComponent } from './my-game-correct-answer.component';

describe('MyGameCorrectAnswerComponent', () => {
  let component: MyGameCorrectAnswerComponent;
  let fixture: ComponentFixture<MyGameCorrectAnswerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGameCorrectAnswerComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MyGameCorrectAnswerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
