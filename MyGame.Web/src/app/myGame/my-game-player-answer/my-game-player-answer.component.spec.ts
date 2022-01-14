import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGamePlayerAnswerComponent } from './my-game-player-answer.component';

describe('MyGamePlayerAnswerComponent', () => {
  let component: MyGamePlayerAnswerComponent;
  let fixture: ComponentFixture<MyGamePlayerAnswerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGamePlayerAnswerComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MyGamePlayerAnswerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
