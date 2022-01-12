import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGameRoundGridComponent } from './my-game-round-grid.component';

describe('MyGameRoundGridComponent', () => {
  let component: MyGameRoundGridComponent;
  let fixture: ComponentFixture<MyGameRoundGridComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGameRoundGridComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MyGameRoundGridComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
