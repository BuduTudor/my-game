import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGameFinalRoundBetComponent } from './my-game-final-round-bet.component';

describe('MyGameFinalRoundBetComponent', () => {
  let component: MyGameFinalRoundBetComponent;
  let fixture: ComponentFixture<MyGameFinalRoundBetComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGameFinalRoundBetComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MyGameFinalRoundBetComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
