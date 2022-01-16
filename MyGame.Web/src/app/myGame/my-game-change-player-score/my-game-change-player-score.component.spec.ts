import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGameChangePlayerScoreComponent } from './my-game-change-player-score.component';

describe('MyGameChangePlayerScoreComponent', () => {
  let component: MyGameChangePlayerScoreComponent;
  let fixture: ComponentFixture<MyGameChangePlayerScoreComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGameChangePlayerScoreComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MyGameChangePlayerScoreComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
