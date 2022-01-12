import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGameQuestionComponent } from './my-game-question.component';

describe('MyGameQuestionComponent', () => {
  let component: MyGameQuestionComponent;
  let fixture: ComponentFixture<MyGameQuestionComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGameQuestionComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MyGameQuestionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
