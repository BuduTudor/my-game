import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGameBetComponent } from './my-game-bet.component';

describe('MyGameBetComponent', () => {
  let component: MyGameBetComponent;
  let fixture: ComponentFixture<MyGameBetComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGameBetComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MyGameBetComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
