import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MyGameSessionsComponent } from './my-game-sessions.component';

describe('MyGameSessionsComponent', () => {
  let component: MyGameSessionsComponent;
  let fixture: ComponentFixture<MyGameSessionsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MyGameSessionsComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MyGameSessionsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
