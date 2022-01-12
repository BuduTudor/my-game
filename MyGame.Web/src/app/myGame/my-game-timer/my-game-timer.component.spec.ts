import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGameTimerComponent } from './my-game-timer.component';

describe('MyGameTimerComponent', () => {
  let component: MyGameTimerComponent;
  let fixture: ComponentFixture<MyGameTimerComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGameTimerComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MyGameTimerComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
