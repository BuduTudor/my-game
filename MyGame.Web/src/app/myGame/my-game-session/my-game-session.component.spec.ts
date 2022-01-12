import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGameSessionComponent } from './my-game-session.component';

describe('MyGameSessionComponent', () => {
  let component: MyGameSessionComponent;
  let fixture: ComponentFixture<MyGameSessionComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGameSessionComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MyGameSessionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
